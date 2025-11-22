using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace DialogueGraph.Editor
{
    public class GraphSaveUtility
    {
        private DialogueGraphView _graphView;
        private DialogueGraphWindow _graphWindow;
        private EditorSaveFile _currentSaveFile;

        private List<Edge> Edges => _graphView.edges.ToList();
        private List<BaseNode> Nodes => _graphView.nodes.ToList().Cast<BaseNode>().ToList();

        public static GraphSaveUtility GetInstance(DialogueGraphWindow graphWindow)
        {
            return new GraphSaveUtility
            {
                _graphView = graphWindow.GraphView,
                _graphWindow = graphWindow
            };
        }

        public EditorSaveFile CurrentSaveFile => _currentSaveFile;

        public bool TrySaveCashGraph()
        {
            if (_currentSaveFile == null)
                return false;
            
            return TrySaveGraph(GetFilePath(_currentSaveFile));
        }

        public bool TrySaveGraph(string path)
        {
            if(string.IsNullOrEmpty(path))
                return false;
            
            var saveFile = ScriptableObject.CreateInstance<EditorSaveFile>();

            bool exists = AssetDatabase.AssetPathExists(path);
            if (exists)
            {
                saveFile = AssetDatabase.LoadAssetAtPath<EditorSaveFile>(path);
                saveFile.Nodes.Clear();
                saveFile.Links.Clear();
                saveFile.Speakers.Clear();
                saveFile.Tags.Clear();
            }

            var connectedPorts = Edges.Where(x => x.input.node != null).ToArray();

            for (int i = 0; i < connectedPorts.Length; i++)
            {
                var outputNode = connectedPorts[i].output.node as BaseNode;
                var inputNode = connectedPorts[i].input.node as BaseNode;

                saveFile.Links.Add(new Link
                {
                    FromGuid = outputNode.GUID,
                    PortName = connectedPorts[i].output.portName,
                    ToGuid = inputNode.GUID
                });
            }

            foreach (var node in Nodes.Where(node => node is not EntryPointNode))
            {
                if (node.GetType() == typeof(CaseNode))
                    saveFile.Nodes.Add(new Node
                    {
                        GUID = node.GUID,
                        Text = node.Text,
                        NodePosition = node.GetPosition().position,
                        Tag = node.Tag,


                        NodeType = nameof(CaseNode),
                        Cases = (node as CaseNode).Cases,
                        SpeakerName = (node as CaseNode).SpeakerName,
                    });
                else if (node.GetType() == typeof(StatementNode))
                    saveFile.Nodes.Add(new Node
                    {
                        GUID = node.GUID,
                        Text = node.Text,
                        NodePosition = node.GetPosition().position,
                        Tag = node.Tag,


                        NodeType = nameof(StatementNode),
                        EndAction = (node as StatementNode).EndAction,
                        IsEnd = (node as StatementNode).IsEnd,
                        SpeakerName = (node as StatementNode).SpeakerName,
                    });
            }

            var index = path.IndexOf("Assets");
            path = path.Substring(index);
            // saveFile.path = path;


            //when replace old file creating .asset word every time
            path = path.Replace(".asset", "");

            //save speakers
            saveFile.Speakers = new List<string>(_graphWindow.Speakers);
            saveFile.Tags = new List<string>(_graphWindow.Tags);
            saveFile.fileName = path.Split('/')[^1];

            _currentSaveFile = saveFile;
            if(!exists)
                AssetDatabase.CreateAsset(saveFile, path + ".asset");
            EditorUtility.SetDirty(saveFile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Debug.Log($"DialogueGraph: Saved {path}");
            return true;
        }

        public void LoadGraph(string path)
        {
            var index = path.IndexOf("Assets");
            path = path.Substring(index);

            _currentSaveFile = AssetDatabase.LoadAssetAtPath<EditorSaveFile>(path);

            if (_currentSaveFile == null)
            {
                EditorUtility.DisplayDialog("File not found", "Target dialogue graph file does not exists!", "OK");
                return;
            }

            // _saveFileCache.path = path;
            _graphView.ClearGraph();
            SetSpeakersList(_currentSaveFile.Speakers);
            SetTagsList(_currentSaveFile.Tags);
            CreateNodes();
            ConnectNodes();
            _graphWindow.UpdateInspectorWindow(null);
        }

        public void ClearSaveFile() => _currentSaveFile = null;

        public string GetFilePath(EditorSaveFile file)
        {
            return AssetDatabase.GetAssetPath(file);
        }

        private void ConnectNodes()
        {
            //connect bases
            for (var i = 0; i < Nodes.Count; i++)
            {
                var connections = _currentSaveFile.Links.Where(x => x.FromGuid == Nodes[i].GUID).ToList();

                for (int j = 0; j < connections.Count; j++)
                {
                    var targetNodeGuid = connections[j].ToGuid;
                    var targetNode = Nodes.First(x => x.GUID == targetNodeGuid && x is DialogueNode) as DialogueNode;

                    if (Nodes[i] is CaseNode cNode)
                    {
                        var index = int.Parse($"{connections[j].PortName[5]}") - 1;
                        LinkNodes(cNode.OutputPorts[index], targetNode.InputPort);
                    }
                    else if (Nodes[i] is StatementNode sNode)
                    {
                        LinkNodes(sNode.OutputPort, targetNode.InputPort);
                    }


                    targetNode.SetPosition(new Rect(
                        _currentSaveFile.Nodes.First(x => x.GUID == targetNodeGuid).NodePosition,
                        _graphView.defaultNodeSize
                    ));
                }
            }

            //connect entry point with first node
            var entryPoint = Nodes.FirstOrDefault(x => x is EntryPointNode) as EntryPointNode;
            var toNode = Nodes.FirstOrDefault(x => x is DialogueNode dNode && !dNode.InputPort.connected) as DialogueNode;
            if (toNode != null)
                LinkNodes(entryPoint.OutputPort, toNode.InputPort);
        }

        private void LinkNodes(Port output, Port input)
        {
            var tempEdge = new Edge
            {
                output = output,
                input = input
            };

            tempEdge?.input.Connect(tempEdge);
            tempEdge?.output.Connect(tempEdge);
            _graphView.Add(tempEdge);
        }

        private void CreateNodes()
        {
            foreach (var nodeData in _currentSaveFile.Nodes)
            {
                int index = _graphWindow.Speakers.IndexOf(nodeData.SpeakerName);
                if (index < 0)
                    index = 0;

                //question node
                if (nodeData.NodeType == "CaseNode")
                {
                    CaseNode tempNode = _graphView.CreateCaseNode(Vector2.zero, 0, index);

                    tempNode.GUID = nodeData.GUID;
                    tempNode.Text = nodeData.Text;
                    tempNode.Cases.AddRange(nodeData.Cases);
                    tempNode.SetSpeakerName(nodeData.SpeakerName);
                    tempNode.SetTag(nodeData.Tag);


                    _graphView.AddElement(tempNode);

                    for (int i = 0; i < tempNode.Cases.Count; i++)
                        tempNode.AddOutputPort(i + 1);


                    tempNode.SetPosition(new Rect(nodeData.NodePosition,
                        _graphView.defaultNodeSize
                    ));
                }
                //statement node
                else if (nodeData.NodeType == "StatementNode")
                {
                    var tempNode =
                        _graphView.CreateStatementNode(Vector2.zero, nodeData.IsEnd, index);

                    tempNode.GUID = nodeData.GUID;
                    tempNode.Text = nodeData.Text;
                    tempNode.EndAction = nodeData.EndAction;
                    tempNode.SetEnd(nodeData.IsEnd);
                    tempNode.SetSpeakerName(nodeData.SpeakerName);
                    tempNode.SetTag(nodeData.Tag);


                    _graphView.AddElement(tempNode);

                    tempNode.SetPosition(new Rect(nodeData.NodePosition,
                        _graphView.defaultNodeSize
                    ));
                }
            }
        }

        private void SetSpeakersList(List<string> speakers)
        {
            foreach (var sp in speakers)
            {
                if (sp == "None")
                    continue;
                _graphWindow.Speakers.Add(sp);
            }
        }

        private void SetTagsList(List<string> tags)
        {
            foreach (var t in tags)
            {
                if (t == "None")
                    continue;
                _graphWindow.Tags.Add(t);
            }
        }
    }
}