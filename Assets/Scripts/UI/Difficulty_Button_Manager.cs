using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class Difficulty_Button_Manager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private TextMeshProUGUI DifficultyInfo;
        [TextArea] [SerializeField] private string Description;

        private void Awake()
        {
            DifficultyInfo.text = "";
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            DifficultyInfo.text = Description;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            DifficultyInfo.text = "";
        }
    }
}