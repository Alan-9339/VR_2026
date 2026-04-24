using UnityEngine;

public class SimpleKeyboardControl : MonoBehaviour
{
    public float speed = 3.0f;
    public float sensitivity = 2.0f;
    private CharacterController controller;
    private float rotationX = 0;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        // Esto bloquea el mouse en el centro para que sea como un FPS
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. Rotación con el Mouse (Cámara)
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        transform.Rotate(Vector3.up * mouseX);

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        // Aplicar rotación a la cámara hija del OVR
        Camera.main.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

        // 2. Movimiento con WASD
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * speed * Time.deltaTime);

        // Salir del modo bloqueo con Escape
        if (Input.GetKeyDown(KeyCode.Escape))
            Cursor.lockState = CursorLockMode.None;
    }
}