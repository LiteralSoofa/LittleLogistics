using System.Collections;
using AI.Core;
using UnityEngine;
using Upgrades;
using Workers;


namespace AI.WorkerAI
{
    public class PickupCargo: ActionNode
    {
        private readonly WorkerController controller;
        private float passedTime;

        public PickupCargo(WorkerController controller)
        {
            this.controller = controller;
        }
        
        public override void Start()
        {
            passedTime = 0;
        }

        public override NodeStatus Update()
        {
            passedTime += Time.deltaTime;
            
            if (passedTime >= UpgradeManager.Instance.WorkerPickUpTime)
            {
                Whiteboard.Get<Cargo.Cargo>("cargo")?.PickUp(controller.carryPoint);
                controller.SetHolding(true);
                return NodeStatus.Success;
            }

            return NodeStatus.Running;
        }

        public override void End() { }
        
    }
}
/*
namespace AI.WorkerAIStates
{
    public class PickUpCargoAIState: AIState
    {
        
        private readonly WorkerController controller;
        
        public PickUpCargoAIState(WorkerController controller)
        {
            this.controller = controller;
        }

        protected override void Begin_Implementation()
        {
            controller.Wait(controller.pickUpSpeed, PickUpCargo);
        }

        private void PickUpCargo()
        {
            Whiteboard.Get<Cargo.Cargo>("cargo")?.PickUp(controller.carryPoint);
            End();    // TODO: Handle failure here
        }
    }
}*/

