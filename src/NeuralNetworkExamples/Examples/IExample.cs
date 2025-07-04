
using NeuralNetworkExamples.Parameters;



namespace NeuralNetworkExamples.Examples;



public interface IExample
{
    public ParameterCollection Parameters { get; }



    public string Name { get; } 



    public void Run(string[] args);
}
