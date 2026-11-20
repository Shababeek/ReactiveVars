using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Shababeek.ReactiveVars.Rx;

namespace Shababeek.ReactiveVars.Tests
{
    [TestFixture]
    public class ColorImageBinderTests : BinderTestBase
    {
        private Image _image;

        private ColorVariable Create(Color start, bool includeAlpha = true, bool smooth = false)
        {
            var variable = Variable<ColorVariable>();
            variable.SetValueWithoutNotify(start);
            var host = InactiveObject();
            _image = host.AddComponent<Image>();
            _image.color = new Color(1f, 1f, 1f, 0.5f);
            var binder = host.AddComponent<ColorImageBinder>();
            Set(binder, "colorVariable", variable);
            Set(binder, "includeAlpha", includeAlpha);
            Set(binder, "smoothTransition", smooth);
            Set(binder, "transitionSpeed", 0.01f);
            host.SetActive(true);
            return variable;
        }

        [Test]
        public void AppliesTheColor_AndFollowsChanges()
        {
            var variable = Create(Color.red);
            Assert.AreEqual(Color.red, _image.color);

            variable.Value = Color.blue;
            Assert.AreEqual(Color.blue, _image.color);
        }

        [Test]
        public void WithoutIncludeAlpha_TheImageKeepsItsAlpha()
        {
            Create(Color.red, includeAlpha: false);
            Assert.AreEqual(new Color(1f, 0f, 0f, 0.5f), _image.color);
        }

        [UnityTest]
        public IEnumerator SmoothTransition_DoesNotSnap()
        {
            var variable = Create(Color.red, smooth: true);
            Assert.AreEqual(Color.red, _image.color, "the first color is applied at once");

            variable.Value = Color.blue;
            yield return null;
            yield return null;

            Assert.Greater(_image.color.r, 0f);
            Assert.Less(_image.color.r, 1f);
        }
    }

    [TestFixture]
    public class Vector3PositionBinderTests : BinderTestBase
    {
        private Transform _target;

        private Vector3Variable Create(Vector3 start, bool useLocalPosition)
        {
            var variable = Variable<Vector3Variable>();
            variable.SetValueWithoutNotify(start);
            var parent = NewObject("Parent").transform;
            parent.position = new Vector3(10f, 0f, 0f);
            _target = NewObject("Target").transform;
            _target.SetParent(parent, false);

            var host = InactiveObject();
            var binder = host.AddComponent<Vector3PositionBinder>();
            Set(binder, "variable", variable);
            Set(binder, "target", _target);
            Set(binder, "useLocalPosition", useLocalPosition);
            host.SetActive(true);
            return variable;
        }

        [Test]
        public void WorldSpace_MovesTheTargetToTheValue()
        {
            var variable = Create(new Vector3(1f, 2f, 3f), useLocalPosition: false);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), _target.position);

            variable.Value = new Vector3(4f, 5f, 6f);
            Assert.AreEqual(new Vector3(4f, 5f, 6f), _target.position);
        }

        [Test]
        public void LocalSpace_IsRelativeToTheParent()
        {
            Create(new Vector3(1f, 2f, 3f), useLocalPosition: true);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), _target.localPosition);
            Assert.AreEqual(new Vector3(11f, 2f, 3f), _target.position);
        }
    }

    [TestFixture]
    public class TransformDriverTests : BinderTestBase
    {
        private Vector3Variable _position;
        private Vector3Variable _scale;
        private QuaternionVariable _rotation;
        private Transform _driven;

        private void Create(bool useLocalSpace = false, bool silent = false)
        {
            _position = Variable<Vector3Variable>();
            _scale = Variable<Vector3Variable>();
            _rotation = Variable<QuaternionVariable>();
            var parent = NewObject("Parent").transform;
            parent.position = new Vector3(10f, 0f, 0f);

            var host = InactiveObject();
            _driven = host.transform;
            _driven.SetParent(parent, false);
            _driven.localPosition = new Vector3(1f, 2f, 3f);
            _driven.localScale = new Vector3(2f, 2f, 2f);
            _driven.localRotation = Quaternion.Euler(0f, 90f, 0f);
            var driver = host.AddComponent<TransformDriver>();
            Set(driver, "positionVariable", _position);
            Set(driver, "scaleVariable", _scale);
            Set(driver, "rotationVariable", _rotation);
            Set(driver, "useLocalSpace", useLocalSpace);
            Set(driver, "silentUpdates", silent);
            host.SetActive(true);
        }

        [UnityTest]
        public IEnumerator WritesWorldPositionRotationAndScale()
        {
            Create();
            yield return null;

            Assert.AreEqual(new Vector3(11f, 2f, 3f), _position.Value);
            Assert.AreEqual(new Vector3(2f, 2f, 2f), _scale.Value);
            Assert.Less(Quaternion.Angle(Quaternion.Euler(0f, 90f, 0f), _rotation.Value), 0.01f);
        }

        [UnityTest]
        public IEnumerator LocalSpace_WritesTheLocalPosition()
        {
            Create(useLocalSpace: true);
            yield return null;

            Assert.AreEqual(new Vector3(1f, 2f, 3f), _position.Value);
        }

        [UnityTest]
        public IEnumerator SilentUpdates_WriteWithoutRaising()
        {
            Create(silent: true);
            int raised = 0;
            using (_position.OnValueChanged.Subscribe(_ => raised++))
            {
                yield return null;
                yield return null;
            }

            Assert.AreEqual(new Vector3(11f, 2f, 3f), _position.Value);
            Assert.AreEqual(0, raised);
        }
    }

    [TestFixture]
    public class DistanceDriverTests : BinderTestBase
    {
        private FloatVariable Create(bool squared)
        {
            var variable = Float(0f);
            var other = NewObject("Other").transform;
            other.position = new Vector3(3f, 4f, 0f);

            var host = InactiveObject();
            var driver = host.AddComponent<DistanceDriver>();
            Set(driver, "variable", variable);
            Set(driver, "targetB", other);
            Set(driver, "useSquaredDistance", squared);
            host.SetActive(true);
            return variable;
        }

        [UnityTest]
        public IEnumerator WritesTheDistance_FromItsOwnTransformByDefault()
        {
            var variable = Create(squared: false);
            yield return null;
            Assert.AreEqual(5f, variable.Value, 0.0001f);
        }

        [UnityTest]
        public IEnumerator SquaredDistance_SkipsTheSquareRoot()
        {
            var variable = Create(squared: true);
            yield return null;
            Assert.AreEqual(25f, variable.Value, 0.0001f);
        }
    }

    [TestFixture]
    public class VelocityDriverTests : BinderTestBase
    {
        [UnityTest]
        public IEnumerator WritesVelocityAndSpeed()
        {
            var velocity = Variable<Vector3Variable>();
            var speed = Float(0f);
            var host = InactiveObject();
            var body = host.AddComponent<Rigidbody>();
            body.useGravity = false;
            var driver = host.AddComponent<VelocityDriver>();
            Set(driver, "velocityVariable", velocity);
            Set(driver, "speedVariable", speed);
            host.SetActive(true);
            body.linearVelocity = new Vector3(1f, 2f, 2f);

            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            Assert.Less(Vector3.Distance(new Vector3(1f, 2f, 2f), velocity.Value), 0.01f);
            Assert.AreEqual(3f, speed.Value, 0.01f);
        }
    }
}
