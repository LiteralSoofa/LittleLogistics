using AI.Core;
using Cargo;
using Customers;
using UnityEngine;
using Upgrades;

namespace AI.CustomerAI
{
    public class PutDownCargo: ActionNode
    {
        private CustomerController controller;
        private Cargo.Cargo cargo;
        private float passedTime;
        
        public PutDownCargo(CustomerController controller, Cargo.Cargo cargo)
        {
            this.controller = controller;
            this.cargo = cargo;
        }

        public override void Start()
        {
            passedTime = 0;
        }

        public override NodeStatus Update()
        {
            passedTime += Time.deltaTime;

            if (passedTime >= UpgradeManager.Instance.CustomerPutDownTime)
            {
                controller.PutDownCargo();
                CargoManager.Instance.RegisterGroundCargo();
                controller.SetHolding(false);
                return NodeStatus.Success;
            }
            
            return NodeStatus.Running;
        }
    }
}