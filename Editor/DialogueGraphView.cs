using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueGraph.Editor
{
    public class DialogueGraphView : GraphView
    {
        private DialogueGraphWindow _graphWindow;
        private NodeSearchWindow _searchWindow;
        private CopyBuffer _buffer;

        public readonly Vector2 defaultNodeSize = new Vector2(150, 200);


        public DialogueGraphView(EditorWindow editorWindow)
        {
            _buffer = new CopyBuffer();
            styleSheets.Add(Resources.Load<StyleSheet>("DialogueGraph"));

            this.AddManipulator(new ContentZoomer());
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            Insert(0, new GridBackground());
            _graphWindow = editorWindow as DialogueGraphWindow;

            AddElement(GenerateEntryPointNode());
            AddSearchWindow(editorWindow);
            serializeGraphElements += OnCopy;
            canPasteSerializedData += OnAskPaste;
            unserializeAndPaste += OnPaste;
        }

        private void OnPaste(string operationname, string data)
        {
            ClearSelection();
            foreach (var n in _buffer.Nodes)
            {
                var bias = new Vector2(20, 20);
                BaseNode baseNode = default;
                if (n is CaseNode cNode)
                {
                    baseNode = DuplicateCaseNode(n.GetPosition().position - bias, cNode);
                    AddElement(baseNode);
                }
                else if (n is StatementNode sNode)
                {
                    baseNode = DuplicateStatementNode(n.GetPosition().position - bias, sNode);
                    AddElement(baseNode);
                }

                //select all pasted nodes
                AddToSelection(baseNode);
            }
        }

        private bool OnAskPaste(string data)
        {
            return true;
        }


        private string OnCopy(IEnumerable<GraphElement> elements)
        {
            _buffer.Nodes.Clear();
            foreach (var e in elements)
            {
                if (e is not BaseNode node)
                    continue;

                _buffer.Nodes.Add(node);
            }

            return String.Empty;
        }


        public override EventPropagation DeleteSelection()
        {
            for (var i = 0; i < selection.Count; i++)
            {
                var s = selection[i];
                if (s == null)
                    continue;
                if (s is BaseNode n)
                {
                    DeleteElements(n.GetConnectedEdges());
                }
            }

            return base.DeleteSelection();
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            var compatiblePorts = new List<Port>();
            ports.ForEach(port =>
            {
                if (startPort != port && startPort.node != port.node)
                    compatiblePorts.Add(port);
            });

            return compatiblePorts;
        }


        public StatementNode CreateStatementNode(Vector2 position, bool isEnded = false, int speakerIndex = 0)
        {
            var statementNode = new StatementNode
            {
                GUID = Guid.NewGuid().ToString(),
            };
            statementNode.OnNodeSelected += (n) => _graphWindow.UpdateInspectorWindow(statementNode);
            statementNode.OnNodeUnSelected += (n) => _graphWindow.ClearInspector();

            //add style
            statementNode.styleSheets.Add(Resources.Load<StyleSheet>("Nodes"));

            statementNode.SetSpeakerName(_graphWindow.Speakers.Count > 0 ? _graphWindow.Speakers[speakerIndex] : "");
            statementNode.SetTag("None");
            statementNode.SetEnd(isEnded);

            statementNode.RefreshExpandedState();
            statementNode.RefreshPorts();
            statementNode.SetPosition(new Rect(position, defaultNodeSize));

            //callbacks

            return statementNode;
        }

        public CaseNode DuplicateCaseNode(Vector2 position, CaseNode originNode)
        {
            var n = CreateCaseNode(position, originNode.Cases.Count);
            n.SetTag(originNode.Tag);
            n.SetSpeakerName(originNode.SpeakerName);
            n.Text = originNode.Text;

            for (var i = 0; i < originNode.Cases.Count; i++)
                n.Cases[i] = originNode.Cases[i];

            return n;
        }

        public StatementNode DuplicateStatementNode(Vector2 position, StatementNode originNode)
        {
            var n = CreateStatementNode(position, originNode.IsEnd);
            n.SetTag(originNode.Tag);
            n.SetSpeakerName(originNode.SpeakerName);
            n.Text = originNode.Text;
            n.EndAction = originNode.EndAction;


            return n;
        }

        public CaseNode CreateCaseNode(Vector2 position, int startCases = 2,
            int speakerIndex = 0)
        {
            var caseNode = new CaseNode
            {
                GUID = Guid.NewGuid().ToString(),
            };
            caseNode.OnNodeSelected += (n) => _graphWindow.UpdateInspectorWindow(caseNode);
            caseNode.OnNodeUnSelected += (n) => _graphWindow.ClearInspector();

            //add style
            caseNode.styleSheets.Add(Resources.Load<StyleSheet>("Nodes"));

            caseNode.SetSpeakerName(_graphWindow.Speakers.Count > 0 ? _graphWindow.Speakers[speakerIndex] : "");
            caseNode.SetTag("None");

            //by default add 2 containers
            if (startCases > 0)
            {
                for (int i = 0; i < startCases; i++)
                {
                    caseNode.Cases.Add(String.Empty);
                    caseNode.AddOutputPort();
                }
            }

            caseNode.RefreshExpandedState();
            caseNode.RefreshPorts();
            caseNode.SetPosition(new Rect(position, defaultNodeSize));

            _graphWindow.UpdateInspectorWindow(caseNode);

            return caseNode;
        }

        public void ClearGraph()
        {
            //set entry points guid back from the save
            var nodes2 = nodes.Cast<BaseNode>().ToList();

            foreach (var node in nodes2)
            {
                if (node is EntryPointNode ep)
                {
                    var cons = ep.OutputPort.connections.ToList();
                    if (cons.Count > 0)
                    {
                        RemoveElement(cons[0]);
                        ep.OutputPort.DisconnectAll();
                    }
                    ep.RefreshPorts();
                    continue;
                }

                //remove edges that connected to this node
                edges.Where(x => x.input.node == node).ToList()
                    .ForEach(edge => RemoveElement(edge));
                
                edges.ToList().ForEach(x => RemoveElement(x));
                
                //remove node
                RemoveElement(node);
            }

            _graphWindow.Speakers.Clear();
            _graphWindow.Speakers.Add("None");
            _graphWindow.Tags.Clear();
            _graphWindow.Tags.Add("None");
            _graphWindow.InspectorWindow.Query<ListView>("SpeakersList").ForEach(x => x.RefreshItems());
        }

        public void CreateCaseElement(Vector2 pos)
        {
            AddElement(CreateCaseNode(pos));
        }

        public void CreateStatementElement(Vector2 pos)
        {
            AddElement(CreateStatementNode(pos));
        }

        private BaseNode GenerateEntryPointNode()
        {
            EntryPointNode node = new EntryPointNode
            {
                title = "Start",
                GUID = Guid.NewGuid().ToString(),
                Text = "ENTRYPOINT",
            };

            node.capabilities &= ~Capabilities.Movable;
            node.capabilities &= ~Capabilities.Deletable;

            node.RefreshExpandedState();
            node.RefreshPorts();

            node.SetPosition(new Rect(400, 200, 100, 150));

            return node;
        }

        private void AddSearchWindow(EditorWindow editorWindow)
        {
            _searchWindow = ScriptableObject.CreateInstance<NodeSearchWindow>();
            _searchWindow.Init(editorWindow, this);

            nodeCreationRequest = context =>
                SearchWindow.Open(new SearchWindowContext(context.screenMousePosition), _searchWindow);
        }
    }
}