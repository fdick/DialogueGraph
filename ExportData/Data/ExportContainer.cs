using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DialogueGraph
{
    [XmlInclude(typeof(NodeExpData))]
    [XmlInclude(typeof(StatementExpData))]
    [XmlInclude(typeof(CaseExpData))]
    [Serializable]
    public class ExportContainer
    {
        public string Name {get;set;}
        public List<NodeExpData> Nodes { get; private set; } = new List<NodeExpData>();
    }
}
