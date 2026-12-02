using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Cargo
{
    public class CargoManager : MonoBehaviour
    {
        [SerializeField] private GameObject cargoPrefab;

        [SerializeField] private Vector3 center = Vector3.zero;
        [SerializeField] private Vector3 areaSize = new Vector3(30f, 30f, 30f);
        
        public static event Action<int> GroundCargoCountChanged;
        public static CargoManager Instance { get; private set; }
        public int GroundCargoCount { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            GroundCargoCount = FindObjectsByType<Cargo>().Length;
            GroundCargoCountChanged?.Invoke(GroundCargoCount);
        }

        public void RegisterGroundCargo()
        {
            GroundCargoCount++;
            GroundCargoCountChanged?.Invoke(GroundCargoCount);
        }

        public void UnregisterGroundCargo()
        {
            GroundCargoCount--;
            GroundCargoCountChanged?.Invoke(GroundCargoCount);
        }
        

        private void SpawnCargoAtRandomPoint()
        {
            Instantiate(cargoPrefab, GetRandomPointOnTheFloor(), Quaternion.Euler(
                0f,
                Random.Range(0f, 360f),
                0f
            ));
            
            RegisterGroundCargo();
        }

        public Vector3 GetRandomPointOnTheFloor()
        {
            Vector3 localPosition = new Vector3(
                Random.Range(
                    center.x - areaSize.x / 2f,
                    center.x + areaSize.x / 2f
                ),
                Random.Range(
                    center.y,
                    center.y + areaSize.y
                ),
                Random.Range(
                    center.z - areaSize.z / 2f,
                    center.z + areaSize.z / 2f
                )
            );

            return transform.TransformPoint(localPosition);
        }
    }
}