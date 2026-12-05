namespace AdventOfCode_Logic.Challenges
{
    #region ----- Main logic -----
    /// <summary>
    /// Advent of Code challenge : Day 3.
    /// </summary>
    public abstract class Day03 : IChallenge
    {
        /// <summary>
        /// Character representing a tree.
        /// </summary>
        protected const char Tree = '#';

        public abstract string Execute(string inputFile);

        /// <summary>
        /// Read the square map stored in the file.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <returns>Map</returns>
        protected char[,] ParseFile(string filePath)
        {
            char[,] map = new char[0, 0];
            bool isMapCorrectlySized = false;

            using (StreamReader reader = new StreamReader(filePath))
            {
                int currentLine = -1;
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    currentLine++;

                    if (line != null)
                    {
                        // Resize the map correctly
                        if (!isMapCorrectlySized)
                        {
                            map = new char[line.Length, line.Length];
                            isMapCorrectlySized = true;
                        }

                        // Add current line to map
                        for (int i = 0; i < line.Length; i++)
                        {
                            map[i, currentLine] = line[i];
                        }
                    }
                }
            }

            return map;
        }

        /// <summary>
        /// Count all the squares where each corner is a tree in the map.
        /// </summary>
        /// <param name="map">Map</param>
        /// <returns>Amount of squares found</returns>
        protected int CountSquares(char[,] map)
        {
            int squaresCount = 0;

            for (int y = 0; y < map.GetLength(1) - 1; y++)
            {
                for (int x = 0; x < map.GetLength(0) - 1; x++)
                {
                    if (map[x, y] == Tree)
                    {
                        squaresCount += this.CountSquaresStartingFromPoint(map, x, y);
                    }
                }
            }

            return squaresCount;
        }

        /// <summary>
        /// Count all the squares where each corner is a tree in the map.
        /// </summary>
        /// <param name="map">Map</param>
        /// <param name="x">Left position of starting point</param>
        /// <param name="y">Top position of starting point</param>
        /// <returns>Amount of squares found</returns>
        protected virtual int CountSquaresStartingFromPoint(char[,] map, int x, int y)
        {
            int squaresCount = 0;
            int maxPossibleSize = Math.Min(map.GetLength(0) - x, map.GetLength(1) - y);

            // Starting from size == 1, as a square must be at least 2x2
            for (int size = 1; size < maxPossibleSize; size++)
            {
                // Check bottom right corner
                if (map[x + size, y + size] == Tree)
                {
                    // Check bottom left and top right corners
                    if (map[x, y + size] == Tree && map[x + size, y] == Tree)
                    {
                        squaresCount++;
                    }
                }
            }

            return squaresCount;
        }
    }
    #endregion

    #region --- Implementation ---
    /// <summary>
    /// Advent of Code challenge : Day 3 part 1.
    /// </summary>
    public class Day03P1 : Day03
    {
        public override string Execute(string inputFile)
        {
            char[,] map = this.ParseFile(inputFile);
            int squaresCount = this.CountSquares(map);

            string output = $"Squares found : {squaresCount}";

            return output;
        }
    }

    /// <summary>
    /// Advent of Code challenge : Day 3 part 2.
    /// </summary>
    public class Day03P2 : Day03
    {
        public override string Execute(string inputFile)
        {
            char[,] map = this.ParseFile(inputFile);
            int squaresCount = this.CountSquares(map);

            string output = $"Squares found : {squaresCount}";

            return output;
        }

        /// <summary>
        /// Count all the squares where each corner is a tree in the map. Can find rotated squares.
        /// </summary>
        /// <param name="map">Map</param>
        /// <param name="x">Left position of starting point</param>
        /// <param name="y">Top position of starting point</param>
        /// <returns>Amount of squares found</returns>
        protected override int CountSquaresStartingFromPoint(char[,] map, int x, int y)
        {
            int squaresCount = 0;
            int maxPossibleSize = Math.Min(map.GetLength(0), map.GetLength(1));

            for (int size = 1; size < maxPossibleSize; size++)
            {
                // Check each possible rotation, depending on the size
                for (int i = 0; i < size; i++)
                {
                    try
                    {
                        /// Explanation :
                        ///     size - i
                        ///       ←---→
                        /// . . # . . . ↑
                        /// . . . . . . ↓ i
                        /// . . . . . #
                        /// # . . . . .
                        /// . . . . . .
                        /// . . . # . .

                        // Try getting the 3 other corners
                        char corner1 = map[x + size - i, y + i];
                        char corner2 = map[x + size - 2 * i, y + size];
                        char corner3 = map[x - i, y + size - i];

                        if (corner1 == Tree && corner2 == Tree && corner3 == Tree)
                        {
                            squaresCount++;
                        }
                    }
                    catch (IndexOutOfRangeException)
                    {
                        continue;
                    }
                }
            }

            return squaresCount;
        }
    }
    #endregion
}
