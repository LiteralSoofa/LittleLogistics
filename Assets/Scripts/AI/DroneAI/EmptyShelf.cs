using AI.Core;
using Drone;
using Shelf;
using UnityEngine;
using Upgrades;

namespace AI.DroneAI
{
    public class EmptyShelf : ActionNode
    {
        private DroneController controller;
        private float timePassed;
        
        
        public  EmptyShelf(DroneController controller)
        {
            this.controller = controller;
        }

        public override void Start()
        {
            timePassed = 0;
        }

        public override NodeStatus Update()
        {
            timePassed += Time.deltaTime;

            if (timePassed >= UpgradeManager.Instance.DronePickUpTime)
            {
                ShelfManager.EmptyShelf(controller.shelf);

                return NodeStatus.Success;
            }

            return NodeStatus.Running;
        }
    }
}