using System;
using AI.Core;
using UnityEngine.AI;
using Upgrades;
using Workers;

namespace AI.WorkerAI
{
    public class WalkToCargo : ActionNode
    {
        private NavMeshAgent agent;
        private Cargo.Cargo cargo;

        public WalkToCargo(NavMeshAgent agent)
        {
            this.agent = agent;
        }

        public override void Start()
        {
            cargo = Whiteboard.Get<Cargo.Cargo>("cargo");
            agent.SetDestination(cargo.transform.position);
            agent.speed = UpgradeManager.Instance.WorkerMovementSpeed;
        }

        public override NodeStatus Update()
        {
            if (agent.pathPending) return NodeStatus.Running;
            if (agent.remainingDistance > agent.stoppingDistance) return NodeStatus.Running;

            return NodeStatus.Success;
        }
    }
}