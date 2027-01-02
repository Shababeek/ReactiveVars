using System.Text.RegularExpressions;

namespace Shababeek.Sequencing.Editors
{
    /// <summary>Steps are stored as "Sequence-3_Name". This reads and writes the part a person sees.</summary>
    public static class StepNames
    {
        private static readonly Regex Stored = new(@"^.+?-\d+_(.*)$");

        /// <summary>The step's own name, without the sequence name and number.</summary>
        public static string Short(Step step)
        {
            var match = Stored.Match(step.name);
            return match.Success ? match.Groups[1].Value : step.name;
        }

        /// <summary>The name a step is stored under.</summary>
        public static string Full(SequenceNode sequence, int number, string shortName) => $"{sequence.name}-{number}_{shortName}";
    }
}
