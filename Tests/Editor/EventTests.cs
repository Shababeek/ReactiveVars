using NUnit.Framework;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;

namespace Shababeek.ReactiveVars.Tests
{
    [TestFixture]
    public class GameEventTests
    {
        [Test]
        public void RaiseNotifiesOnRaisedSubscribers()
        {
            var evt = ScriptableObject.CreateInstance<GameEvent>();
            int count = 0;
            var sub = evt.OnRaised.Subscribe(_ => count++);

            evt.Raise();
            Assert.AreEqual(1, count);

            evt.Raise();
            Assert.AreEqual(2, count);

            sub.Dispose();
        }

        [Test]
        public void MultipleListenersAllReceive()
        {
            var evt = ScriptableObject.CreateInstance<GameEvent>();
            int count = 0;
            var sub1 = evt.OnRaised.Subscribe(_ => count++);
            var sub2 = evt.OnRaised.Subscribe(_ => count++);

            evt.Raise();
            Assert.AreEqual(2, count);

            sub1.Dispose();
            sub2.Dispose();
        }
    }

    [TestFixture]
    public class GameEventGenericTests
    {
        // ScriptableVariable<T> extends GameEvent<T>, so we can test via FloatVariable
        [Test]
        public void RaiseWithData_StoresTheValueAndNotifiesOnce()
        {
            var v = ScriptableObject.CreateInstance<FloatVariable>();
            v.SetValueWithoutNotify(10f);
            var received = new System.Collections.Generic.List<float>();
            var sub = v.OnValueChanged.Subscribe(received.Add);

            v.Raise(42f);

            CollectionAssert.AreEqual(new[] { 42f }, received);
            Assert.AreEqual(42f, v.Value);
            Assert.AreEqual(10f, v.PreviousValue);
            sub.Dispose();
        }

        [Test]
        public void RaiseWithoutData_NotifiesWithTheCurrentValue()
        {
            var v = ScriptableObject.CreateInstance<FloatVariable>();
            v.SetValueWithoutNotify(10f);
            float received = -1f;
            var sub = v.OnValueChanged.Subscribe(val => received = val);

            v.Raise();

            Assert.AreEqual(10f, received);
            sub.Dispose();
        }

        [Test]
        public void OnRaisedAndOnValueChangedBothFire()
        {
            var v = ScriptableObject.CreateInstance<FloatVariable>();
            bool raisedFired = false;
            float valueChanged = -1f;
            var sub1 = v.OnRaised.Subscribe(_ => raisedFired = true);
            var sub2 = v.OnValueChanged.Subscribe(val => valueChanged = val);

            v.Value = 5f;

            Assert.IsTrue(raisedFired);
            Assert.AreEqual(5f, valueChanged);

            sub1.Dispose();
            sub2.Dispose();
        }
    }
}
