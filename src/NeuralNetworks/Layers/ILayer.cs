
using MathUtils.LinearAlgebra;



namespace NeuralNetworks.Layers;



public interface ILayer
{
    public IVector Input { get; set; }



    public IVector Forward(IVector input);

    public IVector Backward(IVector outputGradient, float learningRate);
}
