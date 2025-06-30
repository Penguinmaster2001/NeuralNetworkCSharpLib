
using System.Diagnostics;



namespace MathUtils.LinearAlgebra;



public readonly struct Matrix : IMatrix
{
    public int NumColumns { get; }
    public int NumRows { get; }


    private readonly float[][] _values;



    public float this[int col, int row]
    {
        get
        {
            Debug.Assert(0 <= col && col < NumColumns, $"col: {col}, NumColumns: {NumColumns}");
            Debug.Assert(0 <= row && row < NumRows, $"row: {row}, NumRows: {NumRows}");

            return _values[col][row];
        }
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
        NumColumns = values.Length;
        NumRows = values[0].Length;

        _values = values;
    }



    public Matrix(float[,] values)
    {
        NumColumns = values.GetLength(0);
        NumRows = values.GetLength(1);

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

            // if (fill == 0.0f) break;

            for (int row = 0; row < NumRows; row++)
            {
                this[col, row] = fill;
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



    public IVector Row(int row)
    {
        Debug.Assert(_values is not null);

        float[] vector = new float[NumColumns];

        for (int col = 0; col < NumColumns; col++)
        {
            Debug.Assert(_values[col] is not null, $"Column {col} is null");
            vector[col] = this[col, row];
        }

        return new Vector(vector);
    }
}
