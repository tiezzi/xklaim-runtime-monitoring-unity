using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class HumanOperatorController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Vector2 floorLimits = new Vector2(100f, 17f);

    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = false;
        body.useGravity = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void FixedUpdate()
    {
        float horizontal = 0f;
        float vertical = 0f;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontal -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) vertical -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) vertical += 1f;
        }

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 nextPosition = body.position + direction * (moveSpeed * Time.fixedDeltaTime);
        nextPosition.x = Mathf.Clamp(nextPosition.x, -floorLimits.x, floorLimits.x);
        nextPosition.z = Mathf.Clamp(nextPosition.z, -floorLimits.y, floorLimits.y);
        Vector3 currentVelocity = body.linearVelocity;
        body.linearVelocity = new Vector3(
            (nextPosition.x - body.position.x) / Time.fixedDeltaTime,
            currentVelocity.y,
            (nextPosition.z - body.position.z) / Time.fixedDeltaTime);

        if (direction.sqrMagnitude > 0f)
            body.MoveRotation(Quaternion.RotateTowards(body.rotation,
                Quaternion.LookRotation(direction), 540f * Time.fixedDeltaTime));
    }
}
