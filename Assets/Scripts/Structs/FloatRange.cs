using System;

namespace Structs
{
    [Serializable]
    public struct FloatRange
    {
        float min;
        float max;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="min">Inclusive</param>
        /// <param name="max">Inclusive</param>
        public FloatRange(float min, float max)
        {
            this.min = min;
            this.max = max;
        }

        public float GetRandomValue()
        {
            return UnityEngine.Random.Range(min, max);
        }
    }
}
