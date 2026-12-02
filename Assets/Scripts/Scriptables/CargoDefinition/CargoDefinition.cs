using Structs;
using UnityEngine;


namespace Scriptables.CargoDefinition
{
    [CreateAssetMenu(fileName = "CargoDefinition", menuName = "Scriptable Objects/CargoDefinition")]
    public class CargoDefinition : ScriptableObject
    {
        public GameObject prefab;

        public IntRange value;
        public FloatRange weight;

        [Range(0f, 1f)]
        public float spawnWeight = 1f;
    }
}
