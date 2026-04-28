using UnityEditor;
using UnityEngine;

namespace ShoelaceStudios.NodeTree.Editor
{
    public class NodeConnection : INodeTreeSelectable
    {
        private NodeBasedEditor editor;

        public NodeConnectionPoint inPoint;
        public NodeConnectionPoint outPoint;

        public bool IsSelected { get; set; }

        private Color defaultColor = Color.white;
        private Color selectedColor = Color.yellow;

        public NodeConnection(NodeBasedEditor editor, NodeConnectionPoint inPoint, NodeConnectionPoint outPoint)
        {
            this.editor = editor;
            this.inPoint = inPoint;
            this.outPoint = outPoint;
        }

        public void Draw()
        {
            var color = IsSelected ? selectedColor : defaultColor;

            Handles.DrawBezier(
                inPoint.Rect.center,
                outPoint.Rect.center,
                inPoint.Rect.center + Vector2.up * 50f,
                outPoint.Rect.center - Vector2.up * 50f,
                color,
                null,
                3f
            );

            Vector2 mid = (inPoint.Rect.center + outPoint.Rect.center) * 0.5f;

            if (Handles.Button(mid, Quaternion.identity, 4, 8, Handles.CircleHandleCap))
            {
                editor.Select(this);
            }
        }

        public void OnSelect() => IsSelected = true;
        public void OnDeselect() => IsSelected = false;
    }
}