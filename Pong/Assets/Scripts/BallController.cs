using UnityEngine;

public class BallController : MonoBehaviour
{
    public float startSpeed = 6f;
    public float speedIncrease = 0.5f;
    public float maxSpeed = 14f;

    public float paddleHitRange = 4f;

    Rigidbody rb;
    Vector3 startPos;
    float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;

        // rb.useGravity = false;
        // rb.freezeRotation = true;
        // rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;

        ResetBall(towardLeftPlayer: true);
    }

    public void ResetBall(bool towardLeftPlayer)
    {
        transform.position = startPos;

        currentSpeed = startSpeed;
        rb.linearVelocity = Vector3.zero;

        int xDir = towardLeftPlayer ? -1 : 1;
        float zDir = 0.25f;

        Vector3 dir = new Vector3(xDir, 0f, zDir).normalized;
        rb.linearVelocity = dir * currentSpeed;
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.collider.GetComponent<PaddleController>() == null)
        {
            return;
        }

        Transform paddle = col.collider.transform;

        float zOffset = transform.position.z - paddle.position.z;
        float t = Mathf.Clamp(zOffset / paddleHitRange, -1f, 1f);

        float xDir = -Mathf.Sign(rb.linearVelocity.x);
        if (xDir == 0f)
        {
            xDir = (transform.position.x < paddle.position.x) ? -1f : 1f;
        }

        Vector3 dir = new Vector3(-xDir, 0f,t).normalized;

        // increase speed (on hit applies this)
        currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maxSpeed);
        rb.linearVelocity = dir * currentSpeed;
    }
}