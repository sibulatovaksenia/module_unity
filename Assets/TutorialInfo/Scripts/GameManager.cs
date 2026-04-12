using UnityEngine;
using System;
using System.IO;

[Serializable]
public class SaveData
{
    public int bestCoins;
    public float bestTime;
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

    public int BestCoins { get; private set; }
    public float BestTime { get; private set; }

    public event Action OnGameOver;

    string SavePath => Application.persistentDataPath + "/save.json";

    void Awake()
    {

        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load(); 
        Reset();

        OnGameOver += PrintGameOver;
    }

    void Update()
    {
        if (IsGameOver) return;

        Timer += Time.deltaTime;

        if (Timer >= timeLimit)
            Lose();
    }

    void OnApplicationQuit()
    {
        Save(); 
    }

    public void AddCoin()
    {
        Coins++;
        Debug.Log("Монет: " + Coins);
    }

    public void LoseLife()
    {
        if (IsGameOver) return;
        Lives--;
        Collisions++;
        Debug.Log("Життів: " + Lives);
        if (Lives <= 0) Lose();
    }


    void Lose()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        if (Coins > BestCoins)
        {
            BestCoins = Coins;
            BestTime = Timer;
        }

        Save();
        OnGameOver?.Invoke();
    }

    void PrintGameOver()
    {
        Debug.Log("====== GAME OVER ======");
        Debug.Log("Монет зібрано: " + Coins);
        Debug.Log("Час: " + Timer.ToString("F1") + " с");
        Debug.Log("Зіткнень: " + Collisions);
        Debug.Log("Рекорд: " + BestCoins + " монет за " + BestTime.ToString("F1") + " с");
    }

    public void FinishGame()
    {
        if (IsGameOver) return;

        IsGameOver = true;

        if (Coins > BestCoins)
        {
            BestCoins = Coins;
            BestTime = Timer;
        }

        Save();
        OnGameOver?.Invoke();

        Debug.Log("YOU WIN");
    }

    void Reset()
    {
        Lives = startLives;
        Coins = 0;
        Collisions = 0;
        Timer = 0f;
        IsGameOver = false;
    }

    void Save()
    {
        var d = new SaveData { bestCoins = BestCoins, bestTime = BestTime };
        File.WriteAllText(SavePath, JsonUtility.ToJson(d, true));
    }

    void Load()
    {
        if (!File.Exists(SavePath)) return;
        var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
        BestCoins = d.bestCoins;
        BestTime = d.bestTime;
    }
}