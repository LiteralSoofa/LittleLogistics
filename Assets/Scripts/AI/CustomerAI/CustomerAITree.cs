using System;
using AI.Composites;
using AI.Core;
using Customers;
using UnityEngine;
using UnityEngine.AI;

namespace AI.CustomerAI
{
    public class CustomerAITree: MonoBehaviour
    {
        private ActionTree actionTree;

        private void Awake()
        {
            NavMeshAgent agent = GetComponent<NavMeshAgent>();
            CustomerController controller = GetComponent<CustomerController>();

            actionTree = new ActionTree(
                new SequenceNode(
                    new MoveToRandomPoint(agent),
                    new PutDownCargo(controller, controller.trtCargo),
                    new GoHome(agent)
                    )
                );
        }

        private void Start()
        {
            actionTree.Start();
        }

        private void Update()
        {
            actionTree.Update();
        }
    }
}