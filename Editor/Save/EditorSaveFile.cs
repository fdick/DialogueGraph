using System;
using System.Collections.Generic;
using UnityEngine;

namespace DialogueGraph.Editor
{
    [Serializable]
    public class EditorSaveFile : ScriptableObject
    {
        public string fileName;
        public List<Link> Links  = new List<Link>();
        public List<Node> Nodes  = new List<Node>();
        public List<string> Speakers  = new List<string>();
        public List<string> Tags  = new List<string>();
    }
}