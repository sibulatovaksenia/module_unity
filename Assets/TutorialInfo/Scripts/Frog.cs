using UnityEngine;
using UnityEngine.InputSystem; 
using TMPro;

public class Frog : MonoBehaviour
{
    public int maxJumps = 5;
    public float jumpSpeed = 10f;
    public float jumpHeight = 2f;

    public TextMeshProUGUI statusText;

    private int currentJumps = 0;
    private bool isMoving = false;

    private Vector3 startPos;
    private Vector3 endPos;
    private float journeyLength;
    private float startTime;

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && !isMoving && currentJumps < maxJumps)
        {
            HandleClick();
        }
        if (isMoving)
        {
            PerformJump();
        }
    }

    void HandleClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("Leaf"))
            {
                startPos = transform.position;
                endPos = new Vector3(hit.point.x, transform.position.y, hit.point.z);

                journeyLength = Vector3.Distance(startPos, endPos);
                startTime = Time.time;

                currentJumps++;
                isMoving = true;
                UpdateUI();
            }
        }
    }

    void PerformJump()
    {
        float distCovered = (Time.time - startTime) * jumpSpeed;
        float fractionOfJourney = distCovered / journeyLength;

        if (fractionOfJourney < 1f)
        {
            Vector3 currentPos = Vector3.Lerp(startPos, endPos, fractionOfJourney);
            float yOffset = Mathf.Sin(fractionOfJourney * Mathf.PI) * jumpHeight;
            currentPos.y += yOffset;

            transform.position = currentPos;
        }
        else
        {
            transform.position = endPos;
            isMoving = false;
        }
    }

    void UpdateUI()
    {
        if (statusText != null)
        {
            if (currentJumps >= maxJumps)
            {
                statusText.text = "Стрибки закінчилися!";
                statusText.color = Color.red;
            }
            else
            {
                statusText.text = "Залишилось стрибків: " + (maxJumps - currentJumps);
                statusText.color = Color.white;
            }
        }
    }
}