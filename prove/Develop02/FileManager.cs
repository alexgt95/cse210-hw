using System.IO;

class FileManager
{
    private const string Separator = "~|~";

    public void SaveToFile(string filename, List<Entry> entries)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Entry e in entries)
            {
                outputFile.WriteLine($"{e._date}{Separator}{e._promptText}{Separator}{e._entryText}{Separator}{e._mood}");
            }
        }
    }

    public List<Entry> LoadFromFile(string filename)
    {
        List<Entry> entries = new List<Entry>();

        foreach (string line in File.ReadAllLines(filename))
        {
            string[] parts = line.Split(Separator);
            Entry newEntry = new Entry();
            newEntry._date = parts[0];
            newEntry._promptText = parts[1];
            newEntry._entryText = parts[2];
            newEntry._mood = parts.Length > 3 ? parts[3] : "?";
            entries.Add(newEntry);
        }

        return entries;
    }
}
