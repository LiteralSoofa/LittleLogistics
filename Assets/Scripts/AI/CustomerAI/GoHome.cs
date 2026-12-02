using AI.Core;
using Customers;
using UnityEngine;
using UnityEngine.AI;

namespace AI.CustomerAI
{
    public class GoHome: ActionNode
    {
        private NavMeshAgent agent;
        
        public GoHome(NavMeshAgent agent)
        {
            this.agent = agent;
        }

        public override void Start()
        {
            agent.SetDestination(CustomerSpawner.instance.transform.position);
        }

        public override NodeStatus Update()
        {
            if (agent.pathPending) return NodeStatus.Running;
            if (agent.remainingDistance > agent.stoppingDistance) return NodeStatus.Running;
            
            return NodeStatus.Success;
        }

        public override void End()
        {
            base.End();
            Object.Destroy(agent.gameObject);
        }
    }
}