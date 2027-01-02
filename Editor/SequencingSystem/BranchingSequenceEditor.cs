using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Shababeek.Sequencing.Editors
{
    /// <summary>
    /// Custom editor for BranchingSequence with step management and transition configuration.
    /// </summary>
    [CustomEditor(typeof(BranchingSequence))]
    public class BranchingSequenceEditor : Editor
    {
        private BranchingSequence _sequence;
        private ReorderableList _stepList;
        private int _selectedStepIndex = -1;
        private Editor _selectedStepEditor;

        private void OnEnable()
        {
            _sequence = (BranchingSequence)target;
            InitializeStepList();
        }

        private void OnDisable()
        {
            if (_selectedStepEditor) DestroyImmediate(_selectedStepEditor);
        }

        private void InitializeStepList()
        {
            var stepsProp = serializedObject.FindProperty("allSteps");
            _stepList = new ReorderableList(serializedObject, stepsProp, true, true, true, true);
            _stepList.onAddCallback += OnAddStep;
            _stepList.onRemoveCallback += OnRemoveStep;
            _stepList.drawElementCallback += DrawStepElement;
            _stepList.drawHeaderCallback += rect => EditorGUI.LabelField(rect, "Steps");
            _stepList.onReorderCallback += OnReorderSteps;
            _stepList.onSelectCallback += list => _selectedStepIndex = list.index;
        }

        #region Step List Callbacks

        private void DrawStepElement(Rect rect, int index, bool isActive, bool isFocused)
        {
            var stepProp = _stepList.serializedProperty.GetArrayElementAtIndex(index);
            if (stepProp.objectReferenceValue == null)
            {
                EditorGUI.LabelField(rect, "Missing step. Remove it with the - button.");
                return;
            }

            var step = (Step)stepProp.objectReferenceValue;
            var elementName = StepNames.Short(step);

            var isEntry = _sequence.EntryStep == step;

            // Name field
            var nameRect = new Rect(rect.x, rect.y + 2, rect.width * 0.4f - 4, EditorGUIUtility.singleLineHeight);
            var newName = EditorGUI.DelayedTextField(nameRect, elementName);
            if (newName != elementName)
            {
                Undo.RecordObject(step, "Rename Step");
                step.name = StepNames.Full(_sequence, index, newName);
                RenameAllSteps();
            }

            // Object field
            var objRect = new Rect(rect.x + rect.width * 0.4f, rect.y + 2, rect.width * 0.35f - 4,
                EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(objRect, stepProp, GUIContent.none);

            // Entry indicator
            var entryRect = new Rect(rect.x + rect.width * 0.75f, rect.y + 2, rect.width * 0.25f,
                EditorGUIUtility.singleLineHeight);
            if (isEntry)
            {
                var prevColor = GUI.color;
                GUI.color = new Color(0.4f, 0.9f, 0.4f);
                EditorGUI.LabelField(entryRect, "[Entry]", EditorStyles.boldLabel);
                GUI.color = prevColor;
            }
            else
            {
                if (GUI.Button(entryRect, "Set Entry"))
                {
                    serializedObject.FindProperty("entryStep").objectReferenceValue = step;
                    serializedObject.ApplyModifiedProperties();
                }
            }
        }

        private void OnAddStep(ReorderableList list)
        {
            var path = AssetDatabase.GetAssetPath(_sequence);
            var step = CreateInstance<Step>();
            var index = _sequence.AllSteps?.Count ?? 0;
            step.name = StepNames.Full(_sequence, index, UnusedName());

            if (_sequence.AllSteps == null) _sequence.Init();

            _sequence.AllSteps.Add(step);
            AssetDatabase.AddObjectToAsset(step, path);

            // Auto-set entry step if this is the first step
            if (_sequence.AllSteps.Count == 1)
            {
                serializedObject.Update();
                serializedObject.FindProperty("entryStep").objectReferenceValue = step;
                serializedObject.ApplyModifiedProperties();
            }

            AssetDatabase.ImportAsset(path);
            serializedObject.Update();
        }

        private void OnRemoveStep(ReorderableList list)
        {
            var step = _sequence.AllSteps[list.index];
            if (step == null)
            {
                _sequence.AllSteps.RemoveAt(list.index);
                EditorUtility.SetDirty(_sequence);
                return;
            }

            // Clean up transitions referencing this step
            CleanupTransitionsForStep(step);

            _sequence.AllSteps.RemoveAt(list.index);
            AssetDatabase.RemoveObjectFromAsset(step);

            // Clear entry step if it was removed
            if (_sequence.EntryStep == step)
            {
                serializedObject.Update();
                serializedObject.FindProperty("entryStep").objectReferenceValue =
                    _sequence.AllSteps.Count > 0 ? _sequence.AllSteps[0] : null;
                serializedObject.ApplyModifiedProperties();
            }

            AssetDatabase.SaveAssets();
            RenameAllSteps();

            if (_selectedStepIndex >= _sequence.AllSteps.Count)
                _selectedStepIndex = _sequence.AllSteps.Count - 1;

            _selectedStepEditor = null;
        }

        private void OnReorderSteps(ReorderableList list)
        {
            serializedObject.ApplyModifiedProperties();
            RenameAllSteps();
        }

        private string UnusedName()
        {
            string name = "Step";
            for (int i = 2; _sequence.AllSteps != null && _sequence.AllSteps.Exists(step => step && StepNames.Short(step) == name); i++) name = $"Step {i}";
            return name;
        }

        private void RenameAllSteps()
        {
            for (var i = 0; i < _sequence.AllSteps.Count; i++)
            {
                var step = _sequence.AllSteps[i];
                if (step == null) continue;
                step.name = StepNames.Full(_sequence, i, StepNames.Short(step));
                EditorUtility.SetDirty(step);
            }

            var path = AssetDatabase.GetAssetPath(_sequence);
            AssetDatabase.ImportAsset(path);
            AssetDatabase.SaveAssets();
        }

        private void CleanupTransitionsForStep(Step step)
        {
            for (int i = _sequence.TransitionGroups.Count - 1; i >= 0; i--)
            {
                var group = _sequence.TransitionGroups[i];
                if (group.fromStep == step)
                {
                    _sequence.TransitionGroups.RemoveAt(i);
                    continue;
                }

                group.transitions.RemoveAll(t => t.targetStep == step);
            }
        }

        #endregion

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // Graph view button
            var prevBgColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.6f, 0.85f, 1f);
            if (GUILayout.Button("Open Graph View", GUILayout.Height(28)))
            {
                BranchingSequenceGraphWindow.Open(_sequence);
            }

            GUI.backgroundColor = prevBgColor;
            EditorGUILayout.Space(4);

            // Core properties
            EditorGUILayout.PropertyField(serializedObject.FindProperty("pitch"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("volume"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("reactiveConditionMonitoring"), new GUIContent("Watch Conditions",
                "Leaves a step as soon as one of its conditions becomes true, and not only when the step is completed."));

            EditorGUILayout.Space(4);

            // Entry step (read-only display, set via step list buttons)
            GUI.enabled = false;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("entryStep"));
            GUI.enabled = true;

            EditorGUILayout.Space(8);

            // Step list
            _stepList.DoLayoutList();
            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space(8);

            // Selected step: transitions + properties
            if (_selectedStepIndex >= 0 && _selectedStepIndex < _sequence.AllSteps.Count)
            {
                DrawSelectedStepPanel();
            }
            else
            {
                EditorGUILayout.LabelField("Select a step to edit it and where it leads.", EditorStyles.centeredGreyMiniLabel);
            }

            EditorGUILayout.Space(8);
            DrawCreateInSceneButton();
            DrawRuntimeControls();

            serializedObject.ApplyModifiedProperties();
        }

        #region Selected Step Panel

        private void DrawSelectedStepPanel()
        {
            var step = _sequence.AllSteps[_selectedStepIndex];
            if (step == null) return;

            EditorGUILayout.LabelField(StepNames.Short(step), EditorStyles.boldLabel);

            // Transitions section
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Transitions", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Checked from top to bottom when the step is done. The first that holds is taken.", EditorStyles.wordWrappedMiniLabel);
            DrawTransitions(step);

            EditorGUILayout.EndVertical();

            // Step properties
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Step Properties", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            if (_selectedStepEditor == null || _selectedStepEditor.target != step)
            {
                if (_selectedStepEditor) DestroyImmediate(_selectedStepEditor);
                _selectedStepEditor = CreateEditor(step);
            }
            _selectedStepEditor.OnInspectorGUI();
            EditorGUILayout.EndVertical();
        }

        private void DrawTransitions(Step step)
        {
            var group = _sequence.TransitionGroups.Find(candidate => candidate.fromStep == step);
            int count = group?.transitions.Count ?? 0;
            if (count == 0) EditorGUILayout.LabelField("The sequence ends after this step.");
            for (int i = 0; i < count; i++)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(TransitionGUI.Describe(group.transitions[i]), EditorStyles.miniBoldLabel);
                using (new EditorGUI.DisabledScope(i == 0))
                    if (GUILayout.Button(new GUIContent("\u25B2", "Check this one earlier"), EditorStyles.miniButton, GUILayout.Width(24))) Change("Move Transition", () => (group.transitions[i - 1], group.transitions[i]) = (group.transitions[i], group.transitions[i - 1]));
                if (GUILayout.Button(new GUIContent("-", "Remove this transition"), EditorStyles.miniButton, GUILayout.Width(24))) Change("Remove Transition", () => group.transitions.RemoveAt(i));
                EditorGUILayout.EndHorizontal();
                TransitionGUI.Draw(_sequence, group.transitions[i]);
                EditorGUILayout.EndVertical();
            }

            if (!GUILayout.Button("Add Transition")) return;
            Change("Add Transition", () =>
            {
                if (group == null)
                {
                    group = new StepTransitionGroup(step);
                    _sequence.TransitionGroups.Add(group);
                }

                group.transitions.Add(new StepTransition());
            });
        }

        // The layout no longer matches the list after a change, so drawing starts over.
        private void Change(string action, System.Action change)
        {
            Undo.RecordObject(_sequence, action);
            change();
            EditorUtility.SetDirty(_sequence);
            GUIUtility.ExitGUI();
        }

        #endregion

        #region Scene Creation & Runtime

        private void DrawCreateInSceneButton()
        {
            if (GUILayout.Button("Create Sequence in Scene"))
            {
                var obj = new GameObject(_sequence.name);
                obj.AddComponent<BranchingSequenceBehaviour>().sequence = _sequence;

                var listenerObj = new GameObject($"{_sequence.name}_StepListeners");
                var listener = listenerObj.AddComponent<StepEventListener>();
                listener.StepList = new List<StepEventListener.StepWithEvents>();

                foreach (var step in _sequence.AllSteps)
                {
                    if (step != null) listener.AddStep(step);
                }

                listenerObj.transform.parent = obj.transform;
                Selection.activeGameObject = obj;
                Undo.RegisterCreatedObjectUndo(obj, "Create Branching Sequence in Scene");
            }
        }

        private void DrawRuntimeControls()
        {
            if (!Application.isPlaying || !_sequence.Started) return;

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Runtime Controls", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Restart"))
            {
                _sequence.Reset();
                _sequence.Begin();
            }

            if (_sequence.CurrentStep != null && GUILayout.Button("Skip Step"))
            {
                _sequence.CurrentStep.CompleteStep();
            }

            EditorGUILayout.EndHorizontal();

            if (_sequence.CurrentStep != null)
            {
                EditorGUILayout.HelpBox($"Current Step: {_sequence.CurrentStep.name}", MessageType.Info);
            }
            else
            {
                EditorGUILayout.HelpBox("Sequence completed.", MessageType.Info);
            }
        }

        #endregion
    }
}
