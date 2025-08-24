
using System.Diagnostics;
using MathUtils.LinearAlgebra;
using MathUtils.Statistics;
using NeuralNetworkExamples.Parameters;
using NeuralNetworks;
using NeuralNetworks.Activations;



namespace NeuralNetworkExamples.Examples;



public class XOR : IExample
{
    private static readonly ParameterCollection _parameters = [
        new Parameter<int>("epochs", "e", "Number of epochs to run"),
        new Parameter<float>("learning rate", "r", "Gradient decent step size"),
    ];

    public ParameterCollection Parameters => _parameters;



    public string Name => "XOR";



    public void Run(string[] args)
    {
        if (args.Length != 4)
        {
            Console.WriteLine(args.Length);
            Console.WriteLine(string.Join(", ", args));
            Console.WriteLine(Parameters);
            return;
        }

        int numEpochs = Parameters.GetParameter<int>(args[1], 0);
        float learningRate = Parameters.GetParameter<float>(args[3], 1);

        NeuralNetwork neuralNetwork = new(new TanhActivation(), learningRate, 2, 2, 1);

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


        Stopwatch stopwatch = Stopwatch.StartNew();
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

                Console.WriteLine($"{100.0f * (epoch + 1) / numEpochs:000.00}% done\tError: {error:0.0000000}\tTime: {stopwatch.ElapsedMilliseconds}");
            }
        }
        stopwatch.Stop();


        foreach ((IVector input, IVector expectedOutput) in inputs.Zip(expectedOutputs))
        {
            Console.WriteLine($"input: {input}\texpected output: {expectedOutput}\toutput: {neuralNetwork.Sample(input)}");
        }
    }
}
