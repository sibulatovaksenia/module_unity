using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;

[Serializable]
public class RecordEntry
{
    public string login;
    public int coins;
    public float time;
    public int collisions;
}

[Serializable]
public class SaveData
{
    public List<RecordEntry> records = new List<RecordEntry>();
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Налаштування")]
    public int startLives = 3;
    public float timeLimit = 60f;

    public int Lives { get; private set; }
    public int Coins { get; private set; }
    public int Collisions { get; private set; }
    public float Timer { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsWin { get; private set; }
    public bool GameStarted { get; private set; }
    public string CurrentLogin { get; set; } = "Player";

    public List<RecordEntry> Records { get; private set; } = new List<RecordEntry>();

    public event Action OnGameOver;
    public event Action OnCoinCollected;
    public event Action OnLifeLost;

    string SavePath => Application.persistentDataPath + "/save.json";

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void StartSession()
    {
        ResetSession();
        GameStarted = true;
    }

    void Update()
    {
        if (IsGameOver || !GameStarted) return;
        Timer += Time.deltaTime;
        if (Timer >= timeLimit) Lose();
    }

    void OnApplicationQuit() => Save();

    public void AddCoin()
    {
        Coins++;
        OnCoinCollected?.Invoke();
    }

    public void LoseLife()
    {
        if (IsGameOver) return;
        Lives--;
        Collisions++;
        OnLifeLost?.Invoke();
        if (Lives <= 0) Lose();
    }

    public void FinishGame()
    {
        if (IsGameOver) return;
        IsWin = true;
        IsGameOver = true;
        AddRecord();
        OnGameOver?.Invoke();
    }

    public void RestartGame()
    {
        ResetSession();
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Save();
        Application.Quit();
    }

    void Lose()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        IsWin = false;
        AddRecord();
        OnGameOver?.Invoke();
    }

    void AddRecord()
    {
        Records.Add(new RecordEntry
        {
            login = CurrentLogin,
            coins = Coins,
            time = Mathf.Round(Timer * 10f) / 10f,
            collisions = Collisions
        });
        Records.Sort((a, b) =>
            a.coins != b.coins ? b.coins - a.coins : a.time.CompareTo(b.time));
        Save();
    }

    void ResetSession()
    {
        Lives = startLives;
        Coins = 0;
        Collisions = 0;
        Timer = 0f;
        IsGameOver = false;
        IsWin = false;
        GameStarted = false;
    }

    void Save()
    {
        File.WriteAllText(SavePath, JsonUtility.ToJson(new SaveData { records = Records }, true));
    }

    void Load()
    {
        if (!File.Exists(SavePath)) return;
        var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
        if (d?.records != null) Records = d.records;
    }
}