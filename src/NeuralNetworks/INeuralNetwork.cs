using MathUtils.LinearAlgebra;



namespace NeuralNetworks;

public interface INeuralNetwork
{
    int InputSize { get; }
    int OutputSize { get; }
    int NumLayers { get; }
    float LearningRate { get; set; }

    IVector Sample(IVector input);
    void Train(IVector input, IVector expectedOutput);
}
