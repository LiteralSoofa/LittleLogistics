namespace AI.Core
{
    public class ActionTree
    {
        private Whiteboard Whiteboard { get; }
        private ActionNode Root { get; }
        private NodeStatus cachedStatus = NodeStatus.Running;
        public ActionTree(ActionNode root)
        {
            Root = root;
            Whiteboard = new Whiteboard();

            SetWhiteboardRecursive(Root);
        }

        public void Start()
        {
            Root.Start();
        }

        public NodeStatus Update()
        {
            if (cachedStatus == NodeStatus.Running)
                return cachedStatus = Root.Update();
            
            return cachedStatus;
        }

        public void End()
        {
            Root.End();
        }

        private void SetWhiteboardRecursive(ActionNode node)
        {
            node.SetWhiteboard(Whiteboard);

            switch (node)
            {
                case CompositeNode composite:
                    foreach (var child in composite.Children)
                    {
                        SetWhiteboardRecursive(child);
                    }

                    break;
                case DecoratorNode decorator:
                    SetWhiteboardRecursive(decorator.Child);
                    break;
            }
        }
    }
}