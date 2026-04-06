using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f; // normal movement speed
    public float sprintSpeed = 10f; // faster speed when holding shift
    public float jumpHeight = 2f; // how high the player can jump

    public float gravity = -9.81f; //gravity value 

    private Vector3 velocity; // tracks vertical movement (falling/jumping)
    private bool isGrounded; // checks if the player is touching the ground

    private CharacterController controller; // handles movement andcollisions

    void Start()
    {
        controller = GetComponent<CharacterController>(); // get the character controller
    }

    void Update()
    {
        isGrounded = controller.isGrounded; // check if player is on the ground

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // small downforce to keep player grounded
        }

        float x = Input.GetAxis("Horizontal"); // left/right movement
        float z = Input.GetAxis("Vertical");   // forward/backward movement
        Vector3 move = transform.right * x + transform.forward * z; // movement direction

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed; // sprint or walk
        controller.Move(move * currentSpeed * Time.deltaTime); // move the player

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity); // jump calculation
        }

        velocity.y += gravity * Time.deltaTime; // apply gravity 
        controller.Move(velocity * Time.deltaTime); // apply vertical movement
    }
}
