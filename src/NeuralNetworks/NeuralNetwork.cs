
using System.Diagnostics;
using MathUtils.LinearAlgebra;
using MathUtils.Statistics;
using NeuralNetworks.Activations;
using NeuralNetworks.Layers;



namespace NeuralNetworks;

public class NeuralNetwork : INeuralNetwork
{
    public int InputSize { get; private set; }
    public int OutputSize { get; private set; }

    private readonly ILayer[] _layers;
    public int NumLayers => _layers.Length;

    public float LearningRate { get; set; }



    public NeuralNetwork(IActivation activation, float learningRate, params IList<int> layers)
    {
        InputSize = layers[0];
        OutputSize = layers[^1];

        LearningRate = learningRate;

        _layers = new ILayer[2 * (layers.Count - 1)];

        for (int layer = 0; layer < layers.Count - 1; layer++)
        {
            _layers[2 * layer] = new DenseLayer(layers[layer], layers[layer + 1]);
            _layers[2 * layer + 1] = new ActivationLayer(activation);
        }
    }



    public IVector Sample(IVector input)
    {
        Debug.Assert(input.Length == InputSize);

        IVector output = input;

        for (int layer = 0; layer < NumLayers; layer++)
        {
            output = _layers[layer].Forward(output);
        }

        return output;
    }



    public void Train(IVector input, IVector expectedOutput)
    {
        Debug.Assert(input.Length == InputSize);
        Debug.Assert(expectedOutput.Length == OutputSize);

        IVector output = Sample(input);

        IVector gradient = ErrorCalculations.MeanSquaredErrorDerivative(output, expectedOutput);

        for (int layer = NumLayers - 1; layer >= 0; layer--)
        {
            gradient = _layers[layer].Backward(gradient, LearningRate);
        }
    }
}
