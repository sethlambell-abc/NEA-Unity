using UnityEngine;
using UnityEngine.UI;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f; // mouse responsiveness. how fast it moves with the mouse
    public Transform playerBody; // makes it so that the player moves with it
    public Slider sensitivitySlider; // slider to change sens

    private float xRotation = 0f; // keeps track of how far the camera is titled on the y axis

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //locks and hides the cursor

        if (sensitivitySlider != null) // sets up sensitivity slider
        {
            sensitivitySlider.value = mouseSensitivity; // slider starts at current sensitivity
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity); // update sensitivity based on slider input
        }
    }

    void Update()
    { 
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime; // reads mouse input on x axis
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime; // does the same for the y axis

        xRotation -= mouseY; // inverts so that moving the mouse up makes the player look up
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // stops the camera from flipping if the player looks to far up
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // apply rotation to camera

        playerBody.Rotate(Vector3.up * mouseX); //spins on the x axis
    }

    public void SetSensitivity(float newSensitivity)
    {
        mouseSensitivity = newSensitivity; // sensitivity updates with the slider
    }
}


