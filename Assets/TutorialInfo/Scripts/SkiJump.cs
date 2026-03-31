using UnityEngine;
using UnityEngine.InputSystem;

public class SkiJump : MonoBehaviour
{
    public float jumpForce = 7f;
    public float slideSpeed = 15f;
    public float forwardForce = 5f;

    private Rigidbody rb;
    private bool canJump = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {

        if (Keyboard.current.spaceKey.wasPressedThisFrame && canJump)
        {
            Jump();
        }
    }

    void Jump()
    {
        canJump = false;

        Vector3 jumpVector = (Vector3.up * jumpForce) + (transform.forward * forwardForce);
        rb.AddForce(jumpVector, ForceMode.Impulse);

        Debug.Log("Стрибок виконано!");
    }

    private void OnCollisionEnter(Collision collision)
    {
        canJump = true;
    }
}
