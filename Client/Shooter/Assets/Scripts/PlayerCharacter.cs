using Colyseus.Schema;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : Character {
    [SerializeField] private Health _health;
    [SerializeField] private float _jumpForce = 5;
    [SerializeField] private float _jumpDelay = .2f;

    [SerializeField] private Transform _head;
    [SerializeField] private float _minHeadAngle = -80f;
    [SerializeField] private float _maxHeadAngle = 80f;
    [SerializeField] private float _currentHeadRotate;
    [SerializeField] private Transform _cameraPoint;

    private Rigidbody _rb;
    private float _hInput;
    private float _vInput;
    private float _rotateY;
    private CheckGrounded _checkGrounded;
    private float _jumpTime;

    void Start() {
        _checkGrounded = GetComponent<CheckGrounded>();
        _rb = GetComponent<Rigidbody>();
        Transform camera = Camera.main.transform;
        camera.parent = _cameraPoint;
        camera.localPosition = Vector3.zero;
        camera.localRotation = Quaternion.identity;
        _jumpTime = _jumpDelay;
        _health.SetMax(MaxHealth);
        _health.SetCurrent(MaxHealth);
    }

    private void FixedUpdate() {
        Move();
        RotateBody();
    }

    private void Move() {
        Vector3 newVelocity = (transform.forward * _vInput + transform.right * _hInput).normalized * Speed;
        newVelocity.y = _rb.linearVelocity.y;
        Velocity = newVelocity;
        _rb.linearVelocity = Velocity;
    }

    public void SetInput(float h, float v, float rotateY) {
        _hInput = h;
        _vInput = v;
        _rotateY += rotateY;
    }

    public void GetMoveInfo(out Vector3 position, out Vector3 velocity, out float rotateX, out float rotateY) {
        position = transform.position;
        velocity = _rb.linearVelocity;

        rotateY = transform.eulerAngles.y;
        rotateX = _head.localEulerAngles.x;
    }

    public void Jump() {
        if (!_checkGrounded.IsGrounded) return;
        if (Time.time - _jumpTime < _jumpDelay) return;
        _jumpTime = Time.time;
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.VelocityChange);
    }

    public void RotateHead(float value) {
        _currentHeadRotate = Mathf.Clamp(_currentHeadRotate + value, _minHeadAngle, _maxHeadAngle);
        _head.localEulerAngles = new Vector3(_currentHeadRotate, 0, 0);
    }

    private void RotateBody() {
        _rb.angularVelocity = new Vector3(0, _rotateY, 0);
        _rotateY = 0;
    }

    internal void OnChange(List<DataChange> changes) {

        foreach (var dataChange in changes) {
            switch (dataChange.Field) {
                case "loss":
                    MultiplayerManager.Instance._lossCounter.SetPlayerLoss((byte)dataChange.Value);
                    break;
                case "currentHP":
                    _health.SetCurrent((sbyte)dataChange.Value);
                    break;
                default:
                    break;
            }
        }
    }
}
