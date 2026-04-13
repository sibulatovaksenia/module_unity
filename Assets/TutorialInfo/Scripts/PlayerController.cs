using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float sideSpeed = 5f;
    public float jumpForce = 4f;
    public float boostSpeed = 10f;

    Rigidbody rb;
    Vector3 startPos;
    bool grounded = true;
    float normalSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        normalSpeed = forwardSpeed;
        GameManager.Instance.OnGameOver += StopPlayer;
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;

        float x = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x = 1f;

        forwardSpeed = Keyboard.current.leftShiftKey.isPressed ? boostSpeed : normalSpeed;

        rb.MovePosition(rb.position +
            (Vector3.forward * forwardSpeed + Vector3.right * x * sideSpeed) * Time.deltaTime);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && grounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            grounded = false;
        }

        if (transform.position.y < -5f) ResetPos();
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.contacts[0].normal.y > 0.5f) grounded = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish")) GameManager.Instance.FinishGame();
        if (other.CompareTag("Trap")) GameManager.Instance.LoseLife();
        if (other.CompareTag("Coin")) { GameManager.Instance.AddCoin(); Destroy(other.gameObject); }
    }

    void ResetPos()
    {
        transform.position = startPos;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        forwardSpeed = normalSpeed;
    }

    void StopPlayer()
    {
        forwardSpeed = 0f; sideSpeed = 0f;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}