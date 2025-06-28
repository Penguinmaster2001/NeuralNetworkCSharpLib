
using MathUtils.LinearAlgebra;



namespace MathUtils.Statistics;



public static class Averages
{
    public static float Sum(IVector vector) => Sum(vector.Values);



    public static float Sum(float[] values)
    {
        float sum = 0.0f;

        for (int val = 0; val < values.Length; val++)
        {
            sum += values[val];
        }

        return sum;
    }



    public static float Mean(IVector vector) => Mean(vector.Values);



    public static float Mean(float[] values) => Sum(values) / values.Length;
}
