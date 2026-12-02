using AI.Core;

namespace AI.Composites
{
    public class SequenceNode: CompositeNode
    {
        private int currentNodeIndex;
        private NodeStatus cachedStatus;
        
        public SequenceNode(params ActionNode[] actionNodes) : base(actionNodes) {}

        
        public override void Start()
        {
            if (Children.Count == 0) return;
            
            currentNodeIndex = 0;
            Children[currentNodeIndex].Start();
            cachedStatus = NodeStatus.Running;
        }

        public override NodeStatus Update()
        {
            if (Children.Count == 0) return NodeStatus.Success;
            
            cachedStatus = Children[currentNodeIndex].Update();
            
            if (cachedStatus == NodeStatus.Running) return NodeStatus.Running;
            
            Children[currentNodeIndex].End();
            
            if (cachedStatus == NodeStatus.Failure) return NodeStatus.Failure;
            
            
            return PlayNext() ? NodeStatus.Running : NodeStatus.Success;
        }

        public override void End()
        {
            if  (Children.Count == 0) return;

            if (cachedStatus == NodeStatus.Running)
            {
                Children[currentNodeIndex].End();
            }
        }

        
        private bool PlayNext()
        {
            currentNodeIndex++;
            
            if  (currentNodeIndex >= Children.Count)  return false;
            
            Children[currentNodeIndex].Start();
            cachedStatus = NodeStatus.Running;
            return true;
        }
    }
}