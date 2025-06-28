
using MathUtils.LinearAlgebra;



namespace NeuralNetworks.Layers;



public interface ILayer
{
    public int InputSize { get; set; }
    public int OutputSize { get; set; }

    public IVector Input { get; set; }



    public IVector Forward(IVector input);

    public IVector Backward(IVector outputGradient, float learningRate);
}
