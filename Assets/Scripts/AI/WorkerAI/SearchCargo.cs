using System;
using AI.Core;
using UnityEngine;
using UnityEngine.AI;
using Workers;


namespace AI.WorkerAI
{
    public class SearchCargo : ActionNode
    {
        private readonly WorkerController controller;
        private readonly NavMeshAgent agent;
        private bool success;
        private readonly float retryCooldown = 1f;
        private float timePassedSinceLastTry;

        public SearchCargo(WorkerController controller, NavMeshAgent agent)
        {
            this.controller = controller;
            this.agent = agent;
        }
        
        public override void Start()
        {
            timePassedSinceLastTry = float.PositiveInfinity;
            controller.SetHolding(false);
        }

        public override NodeStatus Update()
        {
            timePassedSinceLastTry += Time.deltaTime;
            
            if (timePassedSinceLastTry >= retryCooldown)
            {
                if (FindNextCargo()) return NodeStatus.Success;

                timePassedSinceLastTry = 0;
            }

            return NodeStatus.Running;
        }
        
        
        private bool FindNextCargo()
        {
            GameObject[] cargoObjects = GameObject.FindGameObjectsWithTag("Cargo");

            if (cargoObjects.Length == 0)
            {
                Whiteboard.Set("cargo", null);
                return false;
            }

            float closestDistance = Mathf.Infinity;
            GameObject closestCargo = null;

            foreach (GameObject cargoObject in cargoObjects)
            {
                if (cargoObject.transform.parent)
                {
                    continue;
                }

                if (cargoObject.GetComponent<Cargo.Cargo>().isTargeted)
                {
                    continue;
                }

                float distance = Vector3.Distance(
                    controller.transform.position,
                    cargoObject.transform.position
                );

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestCargo = cargoObject;
                }
            }

            if (!closestCargo)
            {
                Whiteboard.Set("cargo", null);
                return false;
            }
            
            var trtCargo = closestCargo.GetComponent<Cargo.Cargo>();
            trtCargo.isTargeted = true;
            Whiteboard.Set("cargo", trtCargo);
            return true;
        }
    }
}
/*
namespace AI.WorkerAIStates
{
    public class SearchCargoAIState: AIState
    {
        private readonly WorkerController controller;
        private readonly NavMeshAgent agent;
        private bool success;
        private readonly float retryCooldown = 1f;
        private DateTime lastRetryStamp = DateTime.MinValue;

        
        public SearchCargoAIState(WorkerController controller, NavMeshAgent agent)
        {
            this.controller = controller;
            this.agent = agent;
        }
        
        
        protected override void Begin_Implementation()
        {
            success = FindNextCargo();
            Debug.Log(success);
            lastRetryStamp = DateTime.UtcNow;
            
            if (success) End();
        }

        protected override void Update_Implementation()
        {
            if ((DateTime.UtcNow - lastRetryStamp).TotalSeconds >= retryCooldown)
            {
                success = FindNextCargo();
                lastRetryStamp = DateTime.UtcNow;
                
                if (success) End();
            }
        }
        
        private bool FindNextCargo()
        {
            GameObject[] cargoObjects = GameObject.FindGameObjectsWithTag("Cargo");

            if (cargoObjects.Length == 0)
            {
                Whiteboard.Set("cargo", null);
                return false;
            }

            float closestDistance = Mathf.Infinity;
            GameObject closestCargo = null;

            foreach (GameObject cargoObject in cargoObjects)
            {
                if (cargoObject.transform.parent)
                {
                    continue;
                }

                float distance = Vector3.Distance(
                    controller.transform.position,
                    cargoObject.transform.position
                );

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestCargo = cargoObject;
                }
            }

            if (!closestCargo)
            {
                Whiteboard.Set("cargo", null);
                return false;
            }
            
            var trtCargo = closestCargo.GetComponent<Cargo.Cargo>();
            Whiteboard.Set("cargo", trtCargo);
            return true;
        }
    }
}*/