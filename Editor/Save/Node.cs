using System;
using System.Collections.Generic;
using UnityEngine;

namespace DialogueGraph.Editor
{
    [Serializable]
    public class Node
    {
        public string SpeakerName;
        public string Text ;
        public List<string> Cases ;
        public string NodeType ;
        public string GUID ;
        public bool IsEnd ;
        public string EndAction ;
        public Vector2 NodePosition ;
        public string Tag ;

        // public NodeExpData ToExpData()
        // {
        //     if (NodeType == "StatementNode")
        //         return new StatementExpData
        //         {
        //             DialogueText = Text,
        //             ID = GUID,
        //             ToId = string.Empty,
        //             EndAction = EndAction,
        //             IsEndDialogue = IsEnd,
        //             SpeakerName = SpeakerName,
        //             Tag = Tag,
        //         };
        //     else if (NodeType == "CaseNode")
        //         return new CaseExpData
        //         {
        //             DialogueText = Text,
        //             ID = GUID,
        //             SpeakerName = SpeakerName,
        //             Tag = Tag,
        //         };
        //     else if (NodeType == "EntryPointNode")
        //         return new StatementExpData
        //         {
        //             EntryPoint = true,
        //             ToId = id
        //         };
        //
        //     return null;
        // }
    }
}