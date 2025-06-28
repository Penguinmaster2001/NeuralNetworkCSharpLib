
namespace MathUtils.LinearAlgebra;



public struct Vector : IVector
{
    public int Length { get; }

    public float[] Values { get; set; }



    public float this[int index]
    {
        get => Values[index];
        set => Values[index] = value;
    }



    public Vector(int length, float fill = 0.0f)
    {
        Length = length;

        Values = new float[Length];

        if (fill != 0.0f)
        {
            for (int value = 0; value < length; value++)
            {
                Values[value] = fill;
            }
        }
    }



    public Vector(float[] values)
    {
        Values = values;

        Length = Values.Length;
    }



    public IMatrix Transposed() => new Matrix([Values]);
}
