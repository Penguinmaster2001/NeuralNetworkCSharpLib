
using System.Diagnostics;



namespace MathUtils.LinearAlgebra;



public interface IVector
{
    int Length { get; }

    float[] Values { get; set; }



    float this[int index] { get; set; }

    public IMatrix Transposed();



    static float Dot(IVector a, IVector b)
    {
        Debug.Assert(a.Length == b.Length, "Vectors must have the same length");

        float dotProd = 0.0f;

        for (int comp = 0; comp < a.Length; comp++)
        {
            dotProd += a[comp] * b[comp];
        }

        return dotProd;
    }



    static IMatrix Tensor(IVector a, IVector b)
    {
        float[][] matrix = new float[b.Length][];

        for (int col = 0; col < b.Length; col++)
        {
            matrix[col] = new float[a.Length];

            for (int row = 0; row < a.Length; row++)
            {
                matrix[col][row] = b[col] * a[row];
            }
        }

        return new Matrix(matrix);
    }



    static IVector operator *(IMatrix matrix, IVector vector)
    {
        Debug.Assert(matrix.NumColumns == vector.Length, "Vector length must match number of matrix columns");

        float[] product = new float[matrix.NumRows];

        for (int row = 0; row < matrix.NumRows; row++)
        {
            product[row] = Dot(matrix.Row(row), vector);
        }

        return new Vector(product);
    }



    static IVector operator *(IVector vector, float scalar) => scalar * vector;



    static IVector operator *(float scalar, IVector vector)
    {
        float[] product = new float[vector.Length];

        for (int row = 0; row < vector.Length; row++)
        {
            product[row] = scalar * vector[row];
        }

        return new Vector(product);
    }



    static IVector operator /(IVector vector, float scalar)
    {
        float[] product = new float[vector.Length];

        for (int row = 0; row < vector.Length; row++)
        {
            product[row] = vector[row] / scalar;
        }

        return new Vector(product);
    }



    static IVector operator +(IVector a, IVector b)
    {
        Debug.Assert(a.Length == b.Length, "Vectors must have the same length");

        float[] product = new float[a.Length];

        for (int row = 0; row < a.Length; row++)
        {
            product[row] = a[row] + b[row];
        }

        return new Vector(product);
    }



    static IVector operator -(IVector a, IVector b)
    {
        Debug.Assert(a.Length == b.Length, "Vectors must have the same length");

        float[] product = new float[a.Length];

        for (int row = 0; row < a.Length; row++)
        {
            product[row] = a[row] - b[row];
        }

        return new Vector(product);
    }



    static IVector operator *(IVector a, IVector b)
    {
        Debug.Assert(a.Length == b.Length, "Vectors must have the same length");

        float[] product = new float[a.Length];

        for (int row = 0; row < a.Length; row++)
        {
            product[row] = a[row] * b[row];
        }

        return new Vector(product);
    }
}
