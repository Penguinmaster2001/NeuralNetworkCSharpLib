
namespace MathUtils.LinearAlgebra;



public readonly struct Matrix : IMatrix
{
    public int NumColumns { get; }
    public int NumRows { get; }


    private readonly float[][] _values;



    public float this[int col, int row]
    {
        get => _values[col][row];
        set => _values[col][row] = value;
    }

    public IVector this[int col]
    {
        get => new Vector(_values[col]);
        set
        {
            if (value.Length != NumColumns)
            {
                throw new ArgumentException("Vector length must match number of columns", nameof(value));
            }

            for (int row = 0; row < NumRows; row++)
            {
                _values[col] = value.Values;
            }
        }
    }



    public Matrix(float[][] values)
    {
        NumRows = values.Length;
        NumColumns = values[0].Length;

        _values = values;
    }



    public Matrix(float[,] values)
    {
        NumRows = values.GetLength(0);
        NumColumns = values.GetLength(1);

        _values = new float[NumColumns][];

        for (int col = 0; col < NumColumns; col++)
        {
            _values[col] = new float[NumRows];

            for (int row = 0; row < NumRows; row++)
            {
                this[col, row] = values[col, row];
            }
        }
    }



    public Matrix(int numColumns, int numRows, float fill = 0.0f)
    {
        NumColumns = numColumns;
        NumRows = numRows;

        _values = new float[NumColumns][];

        for (int col = 0; col < NumColumns; col++)
        {
            _values[col] = new float[NumRows];

            if (fill == 0.0f) break;

            for (int row = 0; row < NumRows; row++)
            {
                this[row, col] = fill;
            }

        }
    }



    public IMatrix Transposed()
    {
        float[][] matrix = new float[NumRows][];

        for (int row = 0; row < NumRows; row++)
        {
            matrix[row] = new float[NumColumns];

            for (int col = 0; col < NumColumns; col++)
            {
                matrix[row][col] = _values[col][row];
            }
        }

        return new Matrix(matrix);
    }
}
