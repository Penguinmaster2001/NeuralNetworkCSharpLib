
namespace MathUtils.LinearAlgebra;



public interface IMatrix
{
    int NumRows { get; }
    int NumColumns { get; }



    float this[int row, int col] { get; set; }


    IVector this[int row] { get; set; }
}
