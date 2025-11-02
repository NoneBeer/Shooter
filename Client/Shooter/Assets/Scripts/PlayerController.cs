using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    [SerializeField] private float _restartDelay = 2f;
    [SerializeField] private float _mouseSensetivity = 2f;
    [SerializeField] private PlayerGun _playerGun;
    [SerializeField] private PlayerCharacter _player;

    private MultiplayerManager _multiplayerManager;
    private bool _hold;
    private SpawnZone _spawnZone;

    private void Start() {
        _multiplayerManager = MultiplayerManager.Instance;
    }

    void Update() {
        if (_hold) return;
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        bool space = Input.GetKeyDown(KeyCode.Space);
        bool _isShoot = Input.GetMouseButton(0);

        if (space) {
            _player.Jump();
        }

        if (_isShoot && _playerGun.TryShoot(out ShootInfo shootInfo)) {
            SendShoot(ref shootInfo);
        }

        _player.SetInput(h, v, mouseX * _mouseSensetivity);
        _player.RotateHead(-mouseY * _mouseSensetivity);

        SendMove();
    }

    public void SetPlayerGun(Gun playerGun, int gunIndex) {
        _playerGun = (PlayerGun)playerGun;
        _multiplayerManager.SendMessage("gunSwap", gunIndex);
    }

    private void SendShoot(ref ShootInfo shootInfo) {
        shootInfo.key = _multiplayerManager.GetSessionId();
        string json = JsonUtility.ToJson(shootInfo);
        _multiplayerManager.SendMessage("shoot", json);
    }

    private void SendMove() {
        _player.GetMoveInfo(out Vector3 position, out Vector3 velocity, out float rotateX, out float rotateY);
        Dictionary<string, object> data = new Dictionary<string, object>() {
                { "pX", position.x},
                { "pY", position.y},
                { "pZ", position.z},
                { "vX", velocity.x},
                { "vY", velocity.y},
                { "vZ", velocity.z},
                { "rX", rotateX},
                { "rY", rotateY},
            };
        _multiplayerManager.SendMessage("move", data);

    }

    public void Restart(string jsonRestartInfo) {
        StartCoroutine(Hold());
        Vector3 newPosition = _spawnZone.GetNewPosition();
        _player.transform.position = newPosition;
        _player.transform.rotation = _spawnZone.transform.rotation;
        _player.SetInput(0, 0, 0);
        Dictionary<string, object> data = new Dictionary<string, object>() {
                { "pX", newPosition.x},
                { "pY", 0},
                { "pZ", newPosition.z},
                { "vX", 0},
                { "vY", 0},
                { "vZ", 0},
                { "rX", _player.transform.rotation.x},
                { "rY", 0},
            };
        _multiplayerManager.SendMessage("move", data);

    }

    private IEnumerator Hold() {
        _hold = true;
        yield return new WaitForSecondsRealtime(_restartDelay);
        _hold = false;
    }

    internal void SetSpawnZone(SpawnZone spawnZone) {
        _spawnZone = spawnZone;
    }
}

[System.Serializable]
public struct ShootInfo {
    public string key;
    public float dX;
    public float dY;
    public float dZ;
    public float pX;
    public float pY;
    public float pZ;
}

[System.Serializable]
public struct RestartInfo {
    public float x;
    public float z;

}