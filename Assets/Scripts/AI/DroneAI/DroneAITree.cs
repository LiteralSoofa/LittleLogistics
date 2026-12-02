using AI.Composites;
using AI.Core;
using AI.Decorators;
using AI.WorkerAI;
using Drone;
using UnityEngine;
using UnityEngine.AI;
using Workers;

namespace AI.DroneAI
{
    public class DroneAITree :MonoBehaviour
    {
        private ActionTree actionTree;
        private DroneController controller;

        private void Awake()
        {
            controller = GetComponent<DroneController>();
        }

        private void Start()
        {
            actionTree = new ActionTree(
                new SequenceNode(
                    new ApproachShelf(controller),
                    new EmptyShelf(controller),
                    new GoAway(controller)
                )
            );
            
            actionTree.Start();
        }

        private void Update()
        {
            actionTree.Update();
        }
    }
}