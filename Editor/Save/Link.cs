using System;

namespace DialogueGraph.Editor
{
    [Serializable]
    public class Link
    {
        public string FromGuid;
        public string ToGuid;
        public string PortName;
    }
}
