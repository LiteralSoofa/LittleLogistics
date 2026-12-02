using System;
using System.Collections;

using UnityEngine;
using UnityEngine.AI;
using Upgrades;

namespace Workers
{
    public class WorkerController : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] public Transform carryPoint;
        
        private NavMeshAgent agent;
        
        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            animator.SetFloat("Speed", agent.velocity.magnitude / UpgradeManager.Instance.WorkerMovementSpeed);
        }
        
        public void SetHolding(bool holding)
        {
            animator.SetBool("IsHolding", holding);
        }
    }
}