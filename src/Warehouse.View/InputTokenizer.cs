using System.Text;

namespace Warehouse.View;

public static class InputTokenizer
{
    // Splits on spaces, but keeps quoted text together: name="bed sheet" is one word.
    // Returns false when a quote is not closed.
    public static bool TrySplit(string line, out List<string> words)
    {
        words = [];
        var current = new StringBuilder();
        var inQuotes = false;
        var hasWord = false;

        foreach (var c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                hasWord = true;
            }
            else if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (hasWord)
                {
                    words.Add(current.ToString());
                    current.Clear();
                    hasWord = false;
                }
            }
            else
            {
                current.Append(c);
                hasWord = true;
            }
        }

        if (hasWord)
        {
            words.Add(current.ToString());
        }

        return !inQuotes;
    }
}
