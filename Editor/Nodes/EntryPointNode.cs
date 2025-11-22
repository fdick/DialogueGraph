using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;

namespace DialogueGraph.Editor
{
    public class EntryPointNode : BaseNode
    {
        public Port OutputPort { get; set; }

        public EntryPointNode()
        {
            var generatedPort = GeneratePort(Direction.Output);
            generatedPort.portName = "Next";
            outputContainer.Add(generatedPort);
            OutputPort = generatedPort;
        }

        public override IEnumerable<Edge> GetConnectedEdges()
        {
            return OutputPort.connections;
        }

        // public override NodeExpData ToExpData()
        // {
        //     var edge = OutputPort.connections.ToList().FirstOrDefault((x) => x.output is { node: EntryPointNode });
        //
        //     NodeExpData node = new NodeExpData
        //     {
        //         NodeType = "Node",
        //         DialogueText = string.Empty,
        //         ID = GUID,
        //         ToId = edge == null ? string.Empty : (edge.output.node as EntryPointNode).GUID,
        //         SpeakerName = string.Empty,
        //         Tag = string.Empty,
        //     };
        //
        //     return node;
        // }
    }
}