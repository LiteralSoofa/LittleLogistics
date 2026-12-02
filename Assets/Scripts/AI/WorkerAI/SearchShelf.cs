using System;
using AI.Core;
using Shelf;
using UnityEngine;
using UnityEngine.AI;
using Workers;

namespace AI.WorkerAI
{
    public class SearchShelf : ActionNode
    {
        private readonly WorkerController controller;
        private readonly NavMeshAgent agent;

        public SearchShelf(WorkerController controller, NavMeshAgent agent)
        {
            this.controller = controller;
            this.agent = agent;
        }

        public override NodeStatus Update()
        {
            if (FindNextShelf())
            {
                Whiteboard.Get<Shelf.Shelf>("shelf").isTargeted = true;
                return NodeStatus.Success;
            }
            
            return NodeStatus.Running;
        }
        
        private bool FindNextShelf()
        {
            var shelf = ShelfManager.GetCargosShelf(Whiteboard.Get<Cargo.Cargo>("cargo").definition, controller.gameObject);
            
            if (shelf)
            {
                Whiteboard.Set("shelf", shelf);
                return true;
            }

            return false;
        }
    }
}