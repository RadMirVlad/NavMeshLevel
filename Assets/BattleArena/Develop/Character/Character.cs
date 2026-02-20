using UnityEngine;

public class Character : MonoBehaviour, IDirectionalMovable, IDirectionalRotatable
{
    private DirectionalMover _directionMover;
    private DirectionalRotator _directionRotator;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _rotationSpeed;

    public Vector3 CurrentVelocity => _directionMover.CurrentVelocity;
    public Quaternion CurrentRotation => _directionRotator.CurrentRotation;

    public Vector3 Position => transform.position;

    private void Awake()
    {
        _directionMover = new DirectionalMover(GetComponent<CharacterController>(), _moveSpeed);
        _directionRotator = new DirectionalRotator(transform, _rotationSpeed);
    }

    private void Update()
    {
        _directionMover.Update(Time.deltaTime);
        _directionRotator.Update(Time.deltaTime);
    }

    public void SetMoverDirection(Vector3 inputDirection) => _directionMover.SetInputDirection(inputDirection);
    public void SetRotationDirection(Vector3 inputDirection) => _directionRotator.SetInputDirection(inputDirection);
}
