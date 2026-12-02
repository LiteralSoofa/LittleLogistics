using System.Collections.Generic;

namespace AI.Core
{
    public abstract class CompositeNode: ActionNode
    {
        public readonly List<ActionNode> Children = new();

        protected CompositeNode(params ActionNode[] children)
        {
            Children.AddRange(children);
        }
    }
}