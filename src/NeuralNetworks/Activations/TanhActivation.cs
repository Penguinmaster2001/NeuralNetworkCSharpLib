

using MathUtils.LinearAlgebra;

namespace NeuralNetworks.Activations;



public class TanhActivation : IActivation
{
    public float ActivationFunction(float input) => MathF.Tanh(input);



    public float ActivationDerivative(float input)
    {
        float tanh = MathF.Tanh(input);
        
        return 1.0f - tanh * tanh;
    }
}
