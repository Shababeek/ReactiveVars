using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Shababeek.ReactiveVars.Tests
{
    [TestFixture]
    public class BinderPollTests
    {
        private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

        private GameObject _host;
        private GameObject _target;
        private BoolVariable _variable;

        [SetUp]
        public void SetUp()
        {
            _variable = ScriptableObject.CreateInstance<BoolVariable>();
            _variable.SetValueWithoutNotify(true);
            _target = new GameObject("Target");
        }

        [TearDown]
        public void TearDown()
        {
            if (_host) Object.DestroyImmediate(_host);
            if (_target) Object.DestroyImmediate(_target);
            Object.DestroyImmediate(_variable);
        }

        [UnityTest]
        public IEnumerator PollMode_PicksUpSilentChanges()
        {
            CreateActiveBinder(BinderUpdateMode.Poll);
            yield return null;
            Assert.IsTrue(_target.activeSelf);

            _variable.SetValueWithoutNotify(false);
            yield return null;

            Assert.IsFalse(_target.activeSelf);
        }

        [UnityTest]
        public IEnumerator SubscribeMode_IsNotPolled()
        {
            CreateActiveBinder(BinderUpdateMode.Subscribe);
            yield return null;
            Assert.AreEqual(0, BinderPoller.Count);

            _variable.SetValueWithoutNotify(false);
            yield return null;
            Assert.IsTrue(_target.activeSelf, "a silent change must not reach a binder in Subscribe mode");

            _variable.Value = false;
            Assert.IsFalse(_target.activeSelf);
        }

        [UnityTest]
        public IEnumerator PollMode_WorksOnABinderWithItsOwnUpdate()
        {
            _host = new GameObject("FadeBinder");
            _host.SetActive(false);
            var group = _host.AddComponent<CanvasGroup>();
            var binder = _host.AddComponent<BoolCanvasGroupBinder>();
            SetField(binder, typeof(BoolCanvasGroupBinder), "variable", _variable);
            SetField(binder, typeof(BoolCanvasGroupBinder), "smoothFade", false);
            SetField(binder, typeof(VariableBinder<BoolVariable>), "updateMode", BinderUpdateMode.Poll);
            _host.SetActive(true);
            yield return null;
            float shownAlpha = group.alpha;

            _variable.SetValueWithoutNotify(false);
            yield return null;

            Assert.AreNotEqual(shownAlpha, group.alpha, "the binder's own Update used to hide the base class poll");
        }

        [UnityTest]
        public IEnumerator DisablingAPolledBinder_StopsPollingIt()
        {
            var binder = CreateActiveBinder(BinderUpdateMode.Poll);
            yield return null;
            Assert.AreEqual(1, BinderPoller.Count);

            binder.enabled = false;
            _variable.SetValueWithoutNotify(false);
            yield return null;

            Assert.AreEqual(0, BinderPoller.Count);
            Assert.IsTrue(_target.activeSelf);
        }

        private GameObjectActiveBinder CreateActiveBinder(BinderUpdateMode mode)
        {
            _host = new GameObject("ActiveBinder");
            _host.SetActive(false);
            var binder = _host.AddComponent<GameObjectActiveBinder>();
            SetField(binder, typeof(GameObjectActiveBinder), "variable", _variable);
            SetField(binder, typeof(GameObjectActiveBinder), "targetObject", _target);
            SetField(binder, typeof(VariableBinder<BoolVariable>), "updateMode", mode);
            _host.SetActive(true);
            return binder;
        }

        private static void SetField(object instance, System.Type declaringType, string name, object value)
        {
            var field = declaringType.GetField(name, Private);
            Assert.IsNotNull(field, $"{declaringType.Name}.{name} not found");
            field.SetValue(instance, value);
        }
    }
}
