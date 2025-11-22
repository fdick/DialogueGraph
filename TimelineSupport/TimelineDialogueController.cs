using DialogueGraph.Editor;
using UnityEngine;
using UnityEngine.Playables;

namespace DialogueGraph
{
    public abstract class TimelineDialogueController : MonoBehaviour
    {
        protected DialogueMover _mover;
        protected ExportContainer _currentDialogueContainer;
        protected bool _isDialogueStarted = false;
        
        public void StartDialogue(ExportContainer container)
        {
            if(container == null)
                return;
            if (_isDialogueStarted)
                return;
            
            _currentDialogueContainer = container;
            _isDialogueStarted = true;

            OnStartDialogue();
        }

        public void EndDialogue()
        {
            if (!_isDialogueStarted)
                return;
            OnEndDialogue();

            _currentDialogueContainer = null;
            _isDialogueStarted = false;
        }
        
        public virtual float GetDuration(ExportContainer container)
        {
            if (container == null)
                return 2;
        
            float totalTime = 0;
            container.Nodes.ForEach(x => totalTime += GetReadTime(x.DialogueText));
            return totalTime;
        }

        public virtual void ProcessTimelineFrame(Playable playable, FrameData info)
        {
        }

        protected abstract void  OnStartDialogue();

        protected abstract void OnEndDialogue();
        
        private float GetReadTime(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;
            var chars = text.ToCharArray();
            var timePerChar = 0.05f;
            var exellentReadTime = chars.Length * timePerChar;
            var additionalTime = exellentReadTime / 3;
            return exellentReadTime + additionalTime;
        }
    }
}