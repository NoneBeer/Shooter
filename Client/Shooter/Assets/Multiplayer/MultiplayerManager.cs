using Colyseus;
using System.Collections.Generic;
using UnityEngine;

public class MultiplayerManager : ColyseusManager<MultiplayerManager> {
    [field: SerializeField] [SerializeField] public LossCounter _lossCounter { get; private set; }

    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private EnemyController _enemy;

    private ColyseusRoom<State> _room;
    private Dictionary<string, EnemyController> _enemies = new Dictionary<string, EnemyController>();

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
        Vector3 playerPosition = new Vector3(player.pX, player.pY, player.pZ);
        var newPlayer = Instantiate(_player, playerPosition, Quaternion.identity);
        player.OnChange += newPlayer.OnChange;
        _room.OnMessage<string>("Restart", newPlayer.GetComponent<PlayerController>().Restart);
    }


    private void CreateEnemy(string key, Player player) {
        Vector3 enemyPosition = new Vector3(player.pX, player.pY, player.pZ);
        var newEnemy = Instantiate(_enemy, enemyPosition, Quaternion.identity);
        newEnemy.Init(key, player);
        _enemies.Add(key, newEnemy);
    }

    private void RemoveEnemy(string key, Player player) {
        if (_enemies.ContainsKey(key)) {
            var enemy = _enemies[key];
            Destroy(enemy);
        }
    }

    public void SendMessage(string key, Dictionary<string, object> data) {
        _room.Send(key, data);
    }

    public void SendMessage(string key, string data) {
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
