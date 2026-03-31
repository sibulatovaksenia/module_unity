using UnityEngine;

public class GameEventHandler : MonoBehaviour
{
    void OnEnable()
    {
        // Підписуємось на подію програшу
        GameStorage.OnPlayerLose += ShowLoseMessage;
    }

    void OnDisable()
    {
        // Відписуємось
        GameStorage.OnPlayerLose -= ShowLoseMessage;
    }

    // Виводимо повідомлення в консоль
    void ShowLoseMessage()
    {
        Debug.Log("=== ГРА ЗАВЕРШЕНА ===");
        Debug.Log("Монети зібрано: " + GameStorage.Instance.coins);
        Debug.Log("Час гри: " + GameStorage.Instance.timer.ToString("F1") + " сек");

        // Виводимо таблицю рекордів
        Debug.Log("--- Рекорди ---");
        for (int i = 0; i < GameStorage.Instance.records.Count; i++)
        {
            var r = GameStorage.Instance.records[i];
            Debug.Log("Спроба " + (i + 1) + ": монети=" + r.coins + " час=" + r.time.ToString("F1") + "с");
        }
    }
}