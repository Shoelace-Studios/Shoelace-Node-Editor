using System;
using UnityEngine;
using UnityEditor;

namespace ShoelaceStudios.NodeTree.Editor
{
    public class Node : INodeTreeSelectable
    {
        private NodeBasedEditor editor;

        public Rect Rect;
        public string Title;

        public bool IsDragged;
        public bool IsSelected { get; set; }

        public NodeConnectionPoint InputPoint, OutputPoint;

        private GUIStyle defaultStyle;
        private GUIStyle selectedStyle;
        private GUIStyle activeStyle;

        private Action<Node> OnRemoveNode;

        public Node(NodeBasedEditor editor, Vector2 position, float width, float height,
            GUIStyle nodeStyle, GUIStyle selectedStyle,
            GUIStyle inPointStyle, GUIStyle outPointStyle,
            Action<Node> onRemoveNode)
        {
            this.editor = editor;

            Rect = new Rect(position.x, position.y, width, height);

            defaultStyle = nodeStyle;
            this.selectedStyle = selectedStyle;
            activeStyle = defaultStyle;
            
            OnRemoveNode = onRemoveNode;

            InputPoint = new NodeConnectionPoint(editor, this, ConnectionPointType.Input, inPointStyle);
            OutputPoint = new NodeConnectionPoint(editor, this, ConnectionPointType.Output, outPointStyle);
        }

        public void Drag(Vector2 delta)
        {
            Rect.position += delta;
        }

        public void Draw()
        {
            InputPoint.Draw();
            OutputPoint.Draw();
            GUI.Box(Rect, Title, activeStyle);
        }

        public void ProcessEvents(Event e)
        {
            switch (e.type)
            {
                case EventType.MouseDown:

                    if (e.button == 0 && Rect.Contains(e.mousePosition))
                    {
                        editor.BeginNodeDrag(this);
                        e.Use();
                    }

                    if (e.button == 1 && Rect.Contains(e.mousePosition))
                    {
                        editor.Select(this);
                        ShowContextMenu();
                        e.Use();
                    }

                    break;

                case EventType.MouseUp:
                    if (IsDragged)
                    {
                        editor.EndNodeDrag(this);
                        e.Use();
                    }
                    break;

                case EventType.MouseDrag:
                    if (e.button == 0 && IsDragged)
                    {
                        Drag(e.delta);
                        e.Use();
                    }
                    break;
            }
        }

        public void OnSelect()
        {
            IsSelected = true;
            activeStyle = selectedStyle;
        }

        public void OnDeselect()
        {
            IsSelected = false;
            activeStyle = defaultStyle;
        }

        private void ShowContextMenu()
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Remove Node"), false, OnClickRemove);
            menu.ShowAsContext();
        }

        private void OnClickRemove()
        {
            if (OnRemoveNode != null)
            {
                OnRemoveNode(this);
            }
        }
    }
}