namespace AdventOfCode_Logic.Challenges
{
    #region ----- Main logic -----
    /// <summary>
    /// Advent of Code challenge : Day 1.
    /// </summary>
    public abstract class Day01 : IChallenge
    {
        public abstract string Execute(string inputFile);

        /// <summary>
        /// Converts the content of a file into an array of integers.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <returns>Array of int</returns>
        protected int[] ParseFile(string filePath)
        {
            List<int> ints = new List<int>();

            using (StreamReader reader = new StreamReader(filePath))
            {
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (line != null)
                    {
                        if (int.TryParse(line, out int value))
                            ints.Add(value);
                    }
                }
            }

            return ints.ToArray();
        }

        /// <summary>
        /// Find the occurences of integers in an array, orders from most ocurrences to least occurences.
        /// </summary>
        /// <param name="values">Array of int</param>
        /// <returns>Array containing the values ordered by most to least occurences</returns>
        protected int[] FindOccurences(int[] values)
        {
            Dictionary<int, int> occurences = new Dictionary<int, int>();

            // Count the occurences of every value
            for (int i = 0; i < values.Length; i++)
            {
                if (!occurences.ContainsKey(values[i]))
                    occurences[values[i]] = 0;
                occurences[values[i]]++;
            }

            // Order from most to least occurences
            int[] commonValues = occurences
                .OrderByDescending(x => x.Value)
                .Select(x => x.Key)
                .ToArray();

            return commonValues;
        }

        /// <summary>
        /// Multiply every value from an array of integers.
        /// </summary>
        /// <param name="values">Array of int</param>
        /// <returns>Result of the multiplications</returns>
        protected int MultiplyValues(int[] values)
        {
            int result = 0;

            if (values.Length >= 1)
            {
                result = values[0];
                for (int i = 1; i < values.Length; i++)
                {
                    result *= values[i];
                }
            }

            return result;
        }
    }
    #endregion

    #region --- Implementation ---
    /// <summary>
    /// Advent of Code challenge : Day 1 part 1.
    /// </summary>
    public class Day01P1 : Day01
    {
        public override string Execute(string inputFile)
        {
            int[] values = this.ParseFile(inputFile);
            int[] orderedValues = this.FindOccurences(values);
            int[] mostCommonValues = orderedValues.Take(3).ToArray();

            int result = this.MultiplyValues(mostCommonValues);

            string output =
                $"Most common occurences  : {string.Join(", ", mostCommonValues)}\n" +
                $"Multiplication result   : {result}\n";

            return output;
        }
    }

    /// <summary>
    /// Advent of Code challenge : Day 1 part 2.
    /// </summary>
    public class Day01P2 : Day01
    {
        public override string Execute(string inputFile)
        {
            int[] values = this.ParseFile(inputFile);
            int[] orderedValues = this.FindOccurences(values);
            int[] leastCommonValues = orderedValues.TakeLast(3).ToArray();

            int result = this.MultiplyValues(leastCommonValues);

            string output =
                $"Least common occurences : {string.Join(", ", leastCommonValues)}\n" +
                $"Multiplication result   : {result}\n";

            return output;
        }
    }
    #endregion
}
