using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueGraph.Editor
{
    public class DialogueGraphWindow : EditorWindow
    {
        public DialogueGraphView GraphView { get; private set; }
        public List<string> Speakers { get; private set; } = new List<string>() { "None" };
        public List<string> Tags { get; private set; } = new List<string>() { "None" };
        public VisualElement InspectorWindow { get; private set; }

        private HotKeysUtility _hotKeys;
        private ScrollView _nodePropsContainer;
        private VisualElement _settingsContainer;
        private GraphSaveUtility _saveUtility;
        public bool MoveCascade { get; private set; }

        [MenuItem("Tools/Dialogue Graph")]
        public static DialogueGraphWindow OpenDialogueGraphWindow()
        {
            var window = GetWindow<DialogueGraphWindow>();
            window.titleContent = new GUIContent("New File");

            return window;
        }

        private void OnEnable()
        {
            ConstructGraphView();
            GenerateInspectorWindow();

            _hotKeys = new HotKeysUtility();
            _hotKeys.OnCtrlSPressed += OnSaveHotkey;
            _hotKeys.OnShiftEPressed += OnEraseHotKey;
            _hotKeys.OnShiftOPressed += OnOpenHotKey;

            _hotKeys.OnShiftPressed += OnShiftDownHotKey;
            _hotKeys.OnShiftReleased += OnShiftUpHotKey;
            if (_saveUtility == null)
                _saveUtility = GraphSaveUtility.GetInstance(this);
        }

        private void OnDisable()
        {
            rootVisualElement.Remove(GraphView);
            _hotKeys.Dispose();
        }

        public void SetSaveUtility(GraphSaveUtility utility)
        {
            _saveUtility = utility;
        }

        public void GenerateInspectorWindow()
        {
            var inspectorWindow = new TabView();
            var tab1Content = new VisualElement() { name = "TabContent" };
            var tab2Content = new VisualElement() { name = "TabContent" };
            _settingsContainer = tab2Content;

            _nodePropsContainer = new ScrollView() { name = "tab-scroll" };
            _nodePropsContainer.horizontalScroller.visible = false;
            tab1Content.Add(_nodePropsContainer);

            var tab1 = new Tab("Node Properties") { name = "NodePropsContainer"};
            tab1.Add(tab1Content);
            var tab2 = new Tab("Main");
            tab2.Add(tab2Content);
            // var tab2 = new Tab("Main", tab2Content);


            inspectorWindow.Add(tab1);
            inspectorWindow.Add(tab2);
            inspectorWindow.activeTab = tab1;
            // inspectorWindow.AddTab(tab2, false);

            inspectorWindow.styleSheets.Add(Resources.Load<StyleSheet>("DialogueGraph"));

            GenerateMainContent(tab2Content);

            rootVisualElement.Add(inspectorWindow);
            inspectorWindow.StretchToParentSize();
            InspectorWindow = inspectorWindow;
        }

        public void UpdateInspectorWindow(DialogueNode node)
        {
            ClearInspector();

            _nodePropsContainer.Add(CreateSeparator("Node properties"));

            if (_saveUtility.CurrentSaveFile != null)
                titleContent.text = _saveUtility.CurrentSaveFile.fileName;

            if (GraphView.selection.Count == 0)
                return;

            //speaker dropdown field
            var spkIndex = Speakers.IndexOf(node.SpeakerName);
            if (spkIndex < 0 || spkIndex >= Speakers.Count)
                spkIndex = 0;
            var speakerDF = new DropdownField(Speakers, spkIndex) { label = "Speaker" };
            speakerDF.RegisterValueChangedCallback(evt => { node.SetSpeakerName(evt.newValue); });


            //tag dropdown field
            var tagIndex = Tags.IndexOf(node.Tag);
            if (tagIndex < 0 || tagIndex >= Tags.Count)
                tagIndex = 0;
            var tagDF = new DropdownField(Tags, tagIndex) { label = "Tag" };
            tagDF.RegisterValueChangedCallback(evt => { node.SetTag(evt.newValue); });

            _nodePropsContainer.Add(speakerDF);
            _nodePropsContainer.Add(tagDF);


            var textLabel = new Label($"Text:");
            textLabel.name = "CustomLabel";
            var textField = new TextField() { multiline = true };
            textField.RegisterValueChangedCallback(evt => { node.Text = evt.newValue; });
            textField.SetValueWithoutNotify(node.Text);
            _nodePropsContainer.Add(textLabel);
            _nodePropsContainer.Add(textField);

            _nodePropsContainer.styleSheets.Add(Resources.Load<StyleSheet>("DialogueGraph"));


            if (node.GetType() == typeof(CaseNode))
            {
                _nodePropsContainer.Add(CreateSeparator("Case node"));

                var caseNode = (CaseNode)node;

                var cont = new VisualElement() { name = "case-top-container" };
                var casesLabel = new Label("Cases");

                void AddCase(int caseIndex)
                {
                    //add case inside inspector
                    var container = new VisualElement() { name = "case-case" };
                    var label = new Label($"Case {caseIndex + 1}:");
                    var caseTextField = new TextField(string.Empty) { multiline = true };
                    var p = caseNode.OutputPorts[caseIndex];
                    var removeBtn = new Button(() =>
                    {
                        var index = caseNode.RemoveOutputPort(p);
                        if (index >= 0)
                            caseNode.Cases.RemoveAt(index);
                        UpdateInspectorWindow(caseNode);
                    });
                    removeBtn.text = "Remove";

                    caseTextField.RegisterValueChangedCallback(evt => { caseNode.Cases[caseIndex] = evt.newValue; });
                    caseTextField.SetValueWithoutNotify(caseNode.Cases[caseIndex]);

                    container.Add(label);
                    container.Add(caseTextField);
                    container.Add(removeBtn);
                    _nodePropsContainer.Add(container);
                }

                var addCaseBtn = new Button(() =>
                {
                    //add case inside node
                    caseNode.AddOutputPort(caseNode.Cases.Count + 1);
                    //add case for inspector
                    caseNode.Cases.Add(String.Empty);
                    AddCase(caseNode.Cases.Count - 1);
                });
                addCaseBtn.text = "Add case";

                cont.Add(casesLabel);
                cont.Add(addCaseBtn);

                _nodePropsContainer.Add(cont);


                //add cases from the node
                for (int i = 0; i < caseNode.Cases.Count; i++)
                {
                    AddCase(i);
                }
            }
            else if (node.GetType() == typeof(StatementNode))
            {
                _nodePropsContainer.Add(CreateSeparator($"Statement node"));

                var statementNode = (StatementNode)node;

                var container = new VisualElement() { name = "questContainer" };
                var isEndToggle = new Toggle("Is end");
                var redLine = new VisualElement() { name = "endNodeLine" };

                isEndToggle.value = statementNode.IsEnd;

                container.Add(isEndToggle);
                _nodePropsContainer.Add(container);

                //return textField after un selected node
                if (isEndToggle.value)
                {
                    var endActionField = new TextField("End action")
                        { multiline = true, value = statementNode.EndAction };
                    container.Add(endActionField);
                }

                isEndToggle.RegisterValueChangedCallback(evt =>
                {
                    if (evt.newValue)
                    {
                        var textField = new TextField("End action") { multiline = true };
                        textField.value = statementNode.EndAction;
                        statementNode.SetEnd(evt.newValue);

                        textField.RegisterValueChangedCallback((x) => { statementNode.EndAction = x.newValue; });
                        textField.SetValueWithoutNotify(statementNode.EndAction);
                        container.Add(textField);

                        //enable red line
                        statementNode.topContainer.Insert(0, redLine);
                    }
                    else
                    {
                        statementNode.SetEnd(evt.newValue);
                        container.RemoveAt(1);
                        //node.Q("output").RemoveFromClassList("outputRed");
                        statementNode.topContainer.RemoveAt(0);
                    }
                });
            }
        }

        public void ClearInspector()
        {
            _nodePropsContainer.Clear();
            //update speakers and tags
            InspectorWindow.Query<ListView>("SpeakersList").ForEach(x => x.RefreshItems());
        }

        private void OnOpenHotKey()
        {
            string path = EditorUtility.OpenFilePanel("Open", "dialogue1", "asset");
            SaveLoadOperation(false, path);
        }

        private void OnEraseHotKey()
        {
            GraphView.ClearGraph();
            _saveUtility.ClearSaveFile();
            titleContent.text = "New File";
        }

        private void OnShiftUpHotKey()
        {
            MoveCascade = false;
        }

        private void OnShiftDownHotKey()
        {
            MoveCascade = true;
        }

        private void OnSaveHotkey()
        {
            if (!_saveUtility.TrySaveCashGraph())
            {
                //save window
                string path = EditorUtility.SaveFilePanel("Save as", "dialodue1", "", "asset");
                SaveLoadOperation(true, path);
            }
        }

        private void GenerateMainContent(VisualElement contentContainer)
        {
            contentContainer.Add(CreateSeparator("Graph Data"));
            contentContainer.Add(CreateSpeakersBlock());
            contentContainer.Add(CreateTagsBlock());
            contentContainer.Add(CreateSeparator("Tools"));
            contentContainer.Add(CreateToolsBlock());
            contentContainer.Add(CreateSeparator("Export"));
            contentContainer.Add(CreateExportToolsBlock());
        }

        private VisualElement CreateSeparator(string labelText)
        {
            var sep = new VisualElement() { name = "Separator" };
            var label = new Label(labelText) { name = "SepLabel" };
            var line = new VisualElement() { name = "SepLine" };
            sep.Add(label);
            sep.Add(line);
            return sep;
        }

        private VisualElement CreateToolsBlock()
        {
            var block = new VisualElement() { name = "Block" };

            //save button
            block.Add(new Button(() =>
                {
                    string path = EditorUtility.SaveFilePanel("Save as", "dialogue1", "", "asset");
                    SaveLoadOperation(true, path);
                })
                { text = "Save as (Ctrl + S)" });

            //open button
            block.Add(new Button(() =>
                {
                    string path = EditorUtility.OpenFilePanel("Open", "dialogue1", "asset");
                    SaveLoadOperation(false, path);
                })
                { text = "Open (Shift + O)" });


            block.Add(new Button(() =>
            {
                GraphView.ClearGraph();
                _saveUtility.ClearSaveFile();
                titleContent.text = "New File";
            }) { text = "Clear Table (Shift + E)" });


            return block;
        }

        private VisualElement CreateExportToolsBlock()
        {
            var block = new VisualElement() { name = "Block" };

            //compile to xml button
            block.Add(new Button(() =>
                {
                    string path = EditorUtility.SaveFilePanel("Load", "dialogue1", "", "xml");
                    CompileToXml(path);
                })
                { text = "Export to XML" });


            return block;
        }

        private VisualElement CreateSpeakersBlock()
        {
            var block = new VisualElement() { name = "Block" };

            var list = new ListView(Speakers) { name = "SpeakersList" };
            list.horizontalScrollingEnabled = false;
            var textField = new TextField() { label = "Speaker Name" };
            var addSpeakerBtn = new Button() { text = "Add", name = "AddSpeakerBtn" };
            var removeSpeakerBtn = new Button() { text = "Remove", name = "AddSpeakerBtn" };

            addSpeakerBtn.clicked += () =>
            {
                if (Speakers.Contains(textField.value) || textField.value == string.Empty)
                    return;

                Speakers.Add(textField.value);

                textField.value = string.Empty;
                list.RefreshItems();
            };

            removeSpeakerBtn.clicked += () =>
            {
                if (!Speakers.Contains(list.selectedItem) || Speakers.Count == 0)
                    return;

                //dont remove <none>
                if (list.selectedIndex == 0)
                    return;
                Speakers.Remove((string)list.selectedItem);
                list.RefreshItems();
            };

            var label = new Label("Speakers:") { name = "SpeakersLabel" };

            block.Add(label);
            block.Add(list);
            block.Add(textField);
            block.Add(addSpeakerBtn);
            block.Add(removeSpeakerBtn);

            list.RefreshItems();

            return block;
        }

        private VisualElement CreateTagsBlock()
        {
            var block = new VisualElement() { name = "Block" };

            var list = new ListView(Tags) { name = "SpeakersList" };
            list.horizontalScrollingEnabled = false;

            var textField = new TextField() { label = "Tag Name" };
            var addBtn = new Button() { text = "Add", name = "AddSpeakerBtn" };
            var removeBtn = new Button() { text = "Remove", name = "AddSpeakerBtn" };

            addBtn.clicked += () =>
            {
                if (Tags.Contains(textField.value) || textField.value == string.Empty)
                    return;
                Tags.Add(textField.value);

                textField.value = string.Empty;
                list.RefreshItems();
            };

            removeBtn.clicked += () =>
            {
                if (!Tags.Contains(list.selectedItem) || Tags.Count == 0)
                    return;
                //dont remove <none>
                if (list.selectedIndex == 0)
                    return;
                Tags.Remove((string)list.selectedItem);
                list.RefreshItems();
            };

            var label = new Label("Tags:") { name = "SpeakersLabel" };

            block.Add(label);
            block.Add(list);
            block.Add(textField);
            block.Add(addBtn);
            block.Add(removeBtn);

            list.RefreshItems();

            return block;
        }

        private void CompileToXml(string path)
        {
            var con = new ECConverter();
            OnSaveHotkey();
            var d = con.Convert(_saveUtility.CurrentSaveFile);

            var c = new XMLConverter();
            c.SerializeData(path, d);
        }

        private void SaveLoadOperation(bool save, string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                EditorUtility.DisplayDialog("Invalid file name!", "Please enter a valid file name.", "OK");
                return;
            }

            //we need remove all directories from our path that comes before Assets dir
            if (path.Contains("/Assets"))
            {
                var ind = path.IndexOf("/Assets");
                path = path.Remove(0, ind + 1);
            }
            
            if (save)
                _saveUtility.TrySaveGraph(path);
            else
                _saveUtility.LoadGraph(path);

            titleContent.text = _saveUtility.CurrentSaveFile.fileName;
        }

        private void ConstructGraphView()
        {
            GraphView = new DialogueGraphView(this)
            {
                name = "Dialogue Graph",
            };

            GraphView.StretchToParentSize();
            rootVisualElement.Add(GraphView);
        }
    }
}