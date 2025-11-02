using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour {
    [SerializeField] private float _restartDelay = 2f;
    [SerializeField] private float _mouseSensetivity = 2f;

    private PlayerCharacter _player;
    private PlayerGun _playerGun;
    private MultiplayerManager _multiplayerManager;
    private bool _hold;

    private void Start() {
        _player = GetComponent<PlayerCharacter>();
        _playerGun = GetComponent<PlayerGun>();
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
        RestartInfo info = JsonUtility.FromJson<RestartInfo>(jsonRestartInfo);
        StartCoroutine(Hold());

        _player.transform.position = new Vector3(info.x, 0, info.z);
        _player.SetInput(0, 0, 0);
        Dictionary<string, object> data = new Dictionary<string, object>() {
                { "pX", info.x},
                { "pY", 0},
                { "pZ", info.z},
                { "vX", 0},
                { "vY", 0},
                { "vZ", 0},
                { "rX", 0},
                { "rY", 0},
            };
        _multiplayerManager.SendMessage("move", data);

    }

    private IEnumerator Hold() {
        _hold = true;
        yield return new WaitForSecondsRealtime(_restartDelay);
        _hold = false;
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