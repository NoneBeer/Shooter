using Colyseus.Schema;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour {

    [SerializeField] private EnemyCharacter _character;
    [SerializeField] private EnemyGun[] _gun;
    [SerializeField] private EnemyCharacter _enemy;
    private List<float> _receiveTimeInterval = new List<float>() { 0, 0, 0, 0, 0 };
    private float _lastReceiveTime = 0f;
    private Player _player;
    private int _currentGunIndex;

    private void Start() {
        SwapEnemyGun();
    }

    public void Init(string key, Player player) {
        _character.Init(key);
        _player = player;
        _character.SetSpeed(_player.speed);
        _character.SetMaxHealth(_player.maxHP);
        _player.OnChange += OnChange;
    }

    public void Shoot(in ShootInfo info) {
        Vector3 velocity = new Vector3(info.dX, info.dY, info.dZ);
        Vector3 position = new Vector3(info.pX, info.pY, info.pZ);
        _gun[_currentGunIndex].Shoot(position, velocity);
    }

    public void Destroy() {
        _player.OnChange -= OnChange;
        Destroy(gameObject);
    }
    private float AverageInterval {
        get {
            int receiveTimeIntervalCout = _receiveTimeInterval.Count;
            float summ = 0f;
            for (int i = 0; i < receiveTimeIntervalCout; i++) {
                summ += _receiveTimeInterval[i];
            }
            ;
            return summ / receiveTimeIntervalCout;
        }
    }

    private void SaveReceiveTime() {
        float interval = Time.time - _lastReceiveTime;
        _lastReceiveTime = Time.time;
        _receiveTimeInterval.Add(interval);
        _receiveTimeInterval.RemoveAt(0);
    }

    internal void OnChange(List<DataChange> changes) {
        SaveReceiveTime();

        Vector3 position = _enemy.targetPosition;
        Vector3 velocity = _character.Velocity;

        foreach (var dataChange in changes) {
            switch (dataChange.Field) {
                case "gunId":
                    _currentGunIndex = (byte)dataChange.Value;
                    SwapEnemyGun();
                    break;
                case "loss":
                    MultiplayerManager.Instance._lossCounter.SetEnemyLoss((byte)dataChange.Value);
                    break;
                case "currentHP":
                    if ((sbyte)dataChange.Value > (sbyte)dataChange.PreviousValue)
                        _enemy.ResetHP((sbyte)dataChange.Value);
                    break;
                case "pX":
                    position.x = (float)dataChange.Value;
                    break;
                case "pY":
                    position.y = (float)dataChange.Value;
                    break;
                case "pZ":
                    position.z = (float)dataChange.Value;
                    break;
                case "vX":
                    velocity.x = (float)dataChange.Value;
                    break;
                case "vY":
                    velocity.y = (float)dataChange.Value;
                    break;
                case "vZ":
                    velocity.z = (float)dataChange.Value;
                    break;
                case "rX":
                    _character.SetRotateX((float)dataChange.Value);
                    break;
                case "rY":
                    _character.SetRotateY((float)dataChange.Value);
                    break;
                default:
                    break;
            }
        }
        _enemy.SetMovement(position, velocity, AverageInterval);
    }

    internal void SwapEnemyGun() {
        if (_currentGunIndex > _gun.Length) return;
        if (_currentGunIndex < 0) return;
        for (int i = 0; i < _gun.Length; i++) {
            _gun[i].gameObject.SetActive(i == _currentGunIndex);
        }
    }
}
