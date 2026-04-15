using System.IO;
using System.Text;

public sealed class FileNameBuilder
{
    private string _controller;
    private string _className;
    private string _methodName;
    private string _suffix;
    private string _extension;

    private FileNameBuilder() { }

    public static FileNameBuilder Create()
        => new FileNameBuilder();

    public FileNameBuilder WithController(string controller)
    {
        _controller = Sanitize(controller);
        return this;
    }

    public FileNameBuilder WithClass(string className)
    {
        _className = Sanitize(className);
        return this;
    }

    public FileNameBuilder WithMethod(string methodName)
    {
        _methodName = Sanitize(methodName);
        return this;
    }

    public FileNameBuilder WithSuffix(string suffix)
    {
        if (!string.IsNullOrWhiteSpace(suffix))
        {
            suffix = suffix.StartsWith("-") ? suffix : "-" + suffix;
        }

        _suffix = Sanitize(suffix);
        return this;
    }

    public FileNameBuilder WithExtension(string extension)
    {
        _extension = extension;
        return this;
    }

    // ✅ Expected.json
    public FileNameBuilder AsExpectedJson()
    {
        _suffix = "-Expected";
        _extension = ".json";
        return this;
    }

    // ✅ Obtained.json
    public FileNameBuilder AsObtainedJson()
    {
        _suffix = "-Obtained";
        _extension = ".json";
        return this;
    }

    // ✅ NOVO: ResponseContent.json
    public FileNameBuilder AsResponseContentJson()
    {
        _suffix = "-ResponseContent";
        _extension = ".json";
        return this;
    }

    // ✅ NOVO: Log.txt
    public FileNameBuilder AsLogTxt()
    {
        _suffix = "-Log";
        _extension = ".txt";
        return this;
    }

    public string Build()
    {
        if (string.IsNullOrWhiteSpace(_controller))
            throw new InvalidDataException("Controller name was not provided.");

        if (string.IsNullOrWhiteSpace(_className))
            throw new InvalidDataException("Class name was not provided.");

        if (string.IsNullOrWhiteSpace(_methodName))
            throw new InvalidDataException("Method name was not provided.");

        string prefix = $"{_controller}.{_className}.{_methodName}";

        string baseName = string.IsNullOrWhiteSpace(_suffix)
            ? prefix
            : $"{prefix}{_suffix}";

        return Path.ChangeExtension(baseName, _extension);
    }

    private string Sanitize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return value;

        var invalid = Path.GetInvalidFileNameChars();
        var builder = new StringBuilder(value.Length);

        foreach (char c in value)
            builder.Append(invalid.Contains(c) ? '_' : c);

        return builder.ToString();
    }
}