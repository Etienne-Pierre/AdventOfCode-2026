using AdventOfCode_Logic;

// Ask the challenge's code
Console.WriteLine("Input a challenge code (Ex: \"DAY01-P1\" or \"DAY01-P2\") :");
string? challengeCode = Console.ReadLine();

if (string.IsNullOrWhiteSpace(challengeCode))
{
    Console.WriteLine("Please input a challenge code.");
    return;
}

// Try to create the challenge
ChallengeFactory factory = new ChallengeFactory();
IChallenge? challenge = factory.Create(challengeCode);

if (challenge == null)
{
    Console.WriteLine("There is no challenge with this code.");
    return;
}

// Choose a file for the challenge
Console.WriteLine("\nChoose a file to use for this challenge (Ex: \"Resources/day01_input.txt\") :");
string? inputFile = Console.ReadLine();

if (string.IsNullOrWhiteSpace(inputFile))
{
    Console.WriteLine("Please input a file to use for the challenge.");
    return;
}

// Execute the challenge
try
{
    string result = challenge.Execute(inputFile);
    Console.WriteLine("\n--- Challenge result ---");
    Console.WriteLine(result);
}
catch (Exception ex)
{
    Console.WriteLine("Error during the challenge execution.");
    Console.WriteLine($"Error message : {ex.Message}");
}