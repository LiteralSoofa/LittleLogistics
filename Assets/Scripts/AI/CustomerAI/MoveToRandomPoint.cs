using AI.Core;
using Cargo;
using UnityEngine;
using UnityEngine.AI;

namespace AI.CustomerAI
{
    public class MoveToRandomPoint: ActionNode
    {
        private NavMeshAgent agent;
        

        public MoveToRandomPoint(NavMeshAgent agent)
        {
            this.agent = agent;
        }

        public override void Start()
        {
            var pos = CargoManager.Instance.GetRandomPointOnTheFloor();
            pos.y = 1;
            agent.SetDestination(pos);
        }

        public override NodeStatus Update()
        {
            if (agent.pathPending) return NodeStatus.Running;
            if (agent.remainingDistance > agent.stoppingDistance) return NodeStatus.Running;
            
            return NodeStatus.Success;
        }
    }
}