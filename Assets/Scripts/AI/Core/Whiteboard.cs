using System.Collections.Generic;

namespace AI.Core
{
    public class Whiteboard
    {
        private Dictionary<string, object> variables = new();

        public void Set(string key, object value)
        {
            if (variables.ContainsKey(key))
            {
                variables[key] = value;
                return;
            }
            
            variables.Add(key, value);
        }
        
        public T Get<T>(string key)
        {
            if (!variables.TryGetValue(key, out var variable)) return default;
            
            return (T)variable;
        }
    }
}