using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour {
    [SerializeField] private float _heightOffset = 5;
    [SerializeField] private float _distanceOffset = 7;
    [SerializeField] private float _lookHeightOffset = 2;

    [SerializeField] private Transform _startCameraPosition;
    [SerializeField] private Transform _ground;

    private Transform _target;
    private Vector3 _offsetVector;
    private bool _isCameraFollow = true;
    private InputSystem_Actions _inputSystem;

    private void Awake() {
        _inputSystem = new InputSystem_Actions();
        _inputSystem.Enable();
    }

    private void OnEnable() {
        _inputSystem.Player.ChangeView.performed += ChangeView;
    }

    private void OnDisable() {
        _inputSystem.Player.ChangeView.performed -= ChangeView;
    }

    void Start() {
        _offsetVector = new Vector3(0, _heightOffset, -_distanceOffset);
    }

    private void ChangeView(InputAction.CallbackContext context) {
        _isCameraFollow = !_isCameraFollow;
    }

    void LateUpdate() {
        if (_target != null && _isCameraFollow) {
            Vector3 rotatedOffset = _target.rotation * _offsetVector;
            transform.position = _target.position + rotatedOffset;
            Vector3 lookTarget = _target.position + Vector3.up * _lookHeightOffset;
            transform.LookAt(lookTarget);
        } else {
            transform.position = _startCameraPosition.position;
            transform.LookAt(_ground);
        }
    }

    public void SetTarget(Transform target) {
        _target = target;
    }
}
