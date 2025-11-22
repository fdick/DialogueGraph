using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueGraph.Editor
{
    public class StatementNode : DialogueNode
    {
        public bool IsEnd { get; set; } = false;
        public string EndAction { get; set; }
        public Port OutputPort { get; set; }

        private VisualElement _endLine;

        public StatementNode()
        {
            //generate output port
            OutputPort = GeneratePort(Direction.Output);
            OutputPort.portName = "Out";
            _rContentContaner.Add(OutputPort);

            SetEnd(false);
        }

        public override IEnumerable<Edge> GetConnectedEdges()
        {
            var l = new List<Edge>();
            l.AddRange(base.GetConnectedEdges());
            l.AddRange(OutputPort.connections);
            return l;
        }


        // public override NodeExpData ToExpData()
        // {
        //     var edge = OutputPort.connections.ToList().Where((x) => x.input != null).ToArray();
        //
        //
        //     StatementExpData node = new StatementExpData
        //     {
        //         DialogueText = Text,
        //         ID = GUID,
        //         ToId = string.Empty,
        //         EndAction = EndAction,
        //         IsEndDialogue = IsEnd,
        //         SpeakerName = SpeakerName,
        //         Tag = Tag,
        //     };
        //
        //     if (edge.Length > 0)
        //         node.ToId = (edge[0]?.input.node as DialogueNode).GUID;
        //
        //     return node;
        // }

        public void SetEnd(bool isEnd)
        {
            IsEnd = isEnd;
            OutputPort.style.visibility = new StyleEnum<Visibility>(isEnd ? Visibility.Hidden : Visibility.Visible);
            if (isEnd)
            {
                var l =  OutputPort.connections.ToList();
                //drop all connections
                foreach (var c in l)
                {
                    c.input.DisconnectAll();
                    c.output.DisconnectAll();
                    c.RemoveFromHierarchy();
                }

                //change color
                _rContentContaner.style.backgroundColor = new StyleColor(new Color(20, 0, 0, 0.7f));
            }
            else
                _rContentContaner.style.backgroundColor = new StyleColor();
        }
    }
}