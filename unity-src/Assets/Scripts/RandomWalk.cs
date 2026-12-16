using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class RandomWalk : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Vector2 floorLimits = new Vector2(100f, 17f);

    public int turnDuration = 50;
    private float horizontal = 0f;
    private float vertical = 0f;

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
        if (turnDuration == 0)
        {
            horizontal = Random.Range(-1f, 1f);
            vertical = Random.Range(-1f, 1f);
            turnDuration = 20;
        }
        else
        {
            turnDuration--;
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
