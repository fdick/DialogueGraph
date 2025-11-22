using UnityEngine;
using UnityEngine.Playables;

namespace DialogueGraph
{
    public class DialogueBehaviourMixer : PlayableBehaviour
    {
        private TimelineDialogueController _controller;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            _controller = playerData as TimelineDialogueController;

            if (_controller is null)
                return;

            var count = playable.GetInputCount();
            ScriptPlayable<DialogueBehaviour> activePlayable;
            DialogueBehaviour activeBeh;

            bool allZero = true;
            for (int i = 0; i < count; i++)
            {
                var inputAlpha = playable.GetInputWeight(i);

                activePlayable = (ScriptPlayable<DialogueBehaviour>)playable.GetInput(i);
                activeBeh = activePlayable.GetBehaviour();

                if (inputAlpha == 1)
                {
                    allZero = false;
                    _controller.StartDialogue(activeBeh.dialogueContainer);
                    break;
                }
            }

            if (allZero)
                _controller.EndDialogue();

            _controller.ProcessTimelineFrame(playable, info);
        }

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            if (_controller == null)
                return;

            _controller.EndDialogue();
        }
    }
}