using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using System.Collections.Generic;

namespace Shababeek.Sequencing.Editors
{
    /// <summary>
    /// Custom editor for Sequence that provides a reorderable list of steps.
    /// </summary>
    [CustomEditor(typeof(Sequence))]
    public class SequenceEditor : Editor
    {
        private ReorderableList _stepList;
        private Sequence sequence;

        // References panel state
        private List<Object> _usedBy      = new();
        private List<Object> _outgoingRefs = new();
        private bool   _showRefs   = true;
        private string _refsFilter = "";
        private Vector2 _refsScroll;

        private void OnEnable()
        {
            sequence = (Sequence)target;
            _stepList = new ReorderableList(serializedObject, serializedObject.FindProperty("steps"), true, true, true,
                true);
            _stepList.onAddCallback += OnAddCallback;
            _stepList.onRemoveCallback += OnRemoveCallback;
            _stepList.drawElementCallback += DrawElementCallback;
            _stepList.onReorderCallback += OnReorderCallback;

            SequenceSceneReferencesPanel.FindAllReferences(target, _usedBy, _outgoingRefs);
            EditorApplication.hierarchyChanged += OnHierarchyChanged;
        }

        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= OnHierarchyChanged;
        }

        private bool _refsScanQueued;

        private void OnHierarchyChanged()
        {
            if (Application.isPlaying) return;
            if (_refsScanQueued) return;
            _refsScanQueued = true;
            EditorApplication.delayCall += () =>
            {
                _refsScanQueued = false;
                if (target == null) return;
                SequenceSceneReferencesPanel.FindAllReferences(target, _usedBy, _outgoingRefs);
                Repaint();
            };
        }

        private void OnReorderCallback(ReorderableList list)
        {
            serializedObject.ApplyModifiedProperties();
            for (var i = 0; i < sequence.Steps.Count; i++)
            {
                var obj = sequence.Steps[i];
                if (!obj) continue;
                obj.name = StepNames.Full(sequence, i + 1, StepNames.Short(obj));
                EditorUtility.SetDirty(obj);
            }

            var path = AssetDatabase.GetAssetPath(sequence);
            AssetDatabase.ImportAsset(path);
            AssetDatabase.SaveAssets();
        }

        private void DrawElementCallback(Rect rect, int index, bool isactive, bool isfocused)
        {
            if (_stepList.serializedProperty.GetArrayElementAtIndex(index).objectReferenceValue == null)
            {
                EditorGUI.LabelField(rect, "Missing step. Use Refresh Steps to remove it.");
                return;
            }

            var nameRect = rect;
            var objRect = nameRect;
            nameRect.width = rect.width / 3 - 2;
            objRect.width = rect.width * 2f / 3 - 2;
            objRect.x += nameRect.width + 4;
            var step = (Step)_stepList.serializedProperty.GetArrayElementAtIndex(index).objectReferenceValue;
            var elementName = StepNames.Short(step);
            var newName = EditorGUI.DelayedTextField(nameRect, elementName);
            if (newName != elementName)
            {
                Undo.RecordObject(step, "Rename Step");
                step.name = StepNames.Full(sequence, index + 1, newName);
                OnReorderCallback(_stepList);
            }

            EditorGUI.PropertyField(objRect, _stepList.serializedProperty.GetArrayElementAtIndex(index),
                new GUIContent());
        }

        private void OnRemoveCallback(ReorderableList list)
        {
            var item = sequence.Steps[list.index];
            sequence.Steps.RemoveAt(list.index);

            if (item == null) return;
            AssetDatabase.RemoveObjectFromAsset(item);
            AssetDatabase.SaveAssets();
            OnReorderCallback(list);
        }

        private void OnAddCallback(ReorderableList list)
        {
            var path = AssetDatabase.GetAssetPath(sequence);
            var step = CreateInstance<Step>();
            var index = list.serializedProperty.arraySize;
            string name = "Step";
            for (int i = 2; sequence.Steps != null && sequence.Steps.Exists(other => other && StepNames.Short(other) == name); i++) name = $"Step {i}";
            step.name = StepNames.Full(sequence, index + 1, name);
            if (sequence.Steps == null)
            {
                sequence.Init();
            }
            sequence.Steps.Add(step);

            AssetDatabase.AddObjectToAsset(step, $"{path}");
            AssetDatabase.ImportAsset(path);
            serializedObject.ApplyModifiedProperties();
        }

        // Removing a step from the list without the list's own remove button (drag-out, undo, a
        // text edit of the asset) leaves its sub-asset behind, still showing under the sequence.
        private void RefreshSteps()
        {
            serializedObject.ApplyModifiedProperties();

            var path = AssetDatabase.GetAssetPath(sequence);
            var inList = new HashSet<Step>(sequence.Steps);
            var unused = new List<Step>();
            foreach (var sub in AssetDatabase.LoadAllAssetsAtPath(path))
                if (sub is Step step && !inList.Contains(step))
                    unused.Add(step);

            sequence.Steps.RemoveAll(s => s == null);

            if (unused.Count > 0)
            {
                var names = string.Join("\n", unused.ConvertAll(s => "  • " + s.name));
                if (EditorUtility.DisplayDialog("Remove unused steps",
                        $"These steps are not in '{sequence.name}' but are still stored in it:\n\n{names}\n\n" +
                        "Delete them? Anything still referencing them will become Missing.",
                        "Delete", "Keep"))
                {
                    foreach (var step in unused)
                    {
                        AssetDatabase.RemoveObjectFromAsset(step);
                        DestroyImmediate(step, true);
                    }
                }
            }

            EditorUtility.SetDirty(sequence);
            serializedObject.Update();
            OnReorderCallback(_stepList);
            SequenceSceneReferencesPanel.FindAllReferences(target, _usedBy, _outgoingRefs);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.ApplyModifiedProperties();
            base.OnInspectorGUI();
            _stepList.DoLayoutList();
            serializedObject.ApplyModifiedProperties();
            if (GUILayout.Button("Create Sequence in Scene"))
            {
                var obj = new GameObject(sequence.name);
                obj.AddComponent<SequenceBehaviour>().sequence = sequence;
                
                // Create a single StepEventListener with all steps
                var listenerObj = new GameObject($"{sequence.name}_StepListeners");
                var listener = listenerObj.AddComponent<StepEventListener>();
                
                // Initialize the step list
                listener.StepList = new List<StepEventListener.StepWithEvents>();
                
                // Add all steps to the single listener
                foreach (var step in sequence.Steps)
                {
                    listener.AddStep(step);
                }
                
                listenerObj.transform.parent = obj.transform;
                Undo.RegisterCreatedObjectUndo(obj, "Create Sequence In Scene");
                Selection.activeGameObject = obj;
            }

            if (GUILayout.Button(new GUIContent("Refresh Steps",
                    "Renumbers the steps and deletes step sub-assets that are no longer in the list.")))
                RefreshSteps();

            EditorGUILayout.Space(8);
            SequenceSceneReferencesPanel.Draw(target, ref _usedBy, ref _outgoingRefs, ref _showRefs, ref _refsFilter, ref _refsScroll);

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Debug", EditorStyles.boldLabel);

            var resetColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
            if (GUILayout.Button("Reset All Steps"))
            {
                sequence.Reset();
                EditorUtility.SetDirty(sequence);
            }
            GUI.backgroundColor = resetColor;

            if (Application.isPlaying)
            {
                EditorGUILayout.Space(2);
                var text = sequence.Started ? "Restart" : "Start";
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(text)) sequence.Begin();

                if (sequence.Started)
                    if (GUILayout.Button("Next Step"))
                        sequence.CurrentStep.CompleteStep();
                GUILayout.EndHorizontal();

                EditorGUILayout.Space(2);
                EditorGUILayout.LabelField("Step Status", EditorStyles.miniBoldLabel);
                for (int i = 0; i < sequence.Steps.Count; i++)
                {
                    var step = sequence.Steps[i];
                    if (step == null) continue;

                    var isCurrent = sequence.Started && i == sequence.CurrentStepIndex;
                    var statusColor = step.StepStatus switch
                    {
                        SequenceStatus.Started   => new Color(0.4f, 1f, 0.4f),
                        SequenceStatus.Completed => new Color(0.5f, 0.5f, 0.5f),
                        _                        => Color.white,
                    };

                    var style = isCurrent ? EditorStyles.boldLabel : EditorStyles.label;
                    var displayName = StepNames.Short(step);

                    GUI.color = statusColor;
                    EditorGUILayout.LabelField($"  {i + 1}. {displayName}  [{step.StepStatus}]", style);
                    GUI.color = Color.white;
                }
            }
        }
    }
}