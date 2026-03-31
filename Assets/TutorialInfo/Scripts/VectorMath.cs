using UnityEngine;
using TMPro; 

public class VectorMath : MonoBehaviour
{
    public TMP_Text resultText;

    void Start()
    {
        Vector3 v1 = new Vector3(5f, 5f, -7f);
        Vector3 v2 = new Vector3(8f, 0f, -6f);

        Vector3 difference = v1 - v2;
        float sqrLength = difference.sqrMagnitude;

        if (resultText != null)
        {

            resultText.text = $"Різниця векторів: {difference}\n" +
                              $"Квадрат довжини їх різниці: {sqrLength}";
        }
        else
        {
            Debug.LogError("Помилка");
        }
    }
}