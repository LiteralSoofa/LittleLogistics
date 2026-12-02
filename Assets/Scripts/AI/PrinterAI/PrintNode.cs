using AI.Core;
using UnityEngine;

namespace AI
{
    public class PrintNode: ActionNode
    {
        int counter;
        
        public override void Start()
        {
            Debug.Log("Start");
            counter = 0;
        }

        public override NodeStatus Update()
        {
            counter++;

            if (counter > 5) return NodeStatus.Success;
            
            Debug.Log($"Update {counter}");
            
            return NodeStatus.Running;
        }

        public override void End()
        {
            Debug.Log("End");
        }
    }
}