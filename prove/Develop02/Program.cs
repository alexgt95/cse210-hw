// Exceeding requirements:
// - Each entry also records a mood rating (1-5), saved to and loaded from the file,
//   so the user can look back and see how they felt on each day.
// - Loading a file that doesn't exist shows a message instead of crashing.

class Program
{
    static void Main(string[] args)
    {
        Journal journal = new Journal();
        PromptGenerator generator = new PromptGenerator();
        FileManager fileManager = new FileManager();

        Console.WriteLine("Welcome to the Journal Program!");

        string choice = "";
        while (choice != "5")
        {
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                Entry entry = new Entry();
                entry._date = DateTime.Now.ToShortDateString();
                entry._promptText = generator.GetRandomPrompt();
                Console.WriteLine(entry._promptText);
                Console.Write("> ");
                entry._entryText = Console.ReadLine();
                Console.Write("How do you feel today (1-5)? ");
                entry._mood = Console.ReadLine();
                journal.AddEntry(entry);
            }
            else if (choice == "2")
            {
                journal.DisplayAll();
            }
            else if (choice == "3")
            {
                Console.Write("What is the filename? ");
                string filename = Console.ReadLine();
                if (File.Exists(filename))
                {
                    journal.SetEntries(fileManager.LoadFromFile(filename));
                }
                else
                {
                    Console.WriteLine("File not found.");
                }
            }
            else if (choice == "4")
            {
                Console.Write("What is the filename? ");
                fileManager.SaveToFile(Console.ReadLine(), journal.GetEntries());
            }
        }
    }
}
