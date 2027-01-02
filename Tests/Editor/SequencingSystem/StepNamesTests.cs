using NUnit.Framework;
using Shababeek.Sequencing.Editors;
using UnityEngine;

namespace Shababeek.Sequencing.Tests
{
    public class StepNamesTests
    {
        [TestCase("Boiler-0_Open", "Open")]
        [TestCase("Day_1-12_Open the door", "Open the door")]
        [TestCase("Boiler-0_Open-2_again", "Open-2_again")]
        [TestCase("Just a name", "Just a name")]
        public void Short_drops_only_the_prefix(string stored, string expected)
        {
            var step = ScriptableObject.CreateInstance<Step>();
            step.name = stored;
            Assert.AreEqual(expected, StepNames.Short(step));
            Object.DestroyImmediate(step);
        }
    }
}
