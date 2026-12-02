using Cargo;
using TMPro;
using UnityEngine;
using Upgrades;

namespace UI
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI textBucks;
        [SerializeField] private TMP_Text textGroundCargo;
        [SerializeField] private GameObject upgradePanel;
        private void Awake()
        {
            CargoManager.GroundCargoCountChanged += UpdateCargoCount;
            UpgradeManager.BucksChanged += OnBucksChanged;
        }

        private void OnBucksChanged()
        {
            textBucks.text = $"Bucks: {UpgradeManager.Bucks}";
        }

        private void UpdateCargoCount(int count)
        {
            textGroundCargo.text = $"Ground Cargo: {count}";
        }

        public void ToggleUpgradePanel()
        {
            if (upgradePanel) upgradePanel.SetActive(!upgradePanel.activeSelf);
        }
    }
}