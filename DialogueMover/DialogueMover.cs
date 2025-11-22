using System;
using System.Linq;
using DialogueGraph.Editor;
using UnityEngine;

namespace DialogueGraph
{
    public class DialogueMover : IDisposable
    {
        public ExportContainer CurrentDialogue { get; private set; }
        public NodeExpData CurrentNode { get; private set; }
        public int CurrentDialogueIndex { get; private set; }
        public int DialogueCapacity => CurrentDialogue != null ? CurrentDialogue.Nodes.Count : 0;
        public Action<string> OnEndDialogue { get; set; }


        public void Dispose()
        {
            OnEndDialogue = null;
        }


        public void SetDialogue(ExportContainer dialogue)
        {
            CurrentDialogue = dialogue;
        }

#if UNITY_EDITOR
        public void SetDialogue(EditorSaveFile dialogue)
        {
            var c = new ECConverter();
            CurrentDialogue = c.Convert(dialogue);
        }
#endif

        public bool TryGetNextNode(out NodeExpData outNode, int caseID = 0, bool resetOnEnd = true)
        {
            outNode = null;
            if (CurrentDialogue == null)
                return false;
            if (CurrentDialogueIndex >= DialogueCapacity)
                return false;
            // if (CurrentDialogueIndex == DialogueCapacity - 1 && resetOnEnd)
            //     Reset();

            void EndNode()
            {
                if (CurrentNode is StatementExpData s)
                    OnEndDialogue?.Invoke(s.EndAction);
                else
                    OnEndDialogue?.Invoke(string.Empty);
               
                 if (resetOnEnd) Reset();
            }

            //start dialogue
            if (CurrentNode == null)
            {
                var entry = CurrentDialogue.Nodes.FirstOrDefault(x => x.EntryPoint);
                outNode = CurrentDialogue.Nodes.FirstOrDefault(x => x.ID == entry.ToId);
                CurrentNode = outNode;
                if (CurrentNode == null)
                    Debug.LogError($"Entry point is not exist!");
            }
            //continue dialogue
            else
            {
                if (CurrentNode is CaseExpData c)
                {
                    if (caseID >= c.Cases.Count)
                        Debug.LogError("CaseID is out of range!");

                    var toID = c.Cases[caseID].ToID;

                    //end 
                    if (string.IsNullOrEmpty(toID))
                        EndNode();

                    outNode = CurrentDialogue.Nodes.FirstOrDefault(x => x.ID == toID);
                }
                else
                {
                    outNode = CurrentDialogue.Nodes.FirstOrDefault(x => x.ID == CurrentNode.ToId);
                }

                if (outNode == null)
                    Debug.LogError("I can't find next node");
            }

            CurrentNode = outNode;
            CurrentDialogueIndex++;
            if (CurrentDialogueIndex == DialogueCapacity - 1)
                EndNode();

            return true;
        }

        public bool TryGetNode(int nodeID, out NodeExpData outNode)
        {
            outNode = null;
            if (CurrentDialogue == null)
                return false;
            if (nodeID < 0 || nodeID >= DialogueCapacity)
                return false;

            outNode = CurrentDialogue.Nodes[nodeID];

            return true;
        }

        public void Reset()
        {
            CurrentDialogueIndex = 0;
            CurrentNode = null;
        }
    }
}