using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TestTools;

namespace Shababeek.ReactiveVars.Tests
{
    [TestFixture]
    public class EnableComponentBinderTests : BinderTestBase
    {
        private Behaviour _target;

        private void Create(BoolVariable variable, bool invert = false)
        {
            _target = NewObject("Target").AddComponent<Light>();
            var host = InactiveObject();
            var binder = host.AddComponent<EnableComponentBinder>();
            Set(binder, "variable", variable);
            Set(binder, "targetComponent", _target);
            Set(binder, "invert", invert);
            host.SetActive(true);
        }

        [Test]
        public void AppliesTheValueOnEnable_AndFollowsChanges()
        {
            var variable = Bool(false);
            Create(variable);
            Assert.IsFalse(_target.enabled);

            variable.Value = true;
            Assert.IsTrue(_target.enabled);
        }

        [Test]
        public void Invert_FlipsTheValue()
        {
            var variable = Bool(true);
            Create(variable, invert: true);
            Assert.IsFalse(_target.enabled);

            variable.Value = false;
            Assert.IsTrue(_target.enabled);
        }
    }

    [TestFixture]
    public class BoolCanvasGroupBinderTests : BinderTestBase
    {
        private CanvasGroup _group;

        private BoolCanvasGroupBinder Create(BoolVariable variable, bool smoothFade = false, bool invert = false)
        {
            var host = InactiveObject();
            _group = host.AddComponent<CanvasGroup>();
            var binder = host.AddComponent<BoolCanvasGroupBinder>();
            Set(binder, "variable", variable);
            Set(binder, "smoothFade", smoothFade);
            Set(binder, "fadeSpeed", 0.01f);
            Set(binder, "invert", invert);
            host.SetActive(true);
            return binder;
        }

        [Test]
        public void ShowsAndHides_WithInteractionFlags()
        {
            var variable = Bool(true);
            Create(variable);
            Assert.AreEqual(1f, _group.alpha);
            Assert.IsTrue(_group.interactable);
            Assert.IsTrue(_group.blocksRaycasts);

            variable.Value = false;
            Assert.AreEqual(0f, _group.alpha);
            Assert.IsFalse(_group.interactable);
            Assert.IsFalse(_group.blocksRaycasts);
        }

        [Test]
        public void Invert_HidesWhenTrue()
        {
            Create(Bool(true), invert: true);
            Assert.AreEqual(0f, _group.alpha);
        }

        [UnityTest]
        public IEnumerator SmoothFade_StartsAtTheCurrentState_ThenFadesGradually()
        {
            var variable = Bool(true);
            Create(variable, smoothFade: true);
            Assert.AreEqual(1f, _group.alpha, "the first state is applied at once");

            variable.Value = false;
            yield return null;
            yield return null;

            Assert.Less(_group.alpha, 1f);
            Assert.Greater(_group.alpha, 0f);
            Assert.IsFalse(_group.interactable, "interaction switches at once even while fading");
        }
    }

    [TestFixture]
    public class BoolToggleBinderTests : BinderTestBase
    {
        private GameObject _toggled;
        private int _trueCount;
        private int _falseCount;

        private BoolToggleBinder Create(BoolVariable variable, bool invert = false)
        {
            _trueCount = _falseCount = 0;
            _toggled = NewObject("Toggled");
            var onTrue = new UnityEvent();
            onTrue.AddListener(() => _trueCount++);
            var onFalse = new UnityEvent();
            onFalse.AddListener(() => _falseCount++);

            var host = InactiveObject();
            var binder = host.AddComponent<BoolToggleBinder>();
            Set(binder, "variable", variable);
            Set(binder, "objectsToToggle", new[] { _toggled });
            Set(binder, "invert", invert);
            Set(binder, "onTrue", onTrue);
            Set(binder, "onFalse", onFalse);
            host.SetActive(true);
            return binder;
        }

        [Test]
        public void TogglesObjects_AndInvokesTheMatchingEvent()
        {
            var variable = Bool(false);
            Create(variable);
            Assert.IsFalse(_toggled.activeSelf);
            Assert.AreEqual(1, _falseCount);

            variable.Value = true;
            Assert.IsTrue(_toggled.activeSelf);
            Assert.AreEqual(1, _trueCount);
        }

        [Test]
        public void RaisingWithTheSameValue_DoesNotInvokeEventsAgain()
        {
            var variable = Bool(true);
            Create(variable);
            Assert.AreEqual(1, _trueCount);

            variable.Raise();
            variable.Raise();

            Assert.AreEqual(1, _trueCount);
        }

        [Test]
        public void Invert_FlipsObjectsAndEvents()
        {
            Create(Bool(true), invert: true);

            Assert.IsFalse(_toggled.activeSelf);
            Assert.AreEqual(1, _falseCount);
            Assert.AreEqual(0, _trueCount);
        }
    }
}
