[System.AttributeUsage(System.AttributeTargets.Class)]
public class ScriptableSingletonPathAttribute : System.Attribute
{
    public string Path { get; }
    public ScriptableSingletonPathAttribute(string path) => Path = path;
}