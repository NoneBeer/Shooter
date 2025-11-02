using UnityEngine;

public class CursorContrller : MonoBehaviour {

    void Start() {
        LockCursor();
    }
    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            UnlockCursor();
        }
        if (Input.GetMouseButtonDown(0)) {
            LockCursor();
        }
    }
    private void LockCursor() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor() {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

}
