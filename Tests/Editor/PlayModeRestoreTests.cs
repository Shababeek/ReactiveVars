using NUnit.Framework;
using Shababeek.ReactiveVars.Editors;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;

namespace Shababeek.ReactiveVars.EditorTests
{
    [TestFixture]
    public class PlayModeRestoreTests
    {
        private FloatVariable _variable;

        [SetUp]
        public void SetUp()
        {
            _variable = ScriptableObject.CreateInstance<FloatVariable>();
            _variable.SetValueWithoutNotify(5f);
        }

        [TearDown]
        public void TearDown()
        {
            PlayModeVariableRestorer.RestoreAll();
            Object.DestroyImmediate(_variable);
        }

        [Test]
        public void NewVariables_RevertByDefault()
        {
            Assert.AreEqual(PlayModeChanges.Revert, _variable.PlayModeChanges);
        }

        [Test]
        public void Revert_PutsThePrePlayValueBackWithoutNotifying()
        {
            PlayModeVariableRestorer.Capture(_variable);
            _variable.Value = 9f;
            int notifications = 0;
            _variable.OnValueChanged.Subscribe(_ => notifications++);

            PlayModeVariableRestorer.RestoreAll();

            Assert.AreEqual(5f, _variable.Value);
            Assert.AreEqual(0, notifications);
        }

        [Test]
        public void Keep_LeavesTheChangedValue()
        {
            _variable.PlayModeChanges = PlayModeChanges.Keep;
            PlayModeVariableRestorer.Capture(_variable);
            _variable.Value = 9f;

            PlayModeVariableRestorer.RestoreAll();

            Assert.AreEqual(9f, _variable.Value);
        }

        [Test]
        public void SwitchingToKeepWhilePlaying_KeepsTheValueAndTheSetting()
        {
            PlayModeVariableRestorer.Capture(_variable);
            _variable.Value = 9f;
            _variable.PlayModeChanges = PlayModeChanges.Keep;

            PlayModeVariableRestorer.RestoreAll();

            Assert.AreEqual(9f, _variable.Value);
            Assert.AreEqual(PlayModeChanges.Keep, _variable.PlayModeChanges);
        }

        [Test]
        public void SwitchingToRevertWhilePlaying_RevertsTheValueAndKeepsTheSetting()
        {
            _variable.PlayModeChanges = PlayModeChanges.Keep;
            PlayModeVariableRestorer.Capture(_variable);
            _variable.Value = 9f;
            _variable.PlayModeChanges = PlayModeChanges.Revert;

            PlayModeVariableRestorer.RestoreAll();

            Assert.AreEqual(5f, _variable.Value);
            Assert.AreEqual(PlayModeChanges.Revert, _variable.PlayModeChanges);
        }

        [Test]
        public void Capture_KeepsTheFirstSnapshot()
        {
            PlayModeVariableRestorer.Capture(_variable);
            _variable.Value = 9f;
            PlayModeVariableRestorer.Capture(_variable);

            PlayModeVariableRestorer.RestoreAll();

            Assert.AreEqual(5f, _variable.Value);
        }

        [Test]
        public void RestoreAll_DetachesSubscribers_FromVariablesAndEvents()
        {
            var gameEvent = ScriptableObject.CreateInstance<GameEvent>();
            int variableCalls = 0, raisedCalls = 0, eventCalls = 0;
            _variable.OnValueChanged.Subscribe(_ => variableCalls++);
            _variable.OnRaised.Subscribe(_ => raisedCalls++);
            gameEvent.OnRaised.Subscribe(_ => eventCalls++);

            PlayModeVariableRestorer.RestoreAll();
            _variable.Value = 1f;
            gameEvent.Raise();

            Assert.AreEqual(0, variableCalls);
            Assert.AreEqual(0, raisedCalls);
            Assert.AreEqual(0, eventCalls);
            Object.DestroyImmediate(gameEvent);
        }

        [Test]
        public void SceneReferenceVariables_AlwaysRevert()
        {
            var transformVariable = ScriptableObject.CreateInstance<TransformVariable>();
            transformVariable.PlayModeChanges = PlayModeChanges.Keep;

            Assert.IsTrue(transformVariable.AlwaysRevertsAfterPlay);
            Assert.AreEqual(PlayModeChanges.Revert, transformVariable.PlayModeChanges);
            Object.DestroyImmediate(transformVariable);
        }
    }
}
