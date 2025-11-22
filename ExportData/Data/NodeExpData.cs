using System;

namespace DialogueGraph
{
    [Serializable]
    public class NodeExpData
    {
        public string NodeType { get; set; }
        public string ID { get; set; }
        public string DialogueText { get; set; }
        public string ToId { get; set; }
        public string Tag{ get; set; }
        public string SpeakerName { get; set; }
        public bool EntryPoint { get; set; }

        public NodeExpData()
        {
            NodeType = "NodeBase";
            EntryPoint = true;
        }
    }
}
