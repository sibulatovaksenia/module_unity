using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float sideSpeed = 5f;
    public float jumpForce = 4f;
    public float boostSpeed = 10f;

    Rigidbody rb;
    Animator anim;
    Vector3 startPos;
    bool grounded = true;
    float normalSpeed;

    Renderer playerRenderer;
    Color originalColor;
    bool isBlinking = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        playerRenderer = GetComponentInChildren<Renderer>();

        startPos = transform.position;
        normalSpeed = forwardSpeed;

        if (playerRenderer != null)
            originalColor = playerRenderer.material.color;

        GameManager.Instance.OnGameOver += StopPlayer;
        GameManager.Instance.OnLifeLost += Blink;
    }

    void Update()
    {
        if (!GameManager.Instance.GameStarted) return;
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
        if (other.CompareTag("Finish"))
        {
            anim.SetTrigger("Victory");
            GameManager.Instance.FinishGame();
        }
        GameManager.Instance.FinishGame();
        if (other.CompareTag("Trap")) GameManager.Instance.LoseLife();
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
    void Blink()
    {
        if (!isBlinking)
            StartCoroutine(BlinkEffect());
    }

    IEnumerator BlinkEffect()
    {
        isBlinking = true;

        for (int i = 0; i < 4; i++)
        {
            playerRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.15f);

            playerRenderer.material.color = originalColor;
            yield return new WaitForSeconds(0.15f);
        }

        isBlinking = false;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLifeLost -= Blink;
            GameManager.Instance.OnGameOver -= StopPlayer;
        }
    }
}