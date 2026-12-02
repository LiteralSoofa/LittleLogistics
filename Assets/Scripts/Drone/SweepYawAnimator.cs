using UnityEngine;
using Random = UnityEngine.Random;

namespace Drone
{
    public class SweepYawAnimator : MonoBehaviour
    {
        private float timeOffset;
        
        private void Start()
        {
            timeOffset = Random.Range(0, 1000f);
        }

        private void Update()
        {
            float yaw = Mathf.PingPong((Time.time + timeOffset) * 7f, 20f) - 10f;
            transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}