namespace AdventOfCode_Logic.Challenges
{
    #region ----- Main logic -----
    /// <summary>
    /// Advent of Code challenge : Day 2.
    /// </summary>
    public abstract class Day02 : IChallenge
    {
        /// <summary>
        /// Pattern of the waypoints.
        /// </summary>
        protected const string Pattern = "roygbv";

        public abstract string Execute(string inputFile);

        /// <summary>
        /// Read the robot program stored in the file.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <returns>Robot program</returns>
        protected string ParseFile(string filePath)
        {
            string program = "";

            using (StreamReader reader = new StreamReader(filePath))
            {
                string? line = reader.ReadLine();
                if (line != null)
                    program = line;
            }

            return program;
        }

        /// <summary>
        /// Travel to the next specified waypoint.
        /// </summary>
        /// <param name="waypoint">Next waypoint to reach</param>
        /// <param name="pattern">Waypoints pattern</param>
        /// <param name="currentPosInPattern">Current position in the pattern</param>
        /// <returns>Distance travelled</returns>
        protected int TravelTo(char waypoint, string pattern, int currentPosInPattern)
        {
            int distanceTravelled = 0;
            int position = currentPosInPattern;

            do
            {
                distanceTravelled++;
                position++;
                if (position >= pattern.Length)
                    position = 0;
            } while (pattern[position] != waypoint);

            return distanceTravelled;
        }
    }
    #endregion

    #region --- Implementation ---
    /// <summary>
    /// Advent of Code challenge : Day 2 part 1.
    /// </summary>
    public class Day02P1 : Day02
    {
        public override string Execute(string inputFile)
        {
            string program = this.ParseFile(inputFile);

            int totalDistance = 0;
            int currentPosInPattern = 0;

            foreach (char waypoint in program)
            {
                int distanceTravelled = this.TravelTo(waypoint, Pattern, currentPosInPattern);
                totalDistance += distanceTravelled;
                currentPosInPattern = (currentPosInPattern + distanceTravelled) % Pattern.Length;
            }

            string output = $"Total distance travelled : {totalDistance}";

            return output;
        }
    }

    /// <summary>
    /// Advent of Code challenge : Day 2 part 2.
    /// </summary>
    public class Day02P2 : Day02
    {
        public override string Execute(string inputFile)
        {
            string program = this.ParseFile(inputFile);
            program = this.RearrangeProgram(program, Pattern);

            int totalDistance = 0;
            int currentPosInPattern = 0;

            foreach (char waypoint in program)
            {
                int distanceTravelled = this.TravelTo(waypoint, Pattern, currentPosInPattern);
                totalDistance += distanceTravelled;
                currentPosInPattern = (currentPosInPattern + distanceTravelled) % Pattern.Length;
            }

            string output = $"Total distance travelled : {totalDistance}";

            return output;
        }

        private string RearrangeProgram(string program, string pattern)
        {
            // Rearrange the pattern into the optimal order to maximize travel distance
            char firstWaypoint = pattern[0];
            char[] remainingWaypoints = pattern[1..pattern.Length].ToCharArray();
            Array.Reverse(remainingWaypoints);
            string rearrangedPattern = firstWaypoint + new string(remainingWaypoints);

            // Rearrange the program based on the rearranged pattern
            string rearrangedProgram = "";

            foreach (char waypoint in rearrangedPattern)
            {
                int waypointCount = program.Count(x => x == waypoint);
                string programPart = new string(waypoint, waypointCount);
                rearrangedProgram += programPart;
            }

            return rearrangedProgram;
        }
    }
    #endregion
}
