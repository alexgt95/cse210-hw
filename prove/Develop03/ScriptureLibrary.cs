using System.IO;

public class ScriptureLibrary
{
    private List<Scripture> _scriptures = new List<Scripture>();
    private Random _random = new Random();

    public ScriptureLibrary(string filename)
    {
        LoadFromFile(filename);
    }

    private void LoadFromFile(string filename)
    {
        foreach (string line in File.ReadAllLines(filename))
        {
            if (line.Trim() == "")
            {
                continue;
            }

            string[] parts = line.Split('|', 5);
            string book = parts[0];
            int chapter = int.Parse(parts[1]);
            int verse = int.Parse(parts[2]);
            string text = parts[4];

            Reference reference;
            if (parts[3] == "")
            {
                reference = new Reference(book, chapter, verse);
            }
            else
            {
                reference = new Reference(book, chapter, verse, int.Parse(parts[3]));
            }

            _scriptures.Add(new Scripture(reference, text));
        }
    }

    public Scripture GetRandomScripture()
    {
        return _scriptures[_random.Next(_scriptures.Count)];
    }
}
