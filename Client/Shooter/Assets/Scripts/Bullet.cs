using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour {
    [SerializeField] private float _liftTime = 3f;
    [SerializeField] private Rigidbody _rigidbody;

    private int _damage;

    public void Init(Vector3 velocity, int damage = 0) {
        _rigidbody.linearVelocity = velocity;
        _damage = damage;
        StartCoroutine(DelayDestroy());
    }

    private IEnumerator DelayDestroy() {
        yield return new WaitForSecondsRealtime(_liftTime);
        Destroy();
    }

    private void Destroy() {
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.attachedRigidbody != null) {
            if (other.attachedRigidbody.TryGetComponent(out EnemyCharacter enemy)) {
                enemy.ApplyDamage(_damage);
            }
        }
        Destroy(gameObject);
    }
}
