using AI.Core;
using Drone;
using UnityEngine;
using Upgrades;

namespace AI.DroneAI
{
    public class GoAway : ActionNode
    {
        private DroneController controller;
        
        public GoAway(DroneController controller)
        {
            this.controller = controller;
        }

        public override NodeStatus Update()
        {
            controller.gameObject.transform.position = Vector3.MoveTowards(
                controller.gameObject.transform.position,
                controller.shelf.transform.position + DroneManager.SpawnPosition,
                UpgradeManager.Instance.DroneMovementSpeed * Time.deltaTime);

            if (Vector3.Distance(controller.transform.position,
                    controller.shelf.transform.position + DroneManager.SpawnPosition) < 0.1f)
            {
                Object.Destroy(controller.gameObject);
                return NodeStatus.Success;
            }
            
            return NodeStatus.Running;
        }
    }
}