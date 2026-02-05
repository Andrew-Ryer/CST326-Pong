using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController : MonoBehaviour
{
    public float paddleSpeed = 4f;
    public float minZ = -3f;
    public float maxZ = 3f;

    public InputActionReference moveAction;

    void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.action.Disable();
        }
    }

    void Update()
    {
        if (moveAction == null)
        {
            return;
        }

        Vector2 input = moveAction.action.ReadValue<Vector2>();
        float move = input.y; // up/down axis

        Vector3 pos = transform.position;
        pos.z = Mathf.Clamp(pos.z + move * paddleSpeed * Time.deltaTime, minZ, maxZ);
        transform.position = pos;
    }
}


    
    // public void Move(float input)
    // {
    //     Vector3 position = transform.position;
    //     position.z = Mathf.Clamp(position.z + input * paddleSpeed * Time.deltaTime, minZ, maxZ);
    //     transform.position = position;
    // }
    
    // private float movementZ;
    //
    // private Rigidbody rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // void Start()
    // {
    //     // rb = GetComponent <Rigidbody>();
    // }

    // void OnMove (InputValue movementValue)
    // {
    //     Vector3 movementVector = movementValue.Get<Vector3>();
    //     movementZ = movementVector.z;
    // }
    //
    // private void FixedUpdate() 
    // {
    //     Vector3 movement = new Vector3 (0f, 0f, movementZ);
    //     rb.AddForce(movement * paddleSpeed, ForceMode.Force); 
    // }

    // Update is called once per frame
    // void Update()
    // {
    //     if (Keyboard.current.wKey.isPressed)
    //     {
    //         // Vector3 force = new Vector3(0f, 0f, forceStrength);
    //         // Rigidbody rb = GetComponent<Rigidbody>();
    //         // rb.AddForce(force,  ForceMode.Force);
    //         
    //         Vector3 newPosition = transform.position + new Vector3(0f, 0f, paddleSpeed) * Time.deltaTime;
    //         newPosition.z = Mathf.Clamp(newPosition.z, -10f, maxZ);
    //         
    //         transform.position = newPosition;
    //         
    //         //transform.position += new Vector3(0f, 0f, paddleSpeed) * Time.deltaTime;
    //     }
    //     
    //     if (Keyboard.current.sKey.isPressed)
    //     {
    //         Vector3 force = new Vector3(0f, 0f, -forceStrength);
    //         Rigidbody rb = GetComponent<Rigidbody>();
    //         rb.AddForce(force,  ForceMode.Force);
    //         //transform.position += new Vector3(0f, 0f, -paddleSpeed) * Time.deltaTime;
    //     }
    // }

/**
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 0; 
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    
    private Rigidbody rb;
    
    private int count;
    
    private float movementX;
    private float movementY;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent <Rigidbody>(); 
        count = 0; 
        SetCountText();
        winTextObject.SetActive(false);
    }

    void OnMove (InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x; 
        movementY = movementVector.y; 
    }
    
    void SetCountText() 
    {
        countText.text =  "Count: " + count.ToString();
        if (count >= 7)
        {
            winTextObject.SetActive(true);
        }
    }
    
    private void FixedUpdate() 
    {
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);
        rb.AddForce(movement * speed); 
    }
    
    void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.CompareTag("PickUp")) 
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            
            SetCountText();
        }
    }
}
*/