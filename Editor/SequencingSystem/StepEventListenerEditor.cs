using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Shababeek.Sequencing.Editors
{
    /// <summary>Inspector of a Step Event Listener: the steps in a list, and the events of the selected one below it.</summary>
    [CustomEditor(typeof(StepEventListener))]
    public class StepEventListenerEditor : Editor
    {
        private ReorderableList _list;

        private void OnEnable()
        {
            _list = new ReorderableList(serializedObject, serializedObject.FindProperty("stepList"), true, true, true, true)
            {
                drawHeaderCallback = area => EditorGUI.LabelField(area, "Steps"),
                drawElementCallback = DrawStep,
                onAddCallback = AddStep
            };
            if (_list.count > 0) _list.index = 0;
        }

        private void DrawStep(Rect area, int index, bool active, bool focused)
        {
            var entry = _list.serializedProperty.GetArrayElementAtIndex(index);
            int calls = Calls(entry, "onStepStarted") + Calls(entry, "onStepCompleted");
            area.y += 2f;
            area.height = EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(new Rect(area.x, area.y, area.width - 60f, area.height), entry.FindPropertyRelative("step"), GUIContent.none);
            EditorGUI.LabelField(new Rect(area.xMax - 55f, area.y, 55f, area.height), calls == 1 ? "1 call" : $"{calls} calls", EditorStyles.miniLabel);
        }

        private static int Calls(SerializedProperty entry, string unityEvent) => entry.FindPropertyRelative(unityEvent + ".m_PersistentCalls.m_Calls").arraySize;

        // A new element starts as a copy of the last one, calls included, so it is emptied.
        private static void AddStep(ReorderableList list)
        {
            int index = list.serializedProperty.arraySize++;
            var entry = list.serializedProperty.GetArrayElementAtIndex(index);
            entry.FindPropertyRelative("step").objectReferenceValue = null;
            entry.FindPropertyRelative("onStepStarted.m_PersistentCalls.m_Calls").ClearArray();
            entry.FindPropertyRelative("onStepCompleted.m_PersistentCalls.m_Calls").ClearArray();
            list.index = index;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            _list.DoLayoutList();
            if (_list.index >= 0 && _list.index < _list.count)
            {
                var entry = _list.serializedProperty.GetArrayElementAtIndex(_list.index);
                var step = entry.FindPropertyRelative("step").objectReferenceValue as Step;
                EditorGUILayout.LabelField(step ? StepNames.Short(step) : "No step assigned", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(entry.FindPropertyRelative("onStepStarted"), new GUIContent("On Started"));
                EditorGUILayout.PropertyField(entry.FindPropertyRelative("onStepCompleted"), new GUIContent("On Completed"));
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
