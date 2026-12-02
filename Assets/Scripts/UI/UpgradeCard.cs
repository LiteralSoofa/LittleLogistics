using System;
using Scriptables.UpgradeDefinition;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Upgrades;

namespace UI
{
    public class UpgradeCard : MonoBehaviour
    {
        [SerializeField] private TMP_Text textUpgradeName;
        [SerializeField] private TMP_Text textLevel;
        [SerializeField] private TMP_Text textCost;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private UpgradeDefinition upgradeDefinition;
        private int curLevel;
        
        public static event Action<UpgradeCard> UpgradeComplete;

        private void Awake()
        {
            UpgradeManager.BucksChanged += OnBucksChanged;
            textUpgradeName.text = upgradeDefinition.Name;
            textLevel.text = $"Level: {curLevel + 1}";
            textCost.text = $"Cost: {GetNextPrice()}";

            if (UpgradeManager.Bucks < upgradeDefinition.LevelPrices[curLevel])
            {
                upgradeButton.interactable = false;
            }
        }

        private void OnBucksChanged()
        {
            if (upgradeDefinition.MaxLevel == curLevel)
            {
                upgradeButton.interactable = false;
                return;
            }
            
            if (UpgradeManager.Bucks < upgradeDefinition.LevelPrices[curLevel])
            {
                upgradeButton.interactable = false;
            }
            else
            {
                upgradeButton.interactable = true;
            }
        }

        public void OnUpgradePressed()
        {
            if (UpgradeManager.Bucks >= upgradeDefinition.LevelPrices[curLevel])
            {
                UpgradeManager.Bucks -= upgradeDefinition.LevelPrices[curLevel];
                curLevel++;
                
                
                textLevel.text = $"Level: {curLevel + 1}";
                textCost.text = $"Cost: {GetNextPrice()}";

                if (upgradeDefinition.MaxLevel == curLevel)
                {
                    upgradeButton.interactable = false;
                }
                
                UpgradeComplete?.Invoke(this);
            }
        }

        private string GetNextPrice()
        {
            return upgradeDefinition.MaxLevel == curLevel ? "MAX" : upgradeDefinition.LevelPrices[curLevel].ToString();
        }

        public float GetCurrentValue()
        {
            return upgradeDefinition.LevelFactors[curLevel];
        }
    }
}
