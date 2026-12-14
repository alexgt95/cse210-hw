// EXCEEDING REQUIREMENTS:
// 1. Leveling system: every 1000 points is a new level. The current level and the points
//    needed for the next level are shown above the menu, with a "LEVEL UP!" message.
// 2. Negative goals: a fourth goal type for bad habits. Recording one subtracts points.
// 3. Loading a file that doesn't exist shows a message instead of crashing.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
