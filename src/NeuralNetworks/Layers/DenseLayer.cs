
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

        Random random = new();

        float[,] matrix = new float[InputSize, OutputSize];

        for (int col = 0; col < InputSize; col++)
        {
            for (int row = 0; row < OutputSize; row++)
            {
                matrix[col, row] = random.NextSingle();
            }
        }


        Weights = new Matrix(matrix);


        float[] vector = new float[OutputSize];

        for (int col = 0; col < OutputSize; col++)
        {
            vector[col] = random.NextSingle();
        }

        Bias = new Vector(vector);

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
        Debug.Assert(outputGradient.Length == OutputSize, $"Gradient and layer size must match ({outputGradient.Length}, {OutputSize})");

        IMatrix weightsGradient = IVector.Tensor(outputGradient, Input);
        Weights -= learningRate * weightsGradient;
        Bias -= learningRate * outputGradient;

        return Weights.Transposed() * outputGradient;
    }
}
