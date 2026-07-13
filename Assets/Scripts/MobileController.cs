using UnityEngine;

public class MobileController : MonoBehaviour
{
    public float moveSpeed = 6;
    private Rigidbody rb;
    private UIJoystick joystick;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        joystick = FindObjectOfType<UIJoystick>(); // Pastikan hanya ada 1 joystick di scene
    }

    void Update()
    {
        // Dapatkan arah input dari joystick
        Vector2 joystickInput = joystick.Direction;
        Vector3 moveDirection = new Vector3(joystickInput.x, 0, joystickInput.y);

        // Konversi arah relatif ke kamera
        moveDirection = Camera.main.transform.TransformDirection(moveDirection);
        moveDirection.y = 0;

        // Gerakkan karakter
        if (moveDirection != Vector3.zero)
        {
            rb.velocity = moveDirection * moveSpeed;
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }
    }
}