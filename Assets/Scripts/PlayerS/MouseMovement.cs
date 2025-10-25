using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    private float mouseSensitivity = 200f;

    float xRotation = 0f;
    float yRotation = 0f;

    private float topClamp = -60f;
    private float bottomClamp = 60f;



    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {

        // getting mouse inputs 
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        //roataion for looking up and down can change to a plus to invert
        xRotation -= mouseY;

        //clamp perspective 
        xRotation = Mathf.Clamp(xRotation, topClamp, bottomClamp);

        //rotation for looking left/right
        yRotation += mouseX;

        //apply new postion 
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);


    }
}
