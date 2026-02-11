using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    public float maxTravelHeight;
    public float minTravelHeight;
    public float speed;
    public float collisionBallSpeedUp = 1.5f;
    
    [SerializeField] InputActionReference inputAction;
    
    public AudioClip paddleHit;

    public float minPitch = 0.9f;
    public float maxPitch = 1.2f;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    void OnEnable()
    {
        inputAction.action.Enable();
    }

    void OnDisable()
    {
        inputAction.action.Disable();
    }

    void Update()
    {
        float direction = inputAction.action.ReadValue<float>();
        Vector3 newPosition = transform.position + new Vector3(0, 0, direction) * speed * Time.deltaTime;
        newPosition.z = Mathf.Clamp(newPosition.z, minTravelHeight, maxTravelHeight);

        transform.position = newPosition;
    }

    void OnCollisionEnter(Collision other)
    {
        // Get world-space bounds
        var paddleBounds = GetComponent<BoxCollider>().bounds;
        
        float paddleCenterZ = paddleBounds.center.z;
        float paddleHalfHeight = paddleBounds.extents.z;
        
        float hitZ = other.GetContact(0).point.z;

        // Get a parameterized value roughly in the -1 to 1 range for where the ball hits
        float normalizedHit = (hitZ - paddleCenterZ) / paddleHalfHeight;
        
        // Cap it so that it stay within range (happens when hitting the corner of the paddle)
        float bounceDirection = Mathf.Clamp(normalizedHit, -1f, 1f);

        // Ideally we would use linearVelocity here.  Unfortunately, it is 0-length during the collision
        Vector3 currentVelocity = other.relativeVelocity;

        // The flipped sign will change the velocity direction appropriately for both paddles
        float newSign = -Mathf.Sign(currentVelocity.x);

        // Change the velocity between -60 to 60 degrees based on where it hit the paddle
        float newSpeed = currentVelocity.magnitude * collisionBallSpeedUp;
        float newAngle = 60f * bounceDirection * Mathf.Deg2Rad;
        
        // Calculate new velocity vector - using trig and scaled by new speed
        Vector3 newVelocity = new Vector3(newSign * Mathf.Cos(newAngle), 0f, Mathf.Sin(newAngle)) * newSpeed;
        other.rigidbody.linearVelocity = newVelocity;
        
        
        //Debug.Log($"I hit the {other.collider.name}");

        // Compare tag for "ball" on Ball game object
        if (other.gameObject.CompareTag("ball"))
        {
            Rigidbody ballRb = other.gameObject.GetComponent<Rigidbody>();
            // Get the ball's current speed (0 if the Rigidbody wasn't found)
            float speed = ballRb != null ? ballRb.linearVelocity.magnitude : 0f;
            // Convert the current speed into a 0–1 value where 2 = 0 and 12 = 1 (clamped if outside the range)
            float t = Mathf.InverseLerp(2f, 12f, speed);
            // adjust the pitch of the ball audio based on clamped speed (t)
            audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, t);

            // Play the audio
            audioSource.PlayOneShot(paddleHit);
        }

        // Debug.DrawRay(other.transform.position, newVelocity, Color.yellow);
        // Debug.Break();
    }
}
