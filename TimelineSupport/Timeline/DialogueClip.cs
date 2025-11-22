using System;
using DialogueGraph.Editor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace DialogueGraph
{
    [Serializable]
    public class DialogueClip : ClipBase, ITimelineClipAsset
    {
        public EditorSaveFile dialogueAsset;

        [Header("Localization (Runtime only)")]
        public bool takeLocalizedVariant = false;

        public string tableName;
        public string entryName;

        [NonSerialized] public TimelineDialogueController controller;
        private ECConverter converter = new ECConverter();


        public ClipCaps clipCaps
        {
            get => ClipCaps.None;
        }

        public override double duration
        {
            get
            {
                if (controller == null || dialogueAsset == null)
                    return 5f;
                else
                {
                    var temp = converter.Convert(dialogueAsset);
                    return controller.GetDuration(temp);
                }
            }
        }

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<DialogueBehaviour>.Create(graph);

            if (dialogueAsset != null)
            {
                var beh = playable.GetBehaviour();
                beh.dialogueContainer = converter.Convert(dialogueAsset);
                beh.takeLocalizedVariant = takeLocalizedVariant;
                beh.tableName = tableName;
                beh.entryName = entryName;
            }

            return playable;
        }

        public override string GetName()
        {
            if (dialogueAsset == null)
                return "Empty";
            if (dialogueAsset.Nodes.Count <= 0)
                return $"ERROR: {dialogueAsset.name}";
            
            return dialogueAsset.name;
        }
    }
}