using System.Text.RegularExpressions;
using NUnit.Framework;
using Shababeek.Sequencing;
using UnityEngine;
using UnityEngine.TestTools;

namespace Shababeek.ReactiveVars.Tests
{
    /// <summary>Sequence actions added from code, before they have a step.</summary>
    [TestFixture]
    public class SequenceActionTests
    {
        private class CountingAction : AbstractSequenceAction
        {
            public int Starts;
            protected override void OnStepStatusChanged(SequenceStatus status)
            {
                if (status == SequenceStatus.Started) Starts++;
            }

            public void Finish() => CompleteStep();
        }

        private GameObject _host;
        private Sequence _sequence;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("Action");
            _sequence = ScriptableObject.CreateInstance<Sequence>();
            _sequence.Init();
            _sequence.Steps.Add(ScriptableObject.CreateInstance<Step>());
            _sequence.Steps.Add(ScriptableObject.CreateInstance<Step>());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_host);
            foreach (var step in _sequence.Steps) Object.DestroyImmediate(step);
            Object.DestroyImmediate(_sequence);
        }

        [Test]
        public void AddedWithoutAStep_WarnsInsteadOfThrowing()
        {
            LogAssert.Expect(LogType.Warning, new Regex("no step assigned"));
            var action = _host.AddComponent<CountingAction>();

            Assert.DoesNotThrow(action.Finish);
        }

        [Test]
        public void StepAssignedLater_IsFollowed()
        {
            LogAssert.Expect(LogType.Warning, new Regex("no step assigned"));
            var action = _host.AddComponent<CountingAction>();
            action.Step = _sequence.Steps[0];
            _sequence.Begin();
            Assert.AreEqual(1, action.Starts);

            action.Step = _sequence.Steps[1];
            _sequence.NextStep();
            Assert.AreEqual(2, action.Starts);

            action.Finish();
            Assert.AreEqual(SequenceStatus.Completed, _sequence.Steps[1].StepStatus);
        }
    }
}
