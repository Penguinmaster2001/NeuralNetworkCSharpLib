
using MathUtils.LinearAlgebra;
using MathUtils.Statistics;
using NeuralNetworks;
using NeuralNetworks.Activations;



namespace NeuralNetworkExamples;



public class Program
{
    private static void Main(string[] args)
    {
        int numEpochs = 1_000_000;

        NeuralNetwork neuralNetwork = new(new TanhActivation(), 0.1f, 2, 3, 2, 1);

        IVector[] inputs = [
            new Vector([0, 0]),
            new Vector([0, 1]),
            new Vector([1, 0]),
            new Vector([1, 1]),
        ];

        IVector[] expectedOutputs = [
            new Vector([0]),
            new Vector([1]),
            new Vector([1]),
            new Vector([0]),
        ];


        for (int epoch = 0; epoch < numEpochs; epoch++)
        {
            foreach ((IVector input, IVector expectedOutput) in inputs.Zip(expectedOutputs))
            {
                neuralNetwork.Train(input, expectedOutput);
            }

            if (epoch % 10_000 == 0)
            {
                float error = 0.0f;

                foreach ((IVector input, IVector expectedOutput) in inputs.Zip(expectedOutputs))
                {
                    IVector output = neuralNetwork.Sample(input);

                    error += ErrorCalculations.MeanSquaredError(output, expectedOutput);

                }

                error /= inputs.Length;

                Console.WriteLine($"{100.0f * (epoch + 1) / numEpochs:000.00}% done\tError: {error}");
            }
        }


        foreach ((IVector input, IVector expectedOutput) in inputs.Zip(expectedOutputs))
        {
            Console.WriteLine($"input: {input}\texpected output: {expectedOutput}\toutput: {neuralNetwork.Sample(input)}");
        }
    }
}