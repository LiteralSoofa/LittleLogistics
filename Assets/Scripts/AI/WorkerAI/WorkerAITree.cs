using System;
using AI.Composites;
using AI.Core;
using AI.Decorators;
using UnityEngine;
using UnityEngine.AI;
using Workers;

namespace AI.WorkerAI
{
    public class WorkerAITree: MonoBehaviour
    {
        private ActionTree actionTree;


        private void Awake()
        {
            NavMeshAgent agent = GetComponent<NavMeshAgent>();
            WorkerController controller = GetComponent<WorkerController>();
            
            actionTree = new ActionTree(
                new LoopNode(
                    new SequenceNode(
                        new SearchCargo(controller, agent),
                        new WalkToCargo(agent),
                        new PickupCargo(controller),
                        new SearchShelf(controller, agent),
                        new WalkToShelf(agent),
                        new PutCargoToShelf(controller)
                    )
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