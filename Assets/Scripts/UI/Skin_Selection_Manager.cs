using Players;
using TMPro;
using UnityEngine;

namespace UI
{
    [System.Serializable]
    public struct Skin
    {
        public string SkinName;
        public int SkinPrice;
        public bool SkinIsUnlocked;
    }

    public class Skin_Selection_Manager : MonoBehaviour
    {
        [SerializeField] Skin[] Skins;

        [Header("UI References")] [SerializeField]
        private int CurrentSkinIndex;

        [SerializeField] private Animator SkinAnimator;
        [SerializeField] private TextMeshProUGUI BuyText;
        [SerializeField] private TextMeshProUGUI PriceText;
        [SerializeField] private TextMeshProUGUI BankText;
        private Level_Selection_Manager LevelSelectionManager;
        private Main_Menu_Manager MainMenuManager;
        private int MaxSkinIndex;

        private void Awake()
        {
            MaxSkinIndex = SkinAnimator.layerCount - 1;
        }

        private void Start()
        {
            LoadUnlockedSkin();
            UpdateSkinDisplay();
            MainMenuManager = GetComponentInParent<Main_Menu_Manager>();
            LevelSelectionManager =
                MainMenuManager
                    .GetComponentInChildren<
                        Level_Selection_Manager>(
                        true); //(true) make that we will find the component even when it's disabled.
        }

        private void LoadUnlockedSkin()
        {
            for (var i = 0; i < Skins.Length; i++)
            {
                var skinUnlocked = PlayerPrefs.GetInt(Skins[i].SkinName + "Unlocked", 0) == 1;
                if (skinUnlocked || i == 0) Skins[i].SkinIsUnlocked = true;
            }
        }

        public void NextSkin()
        {
            CurrentSkinIndex++;
            if (CurrentSkinIndex > MaxSkinIndex) CurrentSkinIndex = 0;

            UpdateSkinDisplay();
        }

        public void PreviousSkin()
        {
            CurrentSkinIndex--;
            if (CurrentSkinIndex < 0) CurrentSkinIndex = MaxSkinIndex;

            UpdateSkinDisplay();
        }

        private void UpdateSkinDisplay()
        {
            BankText.text = $"Bank: ${FruitsInBank().ToString()}";
            for (var i = 0; i <= MaxSkinIndex; i++)
            {
                SkinAnimator.SetLayerWeight(i, 0);
            }

            SkinAnimator.SetLayerWeight(CurrentSkinIndex, 1);

            if (Skins[CurrentSkinIndex].SkinIsUnlocked)
            {
                PriceText.transform.parent.gameObject.SetActive(false);
                BuyText.text = "Select";
            }
            else
            {
                PriceText.transform.parent.gameObject.SetActive(true);
                PriceText.text = $"Price: ${Skins[CurrentSkinIndex].SkinPrice.ToString()}";
                BuyText.text = "Buy";
            }
        }

        private void BuySkin(int skinIndex)
        {
            if (!HasEnoughFruits(Skins[skinIndex].SkinPrice))
            {
                print("Not enough Fruits");
                return;
            }

            var skinName = Skins[skinIndex].SkinName;
            Skins[skinIndex].SkinIsUnlocked = true;

            PlayerPrefs.SetInt(skinName + "Unlocked", 1);
        }

        private static int FruitsInBank()
        {
            return PlayerPrefs.GetInt("TotalFruitsInBank");
        }

        private static bool HasEnoughFruits(int price)
        {
            if (FruitsInBank() < price) return false;
            PlayerPrefs.SetInt("TotalFruitsInBank", FruitsInBank() - price);
            return true;
        }

        public void SelectSkin()
        {
            if (!Skins[CurrentSkinIndex].SkinIsUnlocked)
            {
                BuySkin(CurrentSkinIndex);
            }
            else
            {
                Skin_Manager.Instance.SetSkinIndex(CurrentSkinIndex);
                MainMenuManager.SwitchUI(LevelSelectionManager.gameObject);
            }

            UpdateSkinDisplay();
        }
    }
}