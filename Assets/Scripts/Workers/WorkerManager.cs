using System;
using System.Collections.Generic;
using UnityEngine;

namespace Workers
{
    public class WorkerManager: MonoBehaviour
    {
        public static event Action<WorkerController> WorkerSpawned;
        [SerializeField] private GameObject workerPrefab;
        public static WorkerManager Instance { get; private set; }
        public List<WorkerController> Workers { get; private set; } = new List<WorkerController>();
        
        private void Awake()
        {
            Instance = this;
            
            GameObject[] workersObjs = GameObject.FindGameObjectsWithTag("Worker");
            foreach (GameObject workerObj in workersObjs)
            {
                WorkerController worker = workerObj.GetComponent<WorkerController>();
                Workers.Add(worker);
            }
        }
        
        public void SpawnWorker()
        {
            GameObject workerObj = Instantiate(workerPrefab, transform.position, Quaternion.identity);
            WorkerController workerCtrl = workerObj.GetComponent<WorkerController>();
            Workers.Add(workerCtrl);
            WorkerSpawned?.Invoke(workerCtrl);
        }
    }
}