using UnityEngine;
using System.Collections;

public class Coin : MonoBehaviour
{
    private Animator animator;
    private Collider coinCollider;

    void Start()
    {
        animator = GetComponent<Animator>();
        coinCollider = GetComponent<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddCoin();

            coinCollider.enabled = false;

            if (animator != null)
            {
                animator.SetTrigger("Collect");
                StartCoroutine(DestroyAfterAnimation());
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}