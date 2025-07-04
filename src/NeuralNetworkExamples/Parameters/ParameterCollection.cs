
using System.Collections;



namespace NeuralNetworkExamples.Parameters;



public class ParameterCollection : ICollection<Parameter>
{
    public int Count => _parameters.Count;
    public bool IsReadOnly => false;


    private readonly List<Parameter> _parameters = [];



    public T GetParameter<T>(string arg, int index) where T : IParsable<T>
        => ((Parameter<T>)_parameters[index]).Parse(arg);



    public void Add<T>(Parameter<T> item) where T : IParsable<T>
    {
        _parameters.Add(item);
    }



    public void Add(Parameter item)
    {
        _parameters.Add(item);
    }



    public void Clear() => _parameters.Clear();



    public bool Contains(Parameter item) => _parameters.Contains(item);



    public void CopyTo(Parameter[] array, int arrayIndex) => _parameters.CopyTo(array, arrayIndex);



    public IEnumerator<Parameter> GetEnumerator() => _parameters.GetEnumerator();



    public bool Remove(Parameter item) => _parameters.Remove(item);



    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();



    public override string ToString()
        => string.Join('\n', _parameters.Select(p => p.ToString()));
}
