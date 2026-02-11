using System.Collections;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum Type
    {
        ResetBallSpeedTo3,
        PaddleGrow
    }

    public Type type;
    
    // reset ball speed
    public float resetSpeed = 3f;
    
    // paddle increase
    public Transform leftPaddle;
    public Transform rightPaddle;
    // size = 1.5*
    public float paddleSizeMultiplier = 1.5f;
    // duration = 5 sec
    public float paddleGrowDuration = 5f;
    
    // respawn timer for pickup
    public float respawnTime = 6f;

    Collider myCollider;
    Renderer myRenderer;

    void Awake()
    {
        myCollider = GetComponent<Collider>();
        myRenderer = GetComponent<Renderer>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Only the ball can pick up the powerup
        if (!other.CompareTag("ball"))
        {
            return;
        }

        if (type == Type.ResetBallSpeedTo3)
        {
            Rigidbody ballRb = other.GetComponent<Rigidbody>();
            if (ballRb != null)
            {
                // Keep direction, force speed to 3
                Vector3 dir = ballRb.linearVelocity.sqrMagnitude > 0.0001f
                    ? ballRb.linearVelocity.normalized
                    : Vector3.right; // fallback if ball somehow stopped

                ballRb.linearVelocity = dir * resetSpeed;
            }
        }
        else if (type == Type.PaddleGrow)
        {
            Transform target = GetTargetPaddle(other.transform.position.x);
            if (target != null)
            {
                StartCoroutine(TemporaryPaddleGrow(target));
            }
        }

        StartCoroutine(Respawn());
    }

    // could probably use compare tag instead of comparing the X position
    Transform GetTargetPaddle(float ballX)
    {
        // Ball on left side -> affect left paddle; otherwise right paddle
        return (ballX < 0f) ? leftPaddle : rightPaddle;
    }

    IEnumerator TemporaryPaddleGrow(Transform paddle)
    {
        Vector3 originalScale = paddle.localScale;

        // Your paddles move along Z, so scale Z to change paddle "height"
        paddle.localScale = new Vector3(
            originalScale.x,
            originalScale.y,
            originalScale.z * paddleSizeMultiplier
        );

        yield return new WaitForSeconds(paddleGrowDuration);

        paddle.localScale = originalScale;
    }

    IEnumerator Respawn()
    {
        // Hide/disable powerup
        if (myCollider != null)
        {
            myCollider.enabled = false;
        }

        if (myRenderer != null)
        {
            myRenderer.enabled = false;
        }

        // respawn powerup
        yield return new WaitForSeconds(respawnTime);

        // Re-enable
        if (myCollider != null)
        {
            myCollider.enabled = true;
        }

        if (myRenderer != null)
        {
            myRenderer.enabled = true;
        }
    }
}
