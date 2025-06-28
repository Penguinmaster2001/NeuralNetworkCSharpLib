
using MathUtils.LinearAlgebra;



namespace MathUtils.Statistics;



public static class ErrorCalculations
{
    public static float MeanSquaredError(IVector input, IVector predicted)
    {
        float[] difference = (input - predicted).Values;

        for (int i = 0; i < difference.Length; i++)
        {
            difference[i] = difference[i] * difference[i];
        }

        return Averages.Mean(difference);
    }


    public static IVector MeanSquaredErrorDerivative(IVector input, IVector predicted)
        => (input - predicted) * (2.0f / input.Length);
}
