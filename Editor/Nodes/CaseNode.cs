using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;

namespace DialogueGraph.Editor
{
    public class CaseNode : DialogueNode
    {
        public List<string> Cases { get; private set; } = new List<string>();
        public List<Port> OutputPorts { get; private set; } = new List<Port>();


        public override IEnumerable<Edge> GetConnectedEdges()
        {
            var l = new List<Edge>();
            l.AddRange(base.GetConnectedEdges());
            foreach (var p in OutputPorts)
            {
                l.AddRange(p.connections);
            }

            return l;
        }

        // public override NodeExpData ToExpData()
        // {
        //     var node = new CaseExpData
        //     {
        //         DialogueText = Text,
        //         ID = GUID,
        //         SpeakerName = SpeakerName,
        //         Tag = Tag,
        //     };
        //     for (int i = 0; i < Cases.Count; i++)
        //     {
        //         var edge = OutputPorts[i].connections.FirstOrDefault(x => x != null);
        //
        //         var c = new Case
        //         {
        //             ToID = edge != null ? (edge.input.node as DialogueNode).GUID : string.Empty,
        //             Text = Cases[i],
        //         };
        //
        //         node.Cases.Add(c);
        //     }
        //
        //     return node;
        // }

        public void AddOutputPort(int portIndex = -1)
        {
            var port = GeneratePort(Direction.Output);
            if (portIndex < 0)
                port.portName = $"Out ({Cases.Count})";
            else
                port.portName = $"Out ({portIndex})";

            var container = new VisualElement() { name = "caseContainer" };
            var bot = new VisualElement() { name = "botCase" };
            container.Add(bot);
            _rContentContaner.Add(container);

            bot.Add(port);
            OutputPorts.Add(port);

            RefreshPorts();
            RefreshExpandedState();
        }

        public void RemoveOutputPort(int portIndex)
        {
            //dont remove last port
            if (portIndex < 0 || portIndex >= OutputPorts.Count || OutputPorts.Count == 1)
                return;
            var cons = OutputPorts[portIndex].connections.ToList();
            foreach (var e in cons)
            {
                e.input.Disconnect(e);
                e.output.Disconnect(e);
                e.RemoveFromHierarchy();
            }

            OutputPorts[portIndex].RemoveFromHierarchy();
            OutputPorts.RemoveAt(portIndex);

            UpdatePortsNumeric();
            RefreshPorts();
            RefreshExpandedState();
        }

        public int RemoveOutputPort(Port port)
        {
            if (!OutputPorts.Contains(port) || Cases.Count == 1)
                return -1;

            var index = OutputPorts.IndexOf(port);
            RemoveOutputPort(index);
            return index;
        }

        private void UpdatePortsNumeric()
        {
            for (int i = 0; i < OutputPorts.Count; i++)
            {
                var p = OutputPorts[i];
                p.portName = $"Out ({i + 1})";
            }
        }
    }
}