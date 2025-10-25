using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;

    public float baseSpeed = 12f;
    public float dashSpeed = 30f;
    private float gravity = -9.81f * 2;
    public Transform groundCheck;
    private float groundDistance = 0.4f;
    public LayerMask groundMask;
    private bool isGrounded = true;

    Vector3 velocity;
 

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }


    void Update()
    {
        //creates a sphere from the ground check posotion, check if the groundcheck.position is
        //touching the ground or groundMask
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        //falling down 
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (isGrounded == false)
        {
            
            velocity.y += gravity * Time.deltaTime;
        }

        //getting inputs 
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        //creating the moving vector 
        Vector3 move = transform.right * x + transform.forward * z; //transofrom right is the red
        //axsis -+ and forward is the blue axsis -+

        // moving the player dave
        controller.Move(move * baseSpeed * Time.deltaTime);

        controller.Move(velocity * Time.deltaTime);
        
        


    }
}
