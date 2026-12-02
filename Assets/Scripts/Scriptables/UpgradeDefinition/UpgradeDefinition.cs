using UnityEngine;

namespace Scriptables.UpgradeDefinition
{
    [CreateAssetMenu(fileName = "UpgradeDefinition", menuName = "Scriptable Objects/UpgradeDefinition")]
    public class UpgradeDefinition: ScriptableObject
    {
        public string Name;
        public string Description;
        public int[] LevelPrices;
        public float[] LevelFactors;
        public int MaxLevel => LevelPrices.Length - 1;
    }
}