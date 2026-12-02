using UnityEngine;

namespace Scriptables.ShelfDefinition
{
    [CreateAssetMenu(fileName = "ShelfDefinition", menuName = "Scriptable Objects/ShelfDefinition")]
    public class ShelfDefinition : ScriptableObject
    {
        public string shelfName;
        public int cost;
        public CargoDefinition.CargoDefinition[] acceptedCargoDefinitions;
    
    }
}
