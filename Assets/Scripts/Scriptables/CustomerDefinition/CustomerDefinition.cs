using System.Collections.Generic;
using UnityEngine;

namespace Scriptables.CustomerDefinition
{
    [CreateAssetMenu(fileName = "CustomerDefinition", menuName = "Scriptable Objects/CustomerDefinition")]
    
    public class CustomerDefinition : ScriptableObject
    {
        public List<CargoDefinition.CargoDefinition> cargos;
    }
}