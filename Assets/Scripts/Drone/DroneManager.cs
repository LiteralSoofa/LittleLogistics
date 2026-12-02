using System;
using Shelf;
using UnityEngine;

namespace Drone
{
    public class DroneManager : MonoBehaviour
    {
        [SerializeField] private GameObject _dronePrefab;
        public static DroneManager Instance { get; private set; }
        public static Vector3 SpawnPosition { get; private set; }
        
        private void Awake()
        {
            Instance = this;

            SpawnPosition = Vector3.up * 150;
            ShelfManager.ShelfFull += OnShelfFull;
        }

        private void OnShelfFull(Shelf.Shelf shelf)
        {
            var obj = Instantiate(_dronePrefab);
            obj.transform.position = shelf.transform.position + SpawnPosition;
            var drone = obj.GetComponent<DroneController>();
            drone.shelf = shelf;
        }
    }
}