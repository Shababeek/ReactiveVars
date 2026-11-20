using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Shababeek.ReactiveVars.Tests
{
    [TestFixture]
    public class NumericalFillBinderTests : BinderTestBase
    {
        private Image _image;

        private void Create(ScriptableVariable variable, bool invertFill = false, bool smoothFill = false)
        {
            var host = InactiveObject();
            _image = host.AddComponent<Image>();
            _image.fillAmount = 1f;
            var binder = host.AddComponent<NumericalFillBinder>();
            Set(binder, "variable", variable);
            Set(binder, "minValue", 0f);
            Set(binder, "maxValue", 200f);
            Set(binder, "invertFill", invertFill);
            Set(binder, "smoothFill", smoothFill);
            Set(binder, "fillSpeed", 0.01f);
            host.SetActive(true);
        }

        [Test]
        public void MapsTheRangeToFill_AndClamps()
        {
            var variable = Float(50f);
            Create(variable);
            Assert.AreEqual(0.25f, _image.fillAmount, 0.0001f);

            variable.Value = 500f;
            Assert.AreEqual(1f, _image.fillAmount, 0.0001f);

            variable.Value = -10f;
            Assert.AreEqual(0f, _image.fillAmount, 0.0001f);
        }

        [Test]
        public void InvertFill_EmptiesAsTheValueRises()
        {
            Create(Float(50f), invertFill: true);
            Assert.AreEqual(0.75f, _image.fillAmount, 0.0001f);
        }

        [Test]
        public void AcceptsAnIntVariable()
        {
            var variable = Variable<IntVariable>();
            variable.SetValueWithoutNotify(100);
            Create(variable);
            Assert.AreEqual(0.5f, _image.fillAmount, 0.0001f);
        }

        [Test]
        public void ANonNumericalVariable_IsIgnored()
        {
            var variable = Bool(true);
            Create(variable);
            variable.Value = false;

            Assert.AreEqual(1f, _image.fillAmount, "fill is left as it was");
        }

        [UnityTest]
        public IEnumerator SmoothFill_MovesGradually()
        {
            var variable = Float(200f);
            Create(variable, smoothFill: true);
            yield return null;

            variable.Value = 0f;
            yield return null;
            yield return null;

            Assert.Less(_image.fillAmount, 1f);
            Assert.Greater(_image.fillAmount, 0f);
        }
    }

    [TestFixture]
    public class NumericalScaleBinderTests : BinderTestBase
    {
        private Transform Create(ScriptableVariable variable, NumericalScaleBinder.ScaleMode mode)
        {
            var host = InactiveObject();
            var binder = host.AddComponent<NumericalScaleBinder>();
            Set(binder, "variable", variable);
            Set(binder, "minValue", 0f);
            Set(binder, "maxValue", 10f);
            Set(binder, "scaleMode", mode);
            Set(binder, "minScale", new Vector3(1f, 1f, 1f));
            Set(binder, "maxScale", new Vector3(3f, 5f, 7f));
            host.SetActive(true);
            return host.transform;
        }

        [Test]
        public void Uniform_UsesTheXRangeOnEveryAxis()
        {
            var variable = Float(5f);
            var target = Create(variable, NumericalScaleBinder.ScaleMode.Uniform);
            Assert.AreEqual(new Vector3(2f, 2f, 2f), target.localScale);

            variable.Value = 10f;
            Assert.AreEqual(new Vector3(3f, 3f, 3f), target.localScale);
        }

        [Test]
        public void PerAxis_InterpolatesEachAxis()
        {
            var target = Create(Float(5f), NumericalScaleBinder.ScaleMode.PerAxis);
            Assert.AreEqual(new Vector3(2f, 3f, 4f), target.localScale);
        }

        [Test]
        public void YOnly_LeavesTheOtherAxesAlone()
        {
            var target = Create(Float(10f), NumericalScaleBinder.ScaleMode.YOnly);
            Assert.AreEqual(new Vector3(1f, 5f, 1f), target.localScale);
        }
    }

    [TestFixture]
    public class SliderBinderTests : BinderTestBase
    {
        private Slider _slider;

        private void Create(ScriptableVariable variable, SliderBinder.BindingMode mode,
            bool useValueMapping = false, bool roundToInt = false)
        {
            var host = InactiveObject();
            _slider = host.AddComponent<Slider>();
            _slider.minValue = 0f;
            _slider.maxValue = 1f;
            var binder = host.AddComponent<SliderBinder>();
            Set(binder, "variable", variable);
            Set(binder, "bindingMode", mode);
            Set(binder, "useValueMapping", useValueMapping);
            Set(binder, "minVariableValue", 0f);
            Set(binder, "maxVariableValue", 100f);
            Set(binder, "roundToInt", roundToInt);
            host.SetActive(true);
        }

        [Test]
        public void TwoWay_SyncsBothDirections()
        {
            var variable = Float(0.25f);
            Create(variable, SliderBinder.BindingMode.TwoWay);
            Assert.AreEqual(0.25f, _slider.value, 0.0001f);

            variable.Value = 0.75f;
            Assert.AreEqual(0.75f, _slider.value, 0.0001f);

            _slider.value = 0.5f;
            Assert.AreEqual(0.5f, variable.Value, 0.0001f);
        }

        [Test]
        public void OneWayToSlider_DoesNotWriteBack()
        {
            var variable = Float(0.25f);
            Create(variable, SliderBinder.BindingMode.OneWayToSlider);

            _slider.value = 0.9f;

            Assert.AreEqual(0.25f, variable.Value, 0.0001f);
        }

        [Test]
        public void OneWayToVariable_DoesNotMoveTheSlider()
        {
            var variable = Float(0.25f);
            Create(variable, SliderBinder.BindingMode.OneWayToVariable);
            Assert.AreEqual(0f, _slider.value, 0.0001f);

            variable.Value = 0.75f;
            Assert.AreEqual(0f, _slider.value, 0.0001f);

            _slider.value = 0.5f;
            Assert.AreEqual(0.5f, variable.Value, 0.0001f);
        }

        [Test]
        public void ValueMapping_ConvertsBetweenTheTwoRanges()
        {
            var variable = Float(50f);
            Create(variable, SliderBinder.BindingMode.TwoWay, useValueMapping: true);
            Assert.AreEqual(0.5f, _slider.value, 0.0001f);

            _slider.value = 0.2f;
            Assert.AreEqual(20f, variable.Value, 0.001f);
        }

        [Test]
        public void RoundToInt_RoundsWhatIsWrittenToTheVariable()
        {
            var variable = Float(0f);
            Create(variable, SliderBinder.BindingMode.TwoWay, useValueMapping: true, roundToInt: true);

            _slider.value = 0.336f;

            Assert.AreEqual(34f, variable.Value, 0.0001f);
        }
    }

    [TestFixture]
    public class NumericalTextBinderTests : BinderTestBase
    {
        private TMP_Text _text;

        private void Create(ScriptableVariable variable, string format, bool displayAsInt = false, float multiplier = 1f)
        {
            var host = InactiveObject();
            _text = host.AddComponent<TextMeshPro>();
            var binder = host.AddComponent<NumericalTextBinder>();
            Set(binder, "variable", variable);
            Set(binder, "format", format);
            Set(binder, "displayAsInt", displayAsInt);
            Set(binder, "multiplier", multiplier);
            host.SetActive(true);
        }

        [Test]
        public void FormatsTheValue_AndFollowsChanges()
        {
            var variable = Float(1.5f);
            Create(variable, "HP: {0:F1}");
            Assert.AreEqual("HP: 1.5", _text.text);

            variable.Value = 2.5f;
            Assert.AreEqual("HP: 2.5", _text.text);
        }

        [Test]
        public void MultiplierAndDisplayAsInt_ShowAPercentage()
        {
            Create(Float(0.426f), "{0}%", displayAsInt: true, multiplier: 100f);
            Assert.AreEqual("43%", _text.text);
        }
    }
}
