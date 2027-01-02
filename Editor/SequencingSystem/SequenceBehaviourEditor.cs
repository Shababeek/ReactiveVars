using Shababeek.Sequencing.Editors;
using UnityEditor;
using UnityEngine;

namespace Shababeek.Sequencing
{
    /// <summary>Inspector of the components that run a sequence or a branching sequence.</summary>
    [CustomEditor(typeof(SequenceBehaviour))]
    public class SequenceBehaviourEditor : Editor
    {
        public override bool RequiresConstantRepaint() => Application.isPlaying;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var sequence = serializedObject.FindProperty("sequence");
            EditorGUILayout.PropertyField(sequence);
            if (!sequence.objectReferenceValue) EditorGUILayout.HelpBox("Assign a sequence, or nothing runs.", MessageType.Warning);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("startOnAwake"), new GUIContent("Start By Itself", "Starts when this object is enabled. Otherwise call StartSequence, for example from a Unity event."));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("delay"), new GUIContent("Delay", "Seconds to wait before it starts, however it is started."));

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("onSequenceStarted"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("onSequenceCompleted"));

            EditorGUILayout.Space();
            var keys = serializedObject.FindProperty("enableDebugControls");
            EditorGUILayout.PropertyField(keys, new GUIContent("Debug Keys", "Skip through steps with the keyboard while testing."));
            if (keys.boolValue) DrawKeys();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("enableAnalytics"), new GUIContent("Log Duration", "Writes how long the sequence took to the console."));
            serializedObject.ApplyModifiedProperties();
            if (Application.isPlaying && sequence.objectReferenceValue) DrawControls();
        }

        private void DrawKeys()
        {
            EditorGUI.indentLevel++;
            bool any = false;
            foreach (string field in new[] { "nextStepKey", "skipStepKey", "previousStepKey" })
            {
                var key = serializedObject.FindProperty(field);
                if (key == null) continue;
                EditorGUILayout.PropertyField(key);
                any = true;
            }

            if (!any) EditorGUILayout.HelpBox("Debug keys need the Input System package.", MessageType.Info);
            EditorGUI.indentLevel--;
        }

        private void DrawControls()
        {
            EditorGUILayout.Space();
            var plain = target as SequenceBehaviour;
            var branching = target as BranchingSequenceBehaviour;
            bool started = plain ? plain.Started : branching.Started;
            var step = plain ? plain.sequence.CurrentStep : branching.sequence.CurrentStep;
            EditorGUILayout.LabelField("Now", started ? step ? StepNames.Short(step) : "Finished" : "Not started", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (!started && GUILayout.Button("Start"))
            {
                if (plain) plain.StartSequence();
                else branching.StartSequence();
            }

            if (started && plain && GUILayout.Button("Previous Step")) plain.GoToPreviousStep();
            if (started && GUILayout.Button("Finish Step"))
            {
                if (plain) plain.SkipCurrentStep();
                else branching.SkipCurrentStep();
            }

            if (started && GUILayout.Button("Restart"))
            {
                if (plain) plain.RestartSequence();
                else branching.RestartSequence();
            }

            EditorGUILayout.EndHorizontal();
        }
    }

    /// <summary>The same Inspector for a branching sequence.</summary>
    [CustomEditor(typeof(BranchingSequenceBehaviour))]
    public class BranchingSequenceBehaviourEditor : SequenceBehaviourEditor
    {
    }
}
