using AI.Core;
using Cargo;
using Shelf;
using UnityEngine;
using Upgrades;
using Workers;

namespace AI.WorkerAI
{
    public class PutCargoToShelf: ActionNode
    {
        private WorkerController controller;
        private Cargo.Cargo cargo;
        private Shelf.Shelf shelf;
        private float passedTime;
        
        public PutCargoToShelf(WorkerController controller)
        {
            this.controller = controller;
        }

        public override void Start()
        {
            passedTime = 0;
            shelf = Whiteboard.Get<Shelf.Shelf>("shelf");
            cargo = Whiteboard.Get<Cargo.Cargo>("cargo");
        }

        public override NodeStatus Update()
        {
            passedTime += Time.deltaTime;

            if (passedTime >= UpgradeManager.Instance.WorkerPutDownTime)
            {
                bool success = ShelfManager.AttachCargo(shelf, cargo.gameObject);

                if (success)
                {
                    Whiteboard.Set("cargo", null);
                    Whiteboard.Get<Shelf.Shelf>("shelf").isTargeted = false;
                    Whiteboard.Set("shelf", null);
                    controller.SetHolding(false);
                    
                    return NodeStatus.Success;
                }

                return NodeStatus.Failure;
            }

            return NodeStatus.Running;
        }
    }
}