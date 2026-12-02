namespace AI.Core
{
    public abstract class DecoratorNode: ActionNode
    {
        public ActionNode Child { get; }
        
        protected DecoratorNode(ActionNode child)
        {
            Child = child;
        }
    }
}