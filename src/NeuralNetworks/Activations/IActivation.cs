
using MathUtils.LinearAlgebra;

namespace NeuralNetworks.Activations;



public interface IActivation
{
    public float ActivationFunction(float input);
    public float ActivationDerivative(float input);



    public virtual IVector ActivationFunction(IVector input)
    {
        float[] vector = new float[input.Length];

        for (int row = 0; row < vector.Length; row++)
        {
            vector[row] = ActivationFunction(input[row]);
        }

        return new Vector(vector);
    }



    public virtual IVector ActivationDerivative(IVector input)
    {
        float[] vector = new float[input.Length];

        for (int row = 0; row < vector.Length; row++)
        {
            vector[row] = ActivationDerivative(input[row]);
        }

        return new Vector(vector);
    }
}
