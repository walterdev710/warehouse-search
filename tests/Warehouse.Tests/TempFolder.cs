namespace Warehouse.Tests;

// Each file test works in its own temporary folder, which is deleted afterwards.
public sealed class TempFolder : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("warehouse-tests-");

    public string PathTo(string name) => Path.Combine(_folder.FullName, name);

    public string Write(string name, params string[] lines)
    {
        var path = PathTo(name);
        File.WriteAllLines(path, lines);
        return path;
    }

    public void Dispose() => _folder.Delete(recursive: true);
}
