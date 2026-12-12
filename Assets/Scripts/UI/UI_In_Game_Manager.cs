using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace UI
{
    public class UI_In_Game_Manager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private TextMeshProUGUI FruitsText;
        [SerializeField] private PlayerInput PlayerInput;
        [SerializeField] private GameObject PauseMenuUI;
        public static UI_In_Game_Manager Instance;
        private bool IsPaused;

        public Fade_Effect_Manager FadeEffectManager { get; private set; } //Readonly

        private void Awake()
        {
            Instance = this;
            FadeEffectManager = GetComponentInChildren<Fade_Effect_Manager>();
        }

        private void Start()
        {
            FadeEffectManager.ScreenFadeEffect(0, 1f);
        }

        public void UpdateFruitsUI(int collectedFruits, int totalFruits)
        {
            FruitsText.text = $"{collectedFruits}/{totalFruits}";
        }

        public void UpdateTimerUI(float timer)
        {
            TimerText.text = $"{timer:00}s"; //== ToString("00")
        }

        public void PauseButton() //???
        {
            CheckPlayerInput();
            IsPaused = !IsPaused;
            if (IsPaused)
            {
                Time.timeScale = 0f;
                PauseMenuUI.SetActive(true);
            }
            else
            {
                Time.timeScale = 1f;
                PauseMenuUI.SetActive(false);
            }
        }

        public void GoToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }

        private void CheckPlayerInput()
        {
            if (PlayerInput) return;
            var player = GameObject.FindWithTag("Player");
            PlayerInput = player.GetComponent<PlayerInput>();
        }
    }
}