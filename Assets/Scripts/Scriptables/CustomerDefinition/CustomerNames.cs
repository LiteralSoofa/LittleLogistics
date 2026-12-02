using System.Collections.Generic;
using UnityEngine;

namespace Scriptables.CustomerDefinition
{
    [CreateAssetMenu(fileName = "CustomerNames", menuName = "Scriptable Objects/CustomerNames")]
    
    public class CustomerNames : ScriptableObject
    {
        public List<string> names;
        
        public string GetRandomName()
        {
            return names[Random.Range(0, names.Count)];
        }
    }
}