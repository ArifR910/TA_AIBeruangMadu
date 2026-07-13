using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float[] speeds = new float[3]; // [Lambat, Sedang, Cepat]
    public int currentSpeedIndex = 1; // Default: Sedang

    [Header("Look Settings")]
    public float lookSensitivity = 2f;
    private float rotationY = 0f;


    [Header("UI References")]
    public Button[] speedButtons;

    private Rigidbody rb;
    private UIJoystick movementJoystick;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        movementJoystick = FindObjectOfType<UIJoystick>();

        // Inisialisasi tombol
        for (int i = 0; i < speedButtons.Length; i++)
        {
            int index = i; // Capture index untuk closure
            speedButtons[i].onClick.AddListener(() => ChangeSpeed(index));
        }

        UpdateButtonColors();
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Vector2 delta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            rotationY += delta.x * lookSensitivity;
            transform.rotation = Quaternion.Euler(0, rotationY, 0);
        }
    }

    void FixedUpdate()
    {
        Vector2 joystickInput = movementJoystick.Direction;
        Vector3 moveDirection = new Vector3(-joystickInput.x, 0, -joystickInput.y); // 🔁 balik X & Z

        moveDirection = Quaternion.Euler(0, rotationY, 0) * moveDirection;
        moveDirection.y = 0;

        rb.velocity = moveDirection.normalized * speeds[currentSpeedIndex];
    }


    public void ChangeSpeed(int newIndex)
    {
        currentSpeedIndex = Mathf.Clamp(newIndex, 0, speeds.Length - 1);
        UpdateButtonColors();
    }

    void UpdateButtonColors()
    {
        for (int i = 0; i < speedButtons.Length; i++)
        {
            speedButtons[i].image.color = i == currentSpeedIndex ? Color.yellow : Color.white;
        }
    }
}