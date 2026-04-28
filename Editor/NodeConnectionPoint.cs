using UnityEngine;

namespace ShoelaceStudios.NodeTree.Editor
{
    public enum ConnectionPointType { Input, Output }

    public class NodeConnectionPoint
    {
        private NodeBasedEditor editor;

        public Rect Rect;
        public ConnectionPointType Type;
        public Node ParentNode;

        private GUIStyle style;

        public NodeConnectionPoint(NodeBasedEditor editor, Node node, ConnectionPointType type, GUIStyle style)
        {
            this.editor = editor;
            ParentNode = node;
            Type = type;
            this.style = style;

            Rect = new Rect(0, 0, 20f, 12f);
        }

        public void Draw()
        {
            Rect.x = ParentNode.Rect.x + (ParentNode.Rect.width * 0.5f) - Rect.width * 0.5f;

            Rect.y = Type == ConnectionPointType.Input
                ? ParentNode.Rect.y + ParentNode.Rect.height - 8f
                : ParentNode.Rect.y - Rect.height + 8f;

            if (GUI.Button(Rect, "", style))
            {
                editor.OnConnectionPointClicked(this);
            }
        }
    }
}