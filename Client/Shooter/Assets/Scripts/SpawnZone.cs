using UnityEngine;

public class SpawnZone : MonoBehaviour {
    [SerializeField] float _width;
    [SerializeField] float _height;

    [SerializeField] private Color gizmoColor;

    internal Vector3 GetNewPosition() {
        Vector3 newPostion = transform.position;
        float xOffset = Random.Range(-_width * .5f, _width * .5f);
        float zOffset = Random.Range(-_height * .5f, _height * .5f);
        newPostion.x = newPostion.x + xOffset;
        newPostion.z = newPostion.z + zOffset;
        return newPostion;
    }

    private void OnDrawGizmos() {
        Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.3f);
        Vector3 position = transform.position;
        Vector3 size = new Vector3(_width, 0.1f, _height);
        Gizmos.DrawWireCube(position, size);
    }
}
