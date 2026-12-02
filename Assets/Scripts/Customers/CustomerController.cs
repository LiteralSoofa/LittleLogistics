using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Upgrades;
using Random = UnityEngine.Random;

namespace Customers
{
    public class CustomerController : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform carryPoint;
        private NavMeshAgent agent;
        public Cargo.Cargo trtCargo;
        public string Name { get; set; }
        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            FindRandomPosition();
            SetHolding(true);
        }

        private void Update()
        {
            animator.SetFloat("Speed", agent.velocity.magnitude / UpgradeManager.Instance.WorkerMovementSpeed);
        }

        private void FindRandomPosition()
        {
            Vector3 randomPosition = Random.insideUnitSphere * 50;
            
            if (NavMesh.SamplePosition(
                    randomPosition,
                    out NavMeshHit hit,
                    100,
                    NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }
        

        public void PickUpCargo(Cargo.Cargo cargo)
        {
            trtCargo = cargo;
            trtCargo.PickUp(carryPoint);
        }

        public void PutDownCargo()
        {
            trtCargo.PutDown();
            UpgradeManager.Bucks += trtCargo.value;
            trtCargo = null;
        }

        public void GoHome()
        {
            agent.SetDestination(CustomerSpawner.spawnPoint.position);
        }
        
        public void SetHolding(bool holding)
        {
            animator.SetBool("IsHolding", holding);
        }
    }
}
