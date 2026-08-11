
using MathUtils.LinearAlgebra;



namespace MathUtils.Statistics;



public static class ErrorCalculations
{
    public static float MeanSquaredError(IVector actual, IVector predicted)
    {
        float[] difference = (actual - predicted).Values;

        for (int i = 0; i < difference.Length; i++)
        {
            difference[i] = difference[i] * difference[i];
        }

        return Averages.Mean(difference);
    }



    public static IVector MeanSquaredErrorDerivative(IVector actual, IVector predicted)
        => (actual - predicted) * (2.0f / actual.Length);
}
