using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace DialogueGraph
{
    [TrackColor(0.4f, 0.2f, 0.6f)]
    [TrackBindingType(typeof(TimelineDialogueController))]
    [TrackClipType(typeof(DialogueClip))]
    public class DialogueTrack : TrackAsset
    {
        private TimelineClip _clip;

        // public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        // {
        //     return ScriptPlayable<DialogueBehaviourMixer>.Create(graph, inputCount);
        // }

        protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
        {
            var director = gameObject.GetComponent<PlayableDirector>();
            var controller = director.GetGenericBinding(this);

            if (clip.asset is DialogueClip dc)
            {
                dc.controller = controller as TimelineDialogueController;
                SetTimelineClipName(clip);
            }

            return base.CreatePlayable(graph, gameObject, clip);
        }

        private void SetTimelineClipName(TimelineClip clip)
        {
            if (clip == null)
                return;
            var c = clip.asset as ClipBase;
            clip.displayName = c.GetName();
        }
    }
}