using UnityEngine;
using UnityEngine.InputSystem;

public class ScriptMovements : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] float speed = 5.0f;
    [SerializeField] float gravity = -9.81f;

    [Header("Inputs")]
    [SerializeField] InputActionReference movements;
    [SerializeField] InputActionReference mouse;

    [Header("Camera")]
    [SerializeField] Camera mainCamera;
    [SerializeField] float mouseSensitive = 18.0f;

    CharacterController characterController;

    float xAxis = 0f; // Vertical (arriba/abajo)
    float yAxis = 0f; // Horizontal (izquierda/derecha)
    float yVelocity = 0f; // Para gravedad

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // ================= INPUT =================
        Vector2 direction = movements.action.ReadValue<Vector2>();
        Vector2 lookAt = mouse.action.ReadValue<Vector2>();

        // ================= ROTACIÓN =================
        if (lookAt != Vector2.zero)
        {
            float mouseX = lookAt.x * mouseSensitive * Time.deltaTime;
            float mouseY = lookAt.y * mouseSensitive * Time.deltaTime;

            xAxis -= mouseY;
            xAxis = Mathf.Clamp(xAxis, -85f, 85f);

            yAxis += mouseX;

            // Rotación horizontal (personaje)
            transform.rotation = Quaternion.Euler(0f, yAxis, 0f);

            // Rotación vertical (cámara)
            mainCamera.transform.localRotation = Quaternion.Euler(xAxis, 0f, 0f);
        }

        // ================= MOVIMIENTO =================
        Vector3 move = Vector3.zero;

        if (direction != Vector2.zero)
        {
            Vector3 forward = mainCamera.transform.forward;
            Vector3 right = mainCamera.transform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            move = forward * direction.y + right * direction.x;
        }

        // ================= GRAVEDAD =================
        if (characterController.isGrounded && yVelocity < 0)
        {
            yVelocity = -2f; // pequeño empuje hacia el suelo
        }

        yVelocity += gravity * Time.deltaTime;
        move.y = yVelocity;

        // ================= APLICAR MOVIMIENTO =================
        characterController.Move(move * speed * Time.deltaTime);
    }

    private void OnEnable()
    {
        if (movements != null)
            movements.action.Enable();

        if (mouse != null)
            mouse.action.Enable();
    }

    private void OnDisable()
    {
        if (movements != null)
            movements.action.Disable();

        if (mouse != null)
            mouse.action.Disable();
    }
}