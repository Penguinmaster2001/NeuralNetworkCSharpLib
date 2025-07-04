
namespace NeuralNetworkExamples.Parameters;



public record Parameter(string Name, string ShortName, string Description, Type Type);



public record Parameter<T>(string Name, string ShortName, string Description) : Parameter(Name, ShortName, Description, typeof(T))
    where T : IParsable<T>
{
    public T Parse(string arg)
    {
        if (!T.TryParse(arg, null, out T? result) || result is null)
        {
            throw new ArgumentException($"Unable to parse {arg} into {typeof(T).FullName}");
        }

        return result;
    }


    public override string ToString()
    {
        return $"-{ShortName} --{Name} ({Type.Name})\t\t{Description}";
    }
}
