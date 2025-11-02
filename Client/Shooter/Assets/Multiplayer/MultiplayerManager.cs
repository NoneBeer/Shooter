using Colyseus;
using System.Collections.Generic;
using UnityEngine;

public class MultiplayerManager : ColyseusManager<MultiplayerManager> {
    [field: SerializeField][SerializeField] public LossCounter _lossCounter { get; private set; }

    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private EnemyController _enemy;
    [SerializeField] private SpawnZone[] _spawnZones;

    private ColyseusRoom<State> _room;
    private Dictionary<string, EnemyController> _enemies = new Dictionary<string, EnemyController>();
    private int _currentSpawnZone;

    protected override void Awake() {
        base.Awake();
        Instance.InitializeClient();
        ConnectToRoom();
    }

    private async void ConnectToRoom() {
        Dictionary<string, object> data = new Dictionary<string, object>() {
            {"speed", _player.Speed },
            {"hp", _player.MaxHealth }
        };
        _room = await Instance.client.JoinOrCreate<State>("state_handler", data);
        _room.OnStateChange += OnStateChange;
        _room.OnMessage<string>("Shoot", ApplyShoot);
    }

    private void ApplyShoot(string jsonShootInfo) {
        ShootInfo shootInfo = JsonUtility.FromJson<ShootInfo>(jsonShootInfo);
        if (_enemies.ContainsKey(shootInfo.key) == false) {
            Debug.LogError("Выстрел несуществующего врага");
            return;
        }
        _enemies[shootInfo.key].Shoot(shootInfo);
    }

    private void OnStateChange(State state, bool isFirstState) {
        if (!isFirstState) return;

        _room.State.players.ForEach((string key, Player player) => {
            if (key == _room.SessionId) {
                CreatePlayer(player);
            } else {
                CreateEnemy(key, player);
            }
        });

        _room.State.players.OnAdd += CreateEnemy;
        _room.State.players.OnRemove += RemoveEnemy;
    }

    private void CreatePlayer(Player player) {
        Vector3 playerPosition = _spawnZones[_currentSpawnZone].GetNewPosition();
        var newPlayer = Instantiate(_player, playerPosition, _spawnZones[_currentSpawnZone].transform.rotation);
        PlayerController playerController = newPlayer.GetComponent<PlayerController>();
        playerController.SetSpawnZone(_spawnZones[_currentSpawnZone]);
        _currentSpawnZone = (_currentSpawnZone + 1) % _spawnZones.Length;
        player.OnChange += newPlayer.OnChange;
        _room.OnMessage<string>("Restart", playerController.Restart);
    }


    private void CreateEnemy(string key, Player player) {
        Vector3 enemyPosition = _spawnZones[_currentSpawnZone].GetNewPosition();
        var newEnemy = Instantiate(_enemy, enemyPosition, _spawnZones[_currentSpawnZone].transform.rotation);
        _currentSpawnZone = (_currentSpawnZone + 1) % _spawnZones.Length;
        newEnemy.Init(key, player);
        _enemies.Add(key, newEnemy);
        player.OnRemove += newEnemy.Destroy;
    }

    private void RemoveEnemy(string key, Player player) {
        if (_enemies.ContainsKey(key)) {
            var enemy = _enemies[key];
            Destroy(enemy.gameObject);
        }
    }

    public void SendMessage(string key, Dictionary<string, object> data) {
        _room.Send(key, data);
    }

    public void SendMessage(string key, string data) {
        _room.Send(key, data);
    }

    public void SendMessage(string key, int data) {
        _room.Send(key, data);
    }

    protected override void OnDestroy() {
        base.OnDestroy();
        _room.Leave();
    }

    public string GetSessionId() {
        return _room.SessionId;
    }
}
