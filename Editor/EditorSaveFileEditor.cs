using UnityEditor;
using UnityEditor.Callbacks;
using DialogueGraph;
using UnityEngine;

namespace DialogueGraph.Editor
{
    public class EditorSaveFileEditor : UnityEditor.Editor
    {
        
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();

            if (GUILayout.Button("Open"))
            {
                // Открываем окно графа и загружаем файл
                var saveFile = (EditorSaveFile)target;
                var path = AssetDatabase.GetAssetPath(saveFile);

                var window = DialogueGraphWindow.OpenDialogueGraphWindow();
                GraphSaveUtility.GetInstance(window).LoadGraph(path);
            }
        }
        
        [OnOpenAsset]
        public static bool OnOpenAsset(int instanceId, int line)
        {
            UnityEngine.Object obj = EditorUtility.InstanceIDToObject(instanceId);
            if (obj is EditorSaveFile)
            {
                var window = DialogueGraphWindow.OpenDialogueGraphWindow();
                var path = AssetDatabase.GetAssetPath(obj);
                var su = GraphSaveUtility.GetInstance(window);
                window.SetSaveUtility(su);
                su.LoadGraph(path);

                return true; 
            }
            return false;
        }
    }
}
