namespace GameFunctions
{
    public class Division
    {
        public static void DivisionFunc()
        {
            var random = new Random();
            int firstNumber;
            int secondNumber;
            double result;
            int score = 0;
            string game = "Division";
            for (int i = 1; i <= 5; i++)
            {
                firstNumber = random.Next(1, 11);
                secondNumber = random.Next(1, 11);
                Console.WriteLine($"\n{firstNumber} / {secondNumber} = ?\n");
                double divide = (double)firstNumber / secondNumber;
                string? input = Console.ReadLine();
                bool validInput = double.TryParse(input, out result);
                while (!validInput)
                {
                    Console.WriteLine("Enter valid number:\n");
                    input = Console.ReadLine();
                    validInput = double.TryParse(input, out result);
                }
                if (Math.Round(divide, 2) == result)
                {
                    Console.WriteLine("\nYou are correct!");
                    score++;
                }
                else
                {
                    Console.WriteLine("\nYou are wrong.");
                }
            }
            if (score == 5)
            {
                Console.WriteLine($"\nYou scored {score}/5. Congratulations!!!\n");
            }
            else
            {
                Console.WriteLine($"\nYou scored {score}/5\n");
            }
            History.AddHistory(game, score);
            return;
        }
    }
}
