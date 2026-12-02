using System;
using UI;
using UnityEngine;
using Workers;

namespace Upgrades
{
    public class UpgradeManager : MonoBehaviour
    {
        [SerializeField] private UpgradeCard workerCount;
        [SerializeField] private UpgradeCard workerPickUp;
        [SerializeField] private UpgradeCard workerPutDown;
        [SerializeField] private UpgradeCard workerMovementSpeed;
        [SerializeField] private UpgradeCard dronePickUp;
        [SerializeField] private UpgradeCard droneMovementSpeed;
        [SerializeField] private UpgradeCard customerPutDown;
        [SerializeField] private UpgradeCard customerMovementSpeed;
        
        public int WorkerCount { get; private set; } = 1;
        public float WorkerPickUpTime { get; private set; } = 5;

        public float WorkerPutDownTime { get; private set; } = 5;
        public float WorkerMovementSpeed { get; private set; } = 10;
        public float DronePickUpTime { get; private set; } = 5;
        public float DroneMovementSpeed { get; private set; } = 10;
        public float CustomerPutDownTime { get; private set; } = 5;
        public float CustomerMovementSpeed { get; private set; } = 10;
        
        public static UpgradeManager Instance { get; private set; }

        private static int bucks;
        public static int Bucks
        {
            get => bucks;
            set
            {
                bucks = value;
                BucksChanged?.Invoke();
            }
        }
    
        public static event Action BucksChanged;
    
        private void Awake()
        {
            Instance = this;

            UpgradeCard.UpgradeComplete += OnUpgradeComplete;
        }

        private void OnUpgradeComplete(UpgradeCard upgradeCard)
        {
            if (upgradeCard == workerCount)
            {
                WorkerCount = 1 + (int)workerCount.GetCurrentValue();
                WorkerManager.Instance.SpawnWorker();
            }
            else if (upgradeCard == workerPickUp)
            {
                WorkerPickUpTime = 5 - 5 * workerPickUp.GetCurrentValue();
            }
            else if (upgradeCard == workerPutDown)
            {
                WorkerPutDownTime = 5 - 5 * workerPutDown.GetCurrentValue();
            }
            else if (upgradeCard == workerMovementSpeed)
            {
                WorkerMovementSpeed = 10 + 10 * workerMovementSpeed.GetCurrentValue();
            }
            else if (upgradeCard == dronePickUp)
            {
                DronePickUpTime = 5 - 5 * dronePickUp.GetCurrentValue();
            }
            else if (upgradeCard == droneMovementSpeed)
            {
                DroneMovementSpeed = 10 + 10 * droneMovementSpeed.GetCurrentValue();
            }
            else if (upgradeCard == customerPutDown)
            {
                CustomerPutDownTime = 5 - 5 * customerPutDown.GetCurrentValue();
            }
            else if (upgradeCard == customerMovementSpeed)
            {
                CustomerMovementSpeed = 10 + 10 * customerMovementSpeed.GetCurrentValue();
            }
        }
    }
}