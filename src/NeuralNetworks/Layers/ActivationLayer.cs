
using MathUtils.LinearAlgebra;
using NeuralNetworks.Activations;



namespace NeuralNetworks.Layers;



public class ActivationLayer : ILayer
{
    public int InputSize { get; set; }
    public int OutputSize { get; set; }

    public IVector Input { get; set; }

    public IActivation Activation { get; set; }



    public ActivationLayer(int inputSize, int outputSize, IActivation activation)
    {
        InputSize = inputSize;
        OutputSize = outputSize;

        Input = new Vector(inputSize);

        Activation = activation;
    }



    public IVector Forward(IVector input)
    {
        Input = input;

        return Activation.ActivationFunction(Input);
    }



    public IVector Backward(IVector outputGradient, float learningRate)
    {
        return outputGradient * Activation.ActivationDerivative(Input);
    }
}
