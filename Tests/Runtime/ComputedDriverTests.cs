using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Shababeek.ReactiveVars.Tests
{
    [TestFixture]
    public class ComparisonDriverTests : BinderTestBase
    {
        private BoolVariable Create(FloatVariable source, NumberComparison comparison, NumericalReference threshold,
            bool everyFrame = false)
        {
            var result = Bool(false);
            var host = InactiveObject();
            var driver = host.AddComponent<ComparisonDriver>();
            Set(driver, "variable", result);
            Set(driver, "source", source);
            Set(driver, "comparison", comparison);
            Set(driver, "threshold", threshold);
            Set(driver, "everyFrame", everyFrame);
            host.SetActive(true);
            return result;
        }

        [Test]
        public void WritesTheResultOnEnable_AndWhenTheSourceChanges()
        {
            var health = Float(50f);
            var isLow = Create(health, NumberComparison.LessThan, new NumericalReference(20f));
            Assert.IsFalse(isLow.Value);

            health.Value = 10f;
            Assert.IsTrue(isLow.Value);

            health.Value = 20f;
            Assert.IsFalse(isLow.Value, "20 is not below 20");
        }

        [Test]
        public void AVariableThreshold_IsWatchedToo()
        {
            var health = Float(50f);
            var limit = Float(20f);
            var isLow = Create(health, NumberComparison.LessThan, new NumericalReference(limit));
            Assert.IsFalse(isLow.Value);

            limit.Value = 60f;
            Assert.IsTrue(isLow.Value);
        }

        [Test]
        public void RaisesTheOutputOnlyWhenTheResultChanges()
        {
            var health = Float(50f);
            var isLow = Create(health, NumberComparison.LessThan, new NumericalReference(20f));
            int raised = 0;
            using (isLow.OnValueChanged.Subscribe(new CountingObserver(() => raised++)))
            {
                health.Value = 40f;
                health.Value = 30f;
                Assert.AreEqual(0, raised);

                health.Value = 5f;
                health.Value = 4f;
                Assert.AreEqual(1, raised);
            }
        }

        [UnityTest]
        public IEnumerator EveryFrame_PicksUpSilentWrites()
        {
            var health = Float(50f);
            var isLow = Create(health, NumberComparison.LessThan, new NumericalReference(20f), everyFrame: true);

            health.SetValueWithoutNotify(5f);
            yield return null;

            Assert.IsTrue(isLow.Value);
        }

        [TestCase(1f, NumberComparison.LessThan, 2f, true)]
        [TestCase(2f, NumberComparison.LessThan, 2f, false)]
        [TestCase(2f, NumberComparison.LessOrEqual, 2f, true)]
        [TestCase(3f, NumberComparison.GreaterThan, 2f, true)]
        [TestCase(2f, NumberComparison.GreaterOrEqual, 2f, true)]
        [TestCase(2.00001f, NumberComparison.Equals, 2f, true)]
        [TestCase(2.1f, NumberComparison.Equals, 2f, false)]
        [TestCase(2.1f, NumberComparison.NotEquals, 2f, true)]
        public void Compare(float value, NumberComparison comparison, float threshold, bool expected)
        {
            Assert.AreEqual(expected, ComparisonDriver.Compare(value, comparison, threshold));
        }
    }

    [TestFixture]
    public class ComputedNumberDriverTests : BinderTestBase
    {
        private T Create<T>(NumericalReference a, NumberOperation operation, NumericalReference b) where T : ScriptableVariable
        {
            var result = Variable<T>();
            var host = InactiveObject();
            var driver = host.AddComponent<ComputedNumberDriver>();
            Set(driver, "variable", result);
            Set(driver, "a", a);
            Set(driver, "operation", operation);
            Set(driver, "b", b);
            host.SetActive(true);
            return result;
        }

        [Test]
        public void Percent_FollowsBothInputs()
        {
            var health = Float(50f);
            var maxHealth = Float(200f);
            var percent = Create<FloatVariable>(new NumericalReference(health), NumberOperation.Percent,
                new NumericalReference(maxHealth));
            Assert.AreEqual(25f, percent.Value, 0.0001f);

            health.Value = 100f;
            Assert.AreEqual(50f, percent.Value, 0.0001f);

            maxHealth.Value = 100f;
            Assert.AreEqual(100f, percent.Value, 0.0001f);
        }

        [Test]
        public void AnIntOutput_IsRounded()
        {
            var result = Create<IntVariable>(new NumericalReference(7f), NumberOperation.Divide, new NumericalReference(2f));
            Assert.AreEqual(4, result.Value);
        }

        [TestCase(6f, NumberOperation.Add, 3f, 9f)]
        [TestCase(6f, NumberOperation.Subtract, 3f, 3f)]
        [TestCase(6f, NumberOperation.Multiply, 3f, 18f)]
        [TestCase(6f, NumberOperation.Divide, 3f, 2f)]
        [TestCase(6f, NumberOperation.Divide, 0f, 0f)]
        [TestCase(6f, NumberOperation.Percent, 0f, 0f)]
        [TestCase(6f, NumberOperation.Min, 3f, 3f)]
        [TestCase(6f, NumberOperation.Max, 3f, 6f)]
        [TestCase(6f, NumberOperation.Average, 3f, 4.5f)]
        public void Compute(float a, NumberOperation operation, float b, float expected)
        {
            Assert.AreEqual(expected, ComputedNumberDriver.Compute(a, operation, b), 0.0001f);
        }
    }

    [TestFixture]
    public class BoolLogicDriverTests : BinderTestBase
    {
        private BoolVariable Create(BoolOperation operation, params BoolVariable[] inputs)
        {
            var result = Bool(false);
            var host = InactiveObject();
            var driver = host.AddComponent<BoolLogicDriver>();
            Set(driver, "variable", result);
            Set(driver, "operation", operation);
            Set(driver, "inputs", inputs);
            host.SetActive(true);
            return result;
        }

        [Test]
        public void All_IsTrueOnlyWhenEveryInputIsTrue()
        {
            var unlocked = Bool(true);
            var powered = Bool(false);
            var canOpen = Create(BoolOperation.All, unlocked, powered);
            Assert.IsFalse(canOpen.Value);

            powered.Value = true;
            Assert.IsTrue(canOpen.Value);

            unlocked.Value = false;
            Assert.IsFalse(canOpen.Value);
        }

        [Test]
        public void EmptySlots_AreIgnored()
        {
            var canOpen = Create(BoolOperation.All, Bool(true), null);
            Assert.IsTrue(canOpen.Value);
        }

        [TestCase(BoolOperation.All, 2, 2, true)]
        [TestCase(BoolOperation.All, 1, 2, false)]
        [TestCase(BoolOperation.Any, 1, 2, true)]
        [TestCase(BoolOperation.Any, 0, 2, false)]
        [TestCase(BoolOperation.None, 0, 2, true)]
        [TestCase(BoolOperation.None, 1, 2, false)]
        [TestCase(BoolOperation.ExactlyOne, 1, 3, true)]
        [TestCase(BoolOperation.ExactlyOne, 2, 3, false)]
        [TestCase(BoolOperation.All, 0, 0, false)]
        [TestCase(BoolOperation.None, 0, 0, false)]
        public void Combine(BoolOperation operation, int trueCount, int inputCount, bool expected)
        {
            Assert.AreEqual(expected, BoolLogicDriver.Combine(operation, trueCount, inputCount));
        }
    }

    internal sealed class CountingObserver : System.IObserver<bool>
    {
        private readonly System.Action _onNext;
        public CountingObserver(System.Action onNext) { _onNext = onNext; }
        public void OnNext(bool value) => _onNext();
        public void OnError(System.Exception error) { }
        public void OnCompleted() { }
    }
}
