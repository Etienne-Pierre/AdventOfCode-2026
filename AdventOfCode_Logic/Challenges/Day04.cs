using System.Text;

namespace AdventOfCode_Logic.Challenges
{
    #region ----- Main logic -----
    /// <summary>
    /// Advent of Code challenge : Day 4.
    /// </summary>
    public abstract class Day04 : IChallenge
    {
        /// <summary>
        /// Available colors.
        /// </summary>
        protected const string Colors = "roygbv";

        /// <summary>
        /// Character representing a missing part in a barcode.
        /// </summary>
        protected const char MissingPart = '?';

        public abstract string Execute(string inputFile);

        /// <summary>
        /// Read the barcodes stored in the file.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <returns>Array of barcodes</returns>
        protected string[] ParseFile(string filePath)
        {
            List<string> barcodes = new List<string>();

            using (StreamReader reader = new StreamReader(filePath))
            {
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (line != null)
                    {
                        barcodes.Add(line);
                    }
                }
            }

            return barcodes.ToArray();
        }

        /// <summary>
        /// Get the required instructions for all the barcodes
        /// </summary>
        /// <param name="barcodes">Array of barcodes</param>
        /// <returns>Array of instructions</returns>
        protected string[] GetRequiredInstructions(string[] barcodes)
        {
            List<string> instructions = new List<string>();

            foreach (string bc in barcodes)
            {
                instructions.Add(this.GetInstructionsForBarcode(bc));
            }

            return instructions.ToArray();
        }

        /// <summary>
        /// Get the instructions for a single barcode
        /// </summary>
        /// <param name="barcode">Barcode</param>
        /// <returns>Instructions for the barcode</returns>
        private string GetInstructionsForBarcode(string barcode)
        {
            StringBuilder instructions = new StringBuilder("");

            for (int size = 1; size <= barcode.Length; size++)
            {
                bool sizePossible = true;
                instructions = new StringBuilder(
                    string.Concat(Enumerable.Repeat(MissingPart, size))
                    );

                string[] barcodeChunks = barcode
                    .Chunk(size)
                    .Select(c => new string(c))
                    .ToArray();

                foreach (string chunk in barcodeChunks)
                {
                    sizePossible = TryApplying(instructions, chunk);
                    if (!sizePossible)
                        break;
                }

                if (sizePossible)
                    break;
            }

            return instructions.ToString();
        }

        /// <summary>
        /// Try to apply the content of the barcode chunk to the missing parts of the instructions.
        /// </summary>
        /// <param name="instructions">Instructions</param>
        /// <param name="barcodeChunk">Chunk of a barcode</param>
        /// <returns>True if the chunk can be applied to the instruction, False otherwise</returns>
        private bool TryApplying(StringBuilder instructions, string barcodeChunk)
        {
            bool canBeApplied = true;

            // Clone instructions to not override them
            StringBuilder testInstructions = new StringBuilder(instructions.ToString());

            for (int i = 0; i < testInstructions.Length; i++)
            {
                if (!(i >= barcodeChunk.Length) && testInstructions[i] != barcodeChunk[i])
                {
                    if (testInstructions[i] == MissingPart && barcodeChunk[i] != MissingPart)
                        testInstructions[i] = barcodeChunk[i];

                    else if (testInstructions[i] != MissingPart && barcodeChunk[i] != MissingPart)
                        canBeApplied = false;
                }

                if (!canBeApplied)
                    break;
            }

            if (canBeApplied)
            {
                // Apply to instructions
                for (int i = 0; i < testInstructions.Length; i++)
                    instructions[i] = testInstructions[i];
            }

            return canBeApplied;
        }

        /// <summary>
        /// Count all the individuals instructions in the array of instructions.
        /// </summary>
        /// <param name="instructions">Array of instructions</param>
        /// <returns>Amount of instructions</returns>
        protected int CountInstructions(string[] instructions)
        {
            int instructionsCount = 0;

            foreach (string barcodeInstructions in instructions)
            {
                instructionsCount += barcodeInstructions.Length;
            }

            return instructionsCount;
        }
    }
    #endregion

    #region --- Implementation ---
    /// <summary>
    /// Advent of Code challenge : Day 4 part 1.
    /// </summary>
    public class Day04P1 : Day04
    {
        public override string Execute(string inputFile)
        {
            string[] barcodes = this.ParseFile(inputFile);
            string[] requiredInstructions = this.GetRequiredInstructions(barcodes);
            int instructionsCount = this.CountInstructions(requiredInstructions);

            string output = $"Total number of required instructions : {instructionsCount}";

            return output;
        }
    }

    /// <summary>
    /// Advent of Code challenge : Day 4 part 2.
    /// </summary>
    public class Day04P2 : Day04
    {
        public override string Execute(string inputFile)
        {
            string[] barcodes = this.ParseFile(inputFile);
            string[] singleBarcode = [string.Join("", barcodes)];
            string[] requiredInstructions = this.GetRequiredInstructions(singleBarcode);
            int instructionsCount = this.CountInstructions(requiredInstructions);

            string output = $"Fewest number of instructions for the single giant barcode : {instructionsCount}";

            return output;
        }
    }
    #endregion
}
