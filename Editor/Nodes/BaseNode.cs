using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

namespace DialogueGraph.Editor
{
    public abstract class BaseNode : UnityEditor.Experimental.GraphView.Node
    {
        public string GUID { get; set; }
        public string Text { get; set; }
        public string SpeakerName { get; set; }
        public string Tag { get; set; }

        public abstract IEnumerable<Edge> GetConnectedEdges();

        // public abstract NodeExpData ToExpData();

        protected Port GeneratePort(Direction direction, Port.Capacity capacity = Port.Capacity.Single)
        {
            return InstantiatePort(Orientation.Horizontal, direction, capacity, typeof(float));
        }
        
    }
}