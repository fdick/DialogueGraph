using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;

namespace DialogueGraph.Editor
{
    public class DialogueNode : BaseNode
    {
        public Action<DialogueNode> OnNodeSelected { get; set; }
        public Action<DialogueNode> OnNodeUnSelected { get; set; }

        protected VisualElement _lContentContaner;
        protected VisualElement _rContentContaner;
        protected VisualElement _tagLine;
        public Port InputPort { get; set; }

        public DialogueNode()
        {
            //remove useless stash
            var icon = this.Q("title-button-container");
            var contents = this.Q("contents");
            icon.RemoveFromHierarchy();
            contents.RemoveFromHierarchy();

            //rename title to speaker label
            var speakerLabel = this.Q("title-label") as Label;
            speakerLabel.name = "SpeakerLabel";
            speakerLabel.text = "Name";

            //add tag line
            _tagLine = new VisualElement() { name = "tagContainer" };
            var tagLabel = new Label() { name = "tagLabel" };

            _tagLine.Add(tagLabel);
            titleContainer.Add(_tagLine);

            //add content container
            var content = new VisualElement() { name = "node-content" };
            contentContainer.Add(content);

            _lContentContaner = new VisualElement() { name = "lContent" };
            _rContentContaner = new VisualElement() { name = "rContent" };


            content.Add(_lContentContaner);
            content.Add(_rContentContaner);

            //generate input port
            InputPort = GeneratePort(Direction.Input, Port.Capacity.Multi);
            InputPort.portName = "In";
            _lContentContaner.Add(InputPort);
        }

        public override IEnumerable<Edge> GetConnectedEdges()
        {
            return InputPort.connections;
        }

        // public override NodeExpData ToExpData()
        // {
        //     NodeExpData node = new NodeExpData
        //     {
        //         ID = GUID,
        //         Tag = Tag,
        //     };
        //
        //     return node;
        // }

        public override void OnSelected()
        {
            base.OnSelected();
            OnNodeSelected?.Invoke(this);
        }

        public override void OnUnselected()
        {
            base.OnUnselected();
            OnNodeUnSelected?.Invoke(this);
        }

        public void SetSpeakerName(string name)
        {
            SpeakerName = name;
            var l = titleContainer.Q("SpeakerLabel") as Label;
            l.text = name;
        }

        public void SetTag(string tag)
        {
            Tag = tag;
            _tagLine.style.visibility =
                new StyleEnum<Visibility>(tag == "None" ? Visibility.Hidden : Visibility.Visible);
        }
    }
}