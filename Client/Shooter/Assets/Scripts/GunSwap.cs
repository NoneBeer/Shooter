using UnityEngine;

public class GunSwap : MonoBehaviour {
    [SerializeField] Gun[] _guns;
    [SerializeField] PlayerController _playerController;
    [SerializeField] private float _swapDelay = .1f;

    private int _currentGunIndex;
    private float _timeAfterSwap;


    void Update() {
        float scroll = Input.mouseScrollDelta.y;
        _timeAfterSwap += Time.deltaTime;
        if (scroll == 0) return;
        if (_guns.Length < 2) return;
        if (_timeAfterSwap < _swapDelay) return;

        if (scroll > 0) {
            _currentGunIndex = (_currentGunIndex + 1) % _guns.Length;
            SwapGun();
        } else if (scroll < 0) {
            _currentGunIndex--;
            if (_currentGunIndex < 0) {
                _currentGunIndex = _guns.Length - 1;
            }
            SwapGun();
        }
    }


    private void SwapGun() {
        for (int i = 0; i < _guns.Length; i++) {
            if (i == _currentGunIndex) {
                _guns[i].gameObject.SetActive(true);
                _playerController.SetPlayerGun(_guns[_currentGunIndex], _currentGunIndex);
            } else {
                _guns[i].gameObject.SetActive(false);
            }
        }
        _timeAfterSwap = 0f;
    }
}
