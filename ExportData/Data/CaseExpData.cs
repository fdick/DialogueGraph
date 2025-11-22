using System;
using System.Collections.Generic;

namespace DialogueGraph
{
    [Serializable]
    public class Case
    {
        public string ToID { get; set; }
        public string Text { get; set; }
    }

    [Serializable]
    public class CaseExpData : NodeExpData
    {
        public List<Case> Cases { get; set; }

        public CaseExpData()
        {
            NodeType = "CaseNode";
            EntryPoint = false;
            Cases = new List<Case>();
        }
    }
}