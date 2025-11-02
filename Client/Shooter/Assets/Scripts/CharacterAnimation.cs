using UnityEngine;

public class CharacterAnimation : MonoBehaviour {
    private const string Grounded = "Grounded";
    private const string Speed = "Speed";

    [SerializeField] private CheckGrounded _checkGrounded;
    [SerializeField] private Animator _animator;
    [SerializeField] private Character _character;

    private void Update() {
        Vector3 localVelocity = _character.transform.InverseTransformVector(_character.Velocity);
        float speed = localVelocity.magnitude / _character.Speed;
        float sign = Mathf.Sign(localVelocity.z);

        _animator.SetBool(Grounded, _checkGrounded.IsGrounded);
        _animator.SetFloat(Speed, speed * sign);
    }
}
