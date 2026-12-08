using UnityEngine;

public enum DifficultyType
{
    Easy,
    Medium,
    Hard
}

public class Difficulty_Manager : MonoBehaviour
{
    public static Difficulty_Manager Instance;
    public DifficultyType Difficulty;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetDifficulty(DifficultyType newDifficulty)
    {
        Difficulty = newDifficulty;
    }
}