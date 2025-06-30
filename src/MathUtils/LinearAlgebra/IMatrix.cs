
using System.Diagnostics;

namespace MathUtils.LinearAlgebra;



public interface IMatrix
{
    int NumRows { get; }
    int NumColumns { get; }



    float this[int col, int row] { get; set; }

    IVector this[int col] { get; set; }
    IVector Row(int row);

    public IMatrix Transposed();



    public static IMatrix operator *(float scalar, IMatrix matrix)
    {
        float[][] scaledMatrix = new float[matrix.NumColumns][];

        for (int col = 0; col < matrix.NumColumns; col++)
        {
            scaledMatrix[col] = new float[matrix.NumRows];

            for (int row = 0; row < matrix.NumRows; row++)
            {
                scaledMatrix[col][row] = scalar * matrix[col, row];
            }
        }

        return new Matrix(scaledMatrix);
    }



    public static IMatrix operator +(IMatrix a, IMatrix b)
    {
        Debug.Assert(a.NumColumns == b.NumColumns && a.NumRows == b.NumRows, "Matrices must be the same size");

        float[][] matrix = new float[a.NumColumns][];

        for (int col = 0; col < a.NumColumns; col++)
        {
            matrix[col] = new float[a.NumRows];

            for (int row = 0; row < a.NumRows; row++)
            {
                matrix[col][row] = a[col, row] + b[col, row];
            }
        }

        return new Matrix(matrix);
    }



    public static IMatrix operator -(IMatrix a, IMatrix b)
    {
        Debug.Assert(a.NumColumns == b.NumColumns && a.NumRows == b.NumRows, "Matrices must be the same size");

        float[][] matrix = new float[a.NumColumns][];

        for (int col = 0; col < a.NumColumns; col++)
        {
            matrix[col] = new float[a.NumRows];

            for (int row = 0; row < a.NumRows; row++)
            {
                matrix[col][row] = a[col, row] - b[col, row];
            }
        }

        return new Matrix(matrix);
    }
}
