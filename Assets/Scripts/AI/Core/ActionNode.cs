namespace AI.Core
{
    public abstract class ActionNode
    {
        protected Whiteboard Whiteboard { get; private set; }
        
        public void SetWhiteboard(Whiteboard whiteboard)
        {
            Whiteboard = whiteboard;
        }
        
        public virtual void Start() {}

        public virtual NodeStatus Update() => NodeStatus.Success;
        public virtual void End() {}
    }
}