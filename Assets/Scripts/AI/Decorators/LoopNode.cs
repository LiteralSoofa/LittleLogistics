using AI.Core;

namespace AI.Decorators
{
    public class LoopNode: DecoratorNode
    {
        private NodeStatus cachedStatus;
        
        public LoopNode(ActionNode child) : base(child) { }

        public override void Start()
        {
            Child.Start();
            cachedStatus = NodeStatus.Running;
        }

        public override NodeStatus Update()
        {
            cachedStatus = Child.Update();
            
            if (cachedStatus == NodeStatus.Running)
                return NodeStatus.Running;
            
            Child.End();
            
            Child.Start();
            cachedStatus = NodeStatus.Running;
            
            return NodeStatus.Running;
        }

        public override void End()
        {
            if (cachedStatus == NodeStatus.Running)
            {
                Child.End();
                cachedStatus = NodeStatus.Success;
            }
        }
    }
}