using UnityEngine;

public class Trap : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Якщо гравець торкнувся пастки
        if (other.CompareTag("Player"))
        {
            GameStorage.Instance.LoseLife();
        }
    }
}