using UnityEngine;

public class Coin : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // якщо гравець торкнувс€ монети
        if (other.CompareTag("Player"))
        {
            GameStorage.Instance.AddCoin();
            gameObject.SetActive(false); // ховаЇмо монету
        }
    }
}