using AdventOfCode_Logic.Challenges;

namespace AdventOfCode_Logic
{
    /// <summary>
    /// Challenge factory.
    /// </summary>
    public class ChallengeFactory
    {
        /// <summary>
        /// Create a challenge based on its code.
        /// </summary>
        /// <param name="challengeCode">Challenge code</param>
        /// <returns>Created challenge, or null if code isn't defined</returns>
        public IChallenge? Create(string challengeCode)
        {
            IChallenge? challenge = null;

            switch (challengeCode)
            {
                case "DAY01-P1": challenge = new Day01P1(); break;
                case "DAY01-P2": challenge = new Day01P2(); break;
                case "DAY02-P1": challenge = new Day02P1(); break;
                case "DAY02-P2": challenge = new Day02P2(); break;
                case "DAY03-P1": challenge = new Day03P1(); break;
                case "DAY03-P2": challenge = new Day03P2(); break;
                case "DAY04-P1": challenge = new Day04P1(); break;
                case "DAY04-P2": challenge = new Day04P2(); break;
            }

            return challenge;
        }
    }
}
