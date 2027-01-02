using Shababeek.ReactiveVars;
using UnityEditor;
using UnityEngine;

namespace Shababeek.Sequencing.Editors
{
    /// <summary>The fields of one transition, drawn the same in the sequence Inspector and in the graph.</summary>
    internal static class TransitionGUI
    {
        private static readonly string[] AllComparisons = { "=", "\u2260", ">", "<", "\u2265", "\u2264" };
        private static readonly string[] EqualityOnly = { "=", "\u2260" };

        /// <summary>Draws a transition with undo. Returns whether anything changed.</summary>
        public static bool Draw(BranchingSequence sequence, StepTransition transition)
        {
            EditorGUI.BeginChangeCheck();
            var steps = sequence.AllSteps;
            var names = new string[steps.Count + 1];
            names[0] = "End Sequence";
            for (int i = 0; i < steps.Count; i++) names[i + 1] = steps[i] ? $"{i}  {StepNames.Short(steps[i])}" : $"{i}  (missing)";
            int target = EditorGUILayout.Popup("Go To", transition.targetStep ? steps.IndexOf(transition.targetStep) + 1 : 0, names);

            var condition = transition.condition;
            var variable = (ScriptableVariable)EditorGUILayout.ObjectField(new GUIContent("If", "The variable to check. Leave it empty to always go."), condition.Variable, typeof(ScriptableVariable), false);
            var comparison = condition.Comparison;
            bool flag = condition.BoolValue;
            int whole = condition.IntValue;
            float number = condition.FloatValue;
            string text = condition.StringValue;
            if (variable) DrawCheck(variable, ref comparison, ref flag, ref whole, ref number, ref text);

            var raised = (GameEvent)EditorGUILayout.ObjectField(new GUIContent("Raise", "Optional. An event raised when this is taken."), transition.transitionEvent, typeof(GameEvent), false);
            string label = EditorGUILayout.DelayedTextField(new GUIContent("Label", "Optional. Shown in the graph."), transition.label);
            if (!EditorGUI.EndChangeCheck()) return false;

            Undo.RecordObject(sequence, "Edit Transition");
            transition.targetStep = target == 0 ? null : steps[target - 1];
            transition.transitionEvent = raised;
            transition.label = label;
            condition.SetVariable(variable);
            condition.SetComparison(comparison);
            condition.BoolValue = flag;
            condition.IntValue = whole;
            condition.FloatValue = number;
            condition.StringValue = text;
            EditorUtility.SetDirty(sequence);
            return true;
        }

        private static void DrawCheck(ScriptableVariable variable, ref ComparisonType comparison, ref bool flag, ref int whole, ref float number, ref string text)
        {
            bool ordered = variable is IntVariable || variable is FloatVariable;
            if (!ordered && !(variable is BoolVariable) && !(variable is TextVariable))
            {
                EditorGUILayout.HelpBox($"A {ObjectNames.NicifyVariableName(variable.GetType().Name)} cannot be compared. Use a bool, int, float or text variable.", MessageType.Warning);
                return;
            }

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PrefixLabel(" ");
            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            int shown = !ordered && (int)comparison > 1 ? 0 : (int)comparison;
            comparison = (ComparisonType)EditorGUILayout.Popup(shown, ordered ? AllComparisons : EqualityOnly, GUILayout.Width(44f));
            if (variable is BoolVariable) flag = EditorGUILayout.Popup(flag ? 0 : 1, new[] { "True", "False" }) == 0;
            else if (variable is IntVariable) whole = EditorGUILayout.DelayedIntField(whole);
            else if (variable is FloatVariable) number = EditorGUILayout.DelayedFloatField(number);
            else text = EditorGUILayout.DelayedTextField(text);
            EditorGUI.indentLevel = indent;
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>A transition in one line, such as "Pressure > 0.8 → Repair".</summary>
        public static string Describe(StepTransition transition)
        {
            string target = transition.targetStep ? StepNames.Short(transition.targetStep) : "End";
            var condition = transition.condition;
            if (!condition.Variable) return $"always \u2192 {target}";
            string value = condition.Variable switch
            {
                BoolVariable => condition.BoolValue.ToString(),
                IntVariable => condition.IntValue.ToString(),
                FloatVariable => condition.FloatValue.ToString("0.###"),
                TextVariable => $"\"{condition.StringValue}\"",
                _ => "?"
            };
            return $"{condition.Variable.name} {AllComparisons[(int)condition.Comparison]} {value} \u2192 {target}";
        }
    }
}
