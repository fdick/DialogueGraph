using System;

namespace DialogueGraph
{
    [Serializable]
    public class StatementExpData : NodeExpData
    {
        public bool IsEndDialogue { get; set; }
        public string EndAction { get; set; }

        public StatementExpData()
        {
            EntryPoint = false;
            NodeType = "StatementNode";
        }
    }
}
