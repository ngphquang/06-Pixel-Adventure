using UnityEngine;

namespace UI
{
    public class Difficulty_Menu_Manager : MonoBehaviour
    {
        private Difficulty_Manager DifficultyManager;

        private void Start()
        {
            DifficultyManager = Difficulty_Manager.Instance;
        }

        public void SetEasyMode()
        {
            DifficultyManager.SetDifficulty(DifficultyType.Easy);
        }

        public void SetMediumMode()
        {
            DifficultyManager.SetDifficulty(DifficultyType.Medium);
        }

        public void SetHardMode()
        {
            DifficultyManager.SetDifficulty(DifficultyType.Hard);
        }
    }
}