using System;

namespace Structs
{
    [Serializable]
    public struct IntRange
    {
        public int min;
        public int max;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="min">Inclusive</param>
        /// <param name="max">Inclusive</param>
        public IntRange(int min, int max)
        {
            this.min = min;
            this.max = max;
        }
    
        public int GetRandomValue()
        {
            return UnityEngine.Random.Range(min, max + 1);
        }
    }
}
