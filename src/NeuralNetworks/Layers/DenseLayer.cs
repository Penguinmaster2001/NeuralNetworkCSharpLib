
using System.Diagnostics;
using MathUtils.LinearAlgebra;



namespace NeuralNetworks.Layers;



public class DenseLayer : ILayer
{
    public int InputSize { get; set; }
    public int OutputSize { get; set; }

    public IMatrix Weights { get; set; }
    public IVector Bias { get; set; }

    public IVector Input { get; set; }



    public DenseLayer(int inputSize, int outputSize)
    {
        InputSize = inputSize;
        OutputSize = outputSize;

        Weights = new Matrix(outputSize, inputSize);
        Bias = new Vector(inputSize);

        Input = new Vector(InputSize);
    }



    public IVector Forward(IVector input)
    {
        Debug.Assert(input.Length == InputSize, "Input and layer size must match");

        Input = input;
        return (Weights * Input) + Bias;
    }



    public IVector Backward(IVector outputGradient, float learningRate)
    {
        IMatrix weightsGradient = IVector.Tensor(outputGradient, Input);
        Weights -= learningRate * weightsGradient;
        Bias -= learningRate * outputGradient;

        return Weights.Transposed() * outputGradient;
    }
}
