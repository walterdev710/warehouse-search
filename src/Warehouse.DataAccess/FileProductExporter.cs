using Warehouse.Domain;

namespace Warehouse.DataAccess;

public class FileProductExporter : IProductExporter
{
    public string Export(string path, IReadOnlyList<Product> products)
    {
        try
        {
            // CreateNew never overwrites, so an export cannot destroy the inventory file.
            using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            using var writer = new StreamWriter(stream);
            foreach (var product in products)
            {
                writer.WriteLine(ProductLineFormat.Format(product));
            }

            return stream.Name;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            var reason = File.Exists(path) ? "the file already exists" : ex.Message;
            throw new DataAccessException($"Cannot write '{path}': {reason}", ex);
        }
    }
}
