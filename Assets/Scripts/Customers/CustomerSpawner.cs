using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Scriptables.CustomerDefinition;
using UI;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Customers
{
    public class CustomerSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject customerPrefab;
        [SerializeField] private GameObject cargoPrefab;
        [SerializeField] private CustomerNames customerNames;
        [SerializeField] private List<CustomerDefinition> customers;
        [SerializeField] private List<float> weights;
        private float totalWeight;
        
        public static Transform spawnPoint;
        public static CustomerSpawner instance;
        
        
        private void Awake()
        {
            instance = this;
            spawnPoint = transform;
            RecalculateTotalWeight();
        }

        private void Start()
        {
            StartCoroutine(UpdateSpawnCustomer());
        }
        

        private IEnumerator UpdateSpawnCustomer()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(5, 15));
                SpawnCustomer();
            }
            // ReSharper disable once IteratorNeverReturns
        }
        
        public void SpawnCustomer()
        {
            float rPoint = Random.Range(0f, 1f) * totalWeight;

            float curSummedWeight = 0;
            CustomerDefinition cDef = null;

            for (int i = 0; i < customers.Count; i++)
            {
                cDef = customers[i];
                curSummedWeight += weights[i];

                if (curSummedWeight > rPoint)
                {
                    break;
                }
            }
            
            // Spawn cDef
            GameObject customerObj = Instantiate(customerPrefab, transform.position, Quaternion.identity);
            CustomerController customer = customerObj.GetComponent<CustomerController>();
            customer.Name = customerNames.GetRandomName();
            
            GameObject cargoObj = Instantiate(cargoPrefab, transform.position, Quaternion.Euler(
                0f,
                Random.Range(0f, 360f),
                0f
            ));
            Cargo.Cargo cargo = cargoObj.GetComponent<Cargo.Cargo>();
            
            customer.PickUpCargo(cargo);
            
            ToastMessageContainer.Instance.AddMessage($"{customer?.Name} just entered the hub!");
        }
        
        public void RecalculateTotalWeight()
        {
            totalWeight = weights.Sum();
        }
    }
}
