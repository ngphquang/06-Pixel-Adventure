using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class Level_Buttons_Manager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI LevelButtonsText;
        [SerializeField] private TextMeshProUGUI BestText;
        private string SceneName;
        private int LevelIndex;

        public void SetUpLevelButton(int newLevelIndex)
        {
            LevelIndex = newLevelIndex;
            SceneName = $"Level {LevelIndex}";
            LevelButtonsText.text = $"Level {LevelIndex}";

            BestText.text = $"{BestTimeInfo()}  {FruitsInfo()}";
        }

        public void LoadLevel()
        {
            SceneManager.LoadScene(SceneName);
            PlayerPrefs.SetInt("GameDifficulty", Convert.ToInt32(Difficulty_Manager.Instance.Difficulty));
        }

        private string BestTimeInfo()
        {
            var bestTimeValue = PlayerPrefs.GetFloat($"Level{LevelIndex}BestTime", 0);
            var bestTimeDefaultText = bestTimeValue == 0 ? "??" : $"{bestTimeValue:00}";

            return $"B: {bestTimeDefaultText}s";
        }

        private string FruitsInfo()
        {
            var totalFruitsAmount = PlayerPrefs.GetInt($"Level{LevelIndex}TotalFruits", -1);
            var totalFruitsText = totalFruitsAmount == -1 ? "??" : totalFruitsAmount.ToString();
            var fruitsCollected = PlayerPrefs.GetFloat($"Level{LevelIndex}FruitsCollected", 0);

            return $"F: {fruitsCollected}/{totalFruitsText}";
        }
    }
}