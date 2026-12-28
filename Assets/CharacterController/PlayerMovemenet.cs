using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovemenet : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpForce = 1.5f;
    [SerializeField] private float gravity = -25f;


    [Header("Bakis")]
    [SerializeField] private Transform cam;
    [SerializeField] private float sensitivity = 0.1f;


    [Header("Dash")]
    [SerializeField] float dashSpeed = 30f;
    [SerializeField] float dashTime = .4f;
    [SerializeField] float dashCoolDown = 1.0f;
    private float coolDownTimer;
    Vector3 dashDirection;

    [SerializeField] float normalFOV = 75f;
    [SerializeField] float dashFOV = 100f;
    private Camera playerCam;

    private float dashTimer;
    private CharacterController controller;
    private float verticalSpeed;
    private float picth;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        playerCam = cam.GetComponent<Camera>();
    }

    void Update()
    {
        Move();

        Look();

        if (transform.position.y < -10)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        UpdateFOV();
    }


    private void Move()
    {
        Keyboard kb = Keyboard.current;


        float x = 0f;
        float y = 0f;

        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        if (kb.wKey.isPressed) y += 1f;
        if (kb.sKey.isPressed) y -= 1f;


        Vector3 direction = (transform.right * x + transform.forward * y).normalized;
        coolDownTimer -= Time.deltaTime;
        if (kb.leftShiftKey.wasPressedThisFrame && coolDownTimer <= 0)
        {
            dashDirection = direction;
            if (direction == Vector3.zero)
            {
                dashDirection = transform.forward;
            }
            dashTimer = dashTime;
            coolDownTimer = dashCoolDown;
        }

        if (dashTimer > 0)
        {
            dashTimer -= Time.deltaTime;
            verticalSpeed = 0;
            controller.Move(dashDirection * dashSpeed * Time.deltaTime);
            return;
        }

        if (controller.isGrounded && verticalSpeed < 0)
        {
            verticalSpeed = -2f;
        }

        if (controller.isGrounded && kb.spaceKey.wasPressedThisFrame)
        {
            verticalSpeed = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        verticalSpeed += gravity * Time.deltaTime;

        Vector3 velocity = direction * speed + Vector3.up * verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
    }


    private void Look()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * sensitivity;

        transform.Rotate(0, mouse.x, 0);

        picth = Mathf.Clamp(picth - mouse.y, -85, 85);

        cam.localRotation = Quaternion.Euler(picth, 0, 0);
    }

    private void UpdateFOV()
    {
        float target = normalFOV;
        if (dashTimer > 0)
        {
            target = dashFOV;
        }
        float current = playerCam.fieldOfView;
        playerCam.fieldOfView = Mathf.Lerp(current, target, 10 * Time.fixedDeltaTime);
    }
}
