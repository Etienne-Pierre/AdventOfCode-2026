namespace AdventOfCode_Logic
{
    /// <summary>
    /// Interface representing a challenge.
    /// </summary>
    public interface IChallenge
    {
        /// <summary>
        /// Execute the challenge.
        /// </summary>
        /// <param name="inputFile">Input file of content used by the challenge</param>
        /// <returns>Result of the challenge</returns>
        string Execute(string inputFile);
    }
}
