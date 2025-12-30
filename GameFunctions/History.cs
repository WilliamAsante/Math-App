namespace GameFunctions
{
    public class History
    {
        private static List<string> gameHistory = new List<string>();

        public static void AddHistory(string game, int score)
        {
            gameHistory.Add($"{DateTime.UtcNow} - {game} score = {score}");
        }

        public static void ShowHistory()
        {
            Console.WriteLine("\nHistory: ");
            foreach (string x in gameHistory)
            {
                Console.WriteLine(x);
            }
            Console.WriteLine();
        }
    }
}
