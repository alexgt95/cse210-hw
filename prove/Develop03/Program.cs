// EXCEEDING REQUIREMENTS:
// 1. Scriptures are loaded from a file (scriptures.txt) into a library, and one is picked at random.
// 2. The user chooses a difficulty, which sets how many words are hidden each time Enter is pressed.
// 3. HideRandomWords only selects words that are not already hidden,
//    so every press of Enter makes visible progress (stretch challenge).

class Program
{
    static void Main(string[] args)
    {
        ScriptureLibrary library = new ScriptureLibrary("scriptures.txt");
        Scripture scripture = library.GetRandomScripture();
        int wordsToHide = ChooseDifficulty();

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.Write("Press enter to continue or type 'quit' to finish: ");
            string input = Console.ReadLine() ?? "";

            if (input.Trim().ToLower() == "quit")
            {
                break;
            }

            scripture.HideRandomWords(wordsToHide);
        }
    }

    private static int ChooseDifficulty()
    {
        Console.WriteLine("Choose a difficulty:");
        Console.WriteLine("1. Easy (hide 2 words at a time)");
        Console.WriteLine("2. Medium (hide 3 words at a time)");
        Console.WriteLine("3. Hard (hide 5 words at a time)");
        Console.Write("> ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            return 2;
        }
        if (choice == "3")
        {
            return 5;
        }
        return 3;
    }
}
