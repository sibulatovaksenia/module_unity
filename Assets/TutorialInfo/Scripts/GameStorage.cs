using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;

// Один запис у таблиці рекордів
[Serializable]
public class RecordEntry
{
    public int coins;
    public float time;
}

// Всі дані для збереження у файл
[Serializable]
public class SaveData
{
    public List<RecordEntry> records = new List<RecordEntry>();
}

public class GameStorage : MonoBehaviour
{
    // Singleton — єдиний екземпляр
    public static GameStorage Instance;

    // Подія програшу
    public static event Action OnPlayerLose;

    // Налаштування
    public int startLives = 3;
    public float timeLimit = 60f;

    // Поточні дані
    public int lives;
    public int coins;
    public float timer;
    public bool gameOver;

    // Таблиця рекордів
    public List<RecordEntry> records = new List<RecordEntry>();

    // Шлях до файлу збереження
    string savePath;

    void Awake()
    {
        // Якщо вже є екземпляр — знищуємо цей
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Application.persistentDataPath + "/save.json";
        LoadData();
        ResetGame();
    }

    void Update()
    {
        if (gameOver) return;

        // Рахуємо час
        timer += Time.deltaTime;

        // Якщо час вийшов — програш
        if (timer >= timeLimit)
        {
            Debug.Log("Час вийшов!");
            TriggerLose();
        }
    }

    // Додати монету
    public void AddCoin()
    {
        coins++;
        Debug.Log("Монети: " + coins);
    }

    // Втратити життя
    public void LoseLife()
    {
        if (gameOver) return;

        lives--;
        Debug.Log("Життя: " + lives);

        if (lives <= 0)
        {
            TriggerLose();
        }
    }

    // Запустити програш
    void TriggerLose()
    {
        if (gameOver) return;
        gameOver = true;

        // Зберігаємо результат у рекорди
        records.Add(new RecordEntry { coins = coins, time = timer });

        SaveData();

        // Викликаємо подію
        OnPlayerLose?.Invoke();
    }

    // Скинути гру
    public void ResetGame()
    {
        lives = startLives;
        coins = 0;
        timer = 0f;
        gameOver = false;
    }

    // Зберегти у JSON файл
    void SaveData()
    {
        SaveData data = new SaveData();
        data.records = records;
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Збережено: " + savePath);
    }

    // Завантажити з JSON файлу
    void LoadData()
    {
        if (!File.Exists(savePath)) return;

        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        records = data.records;
        Debug.Log("Завантажено " + records.Count + " рекордів");
    }

    // Зберегти при виході з гри
    void OnApplicationQuit()
    {
        SaveData();
    }
}