
using System.Diagnostics;
using MathUtils.LinearAlgebra;
using NeuralNetworks.Activations;



namespace NeuralNetworks.Layers;



public class ActivationLayer : ILayer
{
    public IVector Input { get; set; }

    public IActivation Activation { get; set; }



    public ActivationLayer(IActivation activation)
    {
        Input = new Vector(0);

        Activation = activation;
    }



    public IVector Forward(IVector input)
    {
        Input = input;

        return Activation.ActivationFunction(Input);
    }



    public IVector Backward(IVector outputGradient, float learningRate)
    {
        Debug.Assert(outputGradient.Length == Input.Length, $"Gradient and layer size must match ({outputGradient.Length}, {Input.Length})");

        return outputGradient * Activation.ActivationDerivative(Input);
    }
}
