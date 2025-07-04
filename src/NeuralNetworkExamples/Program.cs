
using NeuralNetworkExamples.Examples;



namespace NeuralNetworkExamples;



public class Program
{
    private static void Main(string[] args)
    {
        Dictionary<string, IExample> exampleNames = new(StringComparer.OrdinalIgnoreCase) {
            {"xor", new XOR()},
        };

        string exampleName = args[0];

        if (!exampleNames.TryGetValue(exampleName, out IExample? example)) return;

        example.Run(args[1..]);
    }
}