using UnityEngine;

public interface IDirectionalMovable : ITransformPosition
{
    Vector3 CurrentVelocity { get; }

    void SetMoverDirection(Vector3 inputDirection);
}
