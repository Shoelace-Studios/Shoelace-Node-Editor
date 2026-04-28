using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShoelaceStudios.NodeTree.Editor
{
    public class NodeBasedEditor : EditorWindow
    {
        private List<Node> nodes = new();
        private List<NodeConnection> connections = new();

        private NodeConnectionPoint selectedInPoint;
        private NodeConnectionPoint selectedOutPoint;

        private Vector2 offset;
        private Vector2 drag;

        private INodeTreeSelectable selectedObject;

        private GUIStyle nodeStyle;
        private GUIStyle selectedNodeStyle;
        private GUIStyle inPointStyle;
        private GUIStyle outPointStyle;

        [MenuItem("Tools/Node Tree Editor")]
        private static void OpenWindow()
        {
            var window = GetWindow<NodeBasedEditor>();
            window.titleContent = new GUIContent("Node Tree Editor");
        }

        private void OnEnable()
        {
            nodeStyle = new GUIStyle
            {
                normal = { background = EditorGUIUtility.Load("builtin skins/darkskin/images/node1.png") as Texture2D },
                border = new RectOffset(12, 12, 12, 12),
                alignment = TextAnchor.MiddleCenter
            };

            selectedNodeStyle = new GUIStyle
            {
                normal = { background = EditorGUIUtility.Load("builtin skins/darkskin/images/node1 on.png") as Texture2D },
                border = new RectOffset(12, 12, 12, 12),
                alignment = TextAnchor.MiddleCenter
            };

            inPointStyle = new GUIStyle
            {
                normal = { background = EditorGUIUtility.Load("builtin skins/darkskin/images/btn left.png") as Texture2D },
                active = { background = EditorGUIUtility.Load("builtin skins/darkskin/images/btn left on.png") as Texture2D },
                border = new RectOffset(4, 4, 12, 12)
            };

            outPointStyle = new GUIStyle
            {
                normal = { background = EditorGUIUtility.Load("builtin skins/darkskin/images/btn right.png") as Texture2D },
                active = { background = EditorGUIUtility.Load("builtin skins/darkskin/images/btn right on.png") as Texture2D },
                border = new RectOffset(4, 4, 12, 12)
            };
        }

        private void OnGUI()
        {
            Rect graphRect = new Rect(0, 0, position.width - 300, position.height);
            Rect inspectorRect = new Rect(position.width - 300, 0, 300, position.height);

            GUILayout.BeginArea(graphRect);
            DrawGraph();
            GUILayout.EndArea();

            GUILayout.BeginArea(inspectorRect, EditorStyles.helpBox);
            DrawInspector();
            GUILayout.EndArea();
        }

        private void DrawGraph()
        {
            DrawGrid(20, 0.2f, Color.gray);
            DrawGrid(100, 0.4f, Color.gray);

            DrawConnections();
            DrawNodes();

            DrawConnectionLine(Event.current);

            ProcessNodeEvents(Event.current);
            ProcessEvents(Event.current);
            

            if (GUI.changed)
                Repaint();
        }

        private void DrawInspector()
        {
            if (selectedObject == null)
            {
                GUILayout.Label("Nothing selected");
                return;
            }

            if (selectedObject is Node node)
            {
                DrawNodeInspector(node);
            }
            else if (selectedObject is NodeConnection connection)
            {
                DrawConnectionInspector(connection);
            }
            
            if(GUI.changed)
                Repaint();
        }
        private void DrawNodeInspector(Node node)
        {
            GUILayout.Label("Node", EditorStyles.boldLabel);
            node.Title = EditorGUILayout.TextField("Title", node.Title);

            if (GUILayout.Button("Delete", EditorStyles.miniButton))
            {
                selectedObject = null;
                OnRemoveNode(node);
            }
        }
        private void DrawConnectionInspector(NodeConnection connection)
        {
            GUILayout.Label("Connection", EditorStyles.boldLabel);
            GUILayout.Label($"From: {connection.inPoint.ParentNode.Title}");
            GUILayout.Label($"To: {connection.outPoint.ParentNode.Title}");
            
            if (GUILayout.Button("Delete", EditorStyles.miniButton))
            {
                selectedObject = null;
                RemoveConnection(connection);
            }
        }

        

        // =========================
        // COMMAND API (AUTHORITY)
        // =========================

        public void Select(INodeTreeSelectable obj)
        {
            if (selectedObject == obj)
                return;

            selectedObject?.OnDeselect();
            selectedObject = obj;
            selectedObject?.OnSelect();

            GUI.changed = true;
            Repaint();
        }

        public void DeselectAll()
        {
            selectedObject?.OnDeselect();
            selectedObject = null;
            GUI.changed = true;
        }

        public void BeginNodeDrag(Node node)
        {
            Select(node);
            node.IsDragged = true;
        }

        public void EndNodeDrag(Node node)
        {
            node.IsDragged = false;
        }

        public void RemoveConnection(NodeConnection connection)
        {
            connections.Remove(connection);

            if (selectedObject == connection)
                selectedObject = null;

            GUI.changed = true;
        }

        public void OnConnectionPointClicked(NodeConnectionPoint point)
        {
            if (point.Type == ConnectionPointType.Input)
                selectedInPoint = point;
            else
                selectedOutPoint = point;

            if (selectedInPoint != null && selectedOutPoint != null)
            {
                if (selectedInPoint.ParentNode != selectedOutPoint.ParentNode)
                {
                    CreateConnection(selectedInPoint, selectedOutPoint);
                }

                ClearConnectionSelection();
            }
        }

        // =========================

        private void DrawNodes()
        {
            foreach (var node in nodes)
                node.Draw();
        }

        private void DrawConnections()
        {
            foreach (var connection in connections)
                connection.Draw();
        }

        private void DrawConnectionLine(Event e)
        {
            if (selectedInPoint != null)
            {
                Handles.DrawBezier(
                    selectedInPoint.Rect.center,
                    e.mousePosition,
                    selectedInPoint.Rect.center + Vector2.left * 50f,
                    e.mousePosition - Vector2.left * 50f,
                    Color.white,
                    null,
                    2f
                );
                GUI.changed = true;
            }

            if (selectedOutPoint != null)
            {
                Handles.DrawBezier(
                    selectedOutPoint.Rect.center,
                    e.mousePosition,
                    selectedOutPoint.Rect.center - Vector2.left * 50f,
                    e.mousePosition + Vector2.left * 50f,
                    Color.white,
                    null,
                    2f
                );
                GUI.changed = true;
            }
        }

        private void ProcessNodeEvents(Event e)
        {
            for (int i = nodes.Count - 1; i >= 0; i--)
            {
                nodes[i].ProcessEvents(e);
            }
        }

        private void ProcessEvents(Event e)
        {
            drag = Vector2.zero;

            switch (e.type)
            {
                case EventType.MouseDown:
                    if (e.button == 0)
                    {
                        bool clickedOnNode = false;
                        foreach (var node in nodes)
                        {
                            if (node.Rect.Contains(e.mousePosition))
                            {
                                clickedOnNode = true;
                                break;
                            }
                        }
                        if (!clickedOnNode)
                        {
                            DeselectAll();
                        };
                    }
                    if (e.button == 1)
                        ShowContextMenu(e.mousePosition);

                    break;

                case EventType.MouseDrag:
                    if (e.button == 0 && selectedObject == null)
                        OnDrag(e.delta);
                    break;
            }
        }

        private void OnDrag(Vector2 delta)
        {
            drag = delta;

            foreach (var node in nodes)
                node.Drag(delta);

            GUI.changed = true;
        }

        private void ShowContextMenu(Vector2 pos)
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Add Node"), false, () => CreateNode(pos));
            menu.ShowAsContext();
        }

        private void CreateNode(Vector2 pos)
        {
            nodes.Add(new Node(this, pos, 160, 80,
                nodeStyle, selectedNodeStyle,
                inPointStyle, outPointStyle,
                OnRemoveNode));
        }
        private void OnRemoveNode(Node removingNode)
        {
            if (connections != null)
            {
                List<NodeConnection> connectionsToRemove = new List<NodeConnection>();

                for (int i = 0; i < connections.Count; i++)
                {
                    if (connections[i].inPoint == removingNode.InputPoint || connections[i].outPoint == removingNode.OutputPoint)
                    {
                        connectionsToRemove.Add(connections[i]);
                    }
                }

                for (int i = 0; i < connectionsToRemove.Count; i++)
                {
                    connections.Remove(connectionsToRemove[i]);
                }
            }

            nodes.Remove(removingNode);
        }
        private void CreateConnection(NodeConnectionPoint inPoint, NodeConnectionPoint outPoint)
        {
            connections.Add(new NodeConnection(this, inPoint, outPoint));
        }

        private void ClearConnectionSelection()
        {
            selectedInPoint = null;
            selectedOutPoint = null;
        }

        private void DrawGrid(float spacing, float opacity, Color color)
        {
            int widthDivs = Mathf.CeilToInt(position.width / spacing);
            int heightDivs = Mathf.CeilToInt(position.height / spacing);

            Handles.BeginGUI();
            Handles.color = new Color(color.r, color.g, color.b, opacity);

            offset += drag * 0.5f;
            Vector3 newOffset = new(offset.x % spacing, offset.y % spacing, 0);

            for (int i = 0; i < widthDivs; i++)
                Handles.DrawLine(new Vector3(spacing * i, 0) + newOffset, new Vector3(spacing * i, position.height) + newOffset);

            for (int j = 0; j < heightDivs; j++)
                Handles.DrawLine(new Vector3(0, spacing * j) + newOffset, new Vector3(position.width, spacing * j) + newOffset);

            Handles.color = Color.white;
            Handles.EndGUI();
        }

        
    }
}