using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float sideSpeed = 5f;
    public float jumpForce = 7f;

    public float normalSpeed = 5f;
    public float boostSpeed = 10f;
    public float boostDuration = 3f;
    private float boostTimer = 0f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        normalSpeed = forwardSpeed;

        // «упин€Їмо гравц€ при програш≥
        GameStorage.OnPlayerLose += StopPlayer;
    }

    void OnDestroy()
    {
        GameStorage.OnPlayerLose -= StopPlayer;
    }

    void Update()
    {
        // якщо гра зак≥нчена Ч н≥чого не робимо
        if (GameStorage.Instance.gameOver) return;

        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        float moveX = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            moveX = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            moveX = 1f;

        transform.Translate(Vector3.right * moveX * sideSpeed * Time.deltaTime);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && boostTimer <= 0f)
        {
            boostTimer = boostDuration;
            forwardSpeed = boostSpeed;
        }

        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0f)
                forwardSpeed = normalSpeed;
        }

        if (transform.position.y < -5f)
            ResetToStart();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin") || other.CompareTag("Trap"))
            return; // обробл€Їтьс€ в ≥нших скриптах

        forwardSpeed = 0f;
        sideSpeed = 0f;
    }

    void StopPlayer()
    {
        forwardSpeed = 0f;
        sideSpeed = 0f;
    }

    void ResetToStart()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}