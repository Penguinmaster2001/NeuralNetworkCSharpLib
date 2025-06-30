
using MathUtils.LinearAlgebra;
using MathUtils.Statistics;
using NeuralNetworks.Activations;
using NeuralNetworks.Layers;



namespace NeuralNetworkExamples;



public class Program
{
    private static void Main(string[] args)
    {
        int numEpochs = 100_000;
        float learningRate = 0.01f;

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

        ILayer[] layers = [
            new DenseLayer(2, 3),
            new ActivationLayer(new TanhActivation()),
            new DenseLayer(3, 1),
            new ActivationLayer(new TanhActivation()),
        ];


        for (int epoch = 0; epoch < numEpochs; epoch++)
        {
            float error = 0.0f;

            foreach ((IVector input, IVector expectedOutput) in inputs.Zip(expectedOutputs))
            {
                IVector output = input;
                foreach (ILayer layer in layers)
                {
                    output = layer.Forward(output);
                }

                error += ErrorCalculations.MeanSquaredError(output,expectedOutput);

                IVector gradient = ErrorCalculations.MeanSquaredErrorDerivative(output,expectedOutput);

                foreach (ILayer layer in layers.Reverse())
                {
                    gradient = layer.Backward(gradient, learningRate);
                }
            }

            error /= inputs.Length;

            if (epoch % 1000 == 0)
            {
                Console.WriteLine($"{100.0f * (epoch + 1) / numEpochs:000.00}% done\tError: {error}");
            }
        }


        foreach ((IVector input, IVector expectedOutput) in inputs.Zip(expectedOutputs))
        {
            IVector output = input;
            foreach (ILayer layer in layers)
            {
                output = layer.Forward(output);
            }

            Console.WriteLine($"input: {input}\texpected output: {expectedOutput}\toutput: {output}");
        }
    }
}