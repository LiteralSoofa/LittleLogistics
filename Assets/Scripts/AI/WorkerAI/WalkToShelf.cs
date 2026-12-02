using AI.Core;
using UnityEngine.AI;
using Upgrades;


namespace AI.WorkerAI
{
    public class WalkToShelf : ActionNode
    {
        private NavMeshAgent agent;
        private Shelf.Shelf shelf;
        
        
        public WalkToShelf(NavMeshAgent agent)
        {
            this.agent = agent;
        }

        public override void Start()
        {
            shelf = Whiteboard.Get<Shelf.Shelf>("shelf");

            if (shelf)
            {
                agent.SetDestination(shelf.transform.position);
                agent.speed = UpgradeManager.Instance.WorkerMovementSpeed;
            }
        }

        public override NodeStatus Update()
        {
            if (agent.pathPending) return NodeStatus.Running;
            if (agent.remainingDistance > agent.stoppingDistance) return NodeStatus.Running;

            return NodeStatus.Success;
        }
    }
}