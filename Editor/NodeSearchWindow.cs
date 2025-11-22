using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueGraph.Editor
{
    public class NodeSearchWindow : ScriptableObject, ISearchWindowProvider
    {
        private DialogueGraphView _graphView;
        private EditorWindow _window;
        private Texture2D _identationIcon;

        public void Init(EditorWindow window, DialogueGraphView graphView)
        {
            _graphView = graphView;
            _window = window;

            //indentation hack for search window as a transparent icon
            _identationIcon = new Texture2D(1, 1);
            _identationIcon.SetPixel(0, 0, new Color(0, 0, 0, 0));
            _identationIcon.Apply();
        }


        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context)
        {
            var tree = new List<SearchTreeEntry>
            {
                new SearchTreeGroupEntry(new GUIContent("Create Node"), 0),
                new SearchTreeEntry(new GUIContent("Case Node", _identationIcon))
                {
                    userData = new CaseNode(),
                    level = 1
                },
                new SearchTreeEntry(new GUIContent("Statement Node", _identationIcon))
                {
                    userData = new StatementNode(),
                    level = 1
                }
            };

            return tree;
        }

        public bool OnSelectEntry(SearchTreeEntry SearchTreeEntry, SearchWindowContext context)
        {
            var worldMousePosition = _window.rootVisualElement.ChangeCoordinatesTo(_window.rootVisualElement.parent,
                context.screenMousePosition - _window.position.position);

            var localMousePosition = _graphView.contentViewContainer.WorldToLocal(worldMousePosition);

            switch (SearchTreeEntry.userData)
            {
                case CaseNode q:
                    _graphView.CreateCaseElement(localMousePosition);
                    return true;
                case StatementNode s:
                    _graphView.CreateStatementElement(localMousePosition);
                    return true;
                default:
                    return false;
            }
        }
    }
}