using System;
using DialogueGraph.Editor;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.Playables;

namespace DialogueGraph
{
    public class DialogueBehaviour : PlayableBehaviour
    {
        public ExportContainer dialogueContainer;
        public bool takeLocalizedVariant;
        public string tableName;
        public string entryName;
        private AssetTableEntry _dialogueEvent;
        private LocalizedAsset<TextAsset> dialogueAsset;
        
        

        private TimelineDialogueController _controller;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            _controller = playerData as TimelineDialogueController;

            if (_controller is null)
                return;

            if (info.weight == 1)
            {
                if (takeLocalizedVariant)
                {
                    var textAsset = LocalizationSettings.AssetDatabase.GetLocalizedAsset<TextAsset>(tableName, entryName);
                    var c = new XMLConverter();
                    var deserializeFile = c.DeserializeFile<ExportContainer>(textAsset);
                    _controller.StartDialogue(deserializeFile);
                }
                else
                    _controller.StartDialogue(dialogueContainer);
            }
            else
                _controller.EndDialogue();
        }

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            if (_controller == null)
                return;

            _controller.EndDialogue();
        }
    }
}