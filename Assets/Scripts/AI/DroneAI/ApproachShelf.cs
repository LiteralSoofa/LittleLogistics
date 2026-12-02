using AI.Core;
using Drone;
using UnityEngine;
using Upgrades;

namespace AI.DroneAI
{
    public class ApproachShelf : ActionNode
    {
        private DroneController controller;


        public ApproachShelf(DroneController controller)
        {
            this.controller = controller;
        }

        public override void Start()
        {
            controller.shelf.isUnloading = true;
        }

        public override NodeStatus Update()
        {
            controller.gameObject.transform.position = Vector3.MoveTowards(
                controller.gameObject.transform.position,
                controller.shelf.transform.position,
                UpgradeManager.Instance.DroneMovementSpeed * Time.deltaTime);

            
            if (Vector3.Distance(controller.transform.position,
                    controller.shelf.transform.position) < 10f)
            {
                return NodeStatus.Success;
            }
            
            return NodeStatus.Running;
        }
    }
}