namespace GameFunctions
{
    public class Multiplication
    {
        public static void MultiplicationFunc()
        {
            var random = new Random();
            int firstNumber;
            int secondNumber;
            int result;
            int score = 0;
            string game = "Multiplication";
            for (int i = 1; i <= 5; i++)
            {
                firstNumber = random.Next(1, 11);
                secondNumber = random.Next(1, 11);
                Console.WriteLine($"\n{firstNumber} X {secondNumber} = ?\n");
                string? input = Console.ReadLine();
                bool validInput = int.TryParse(input, out result);
                while (!validInput)
                {
                    Console.WriteLine("Enter valid number:\n");
                    input = Console.ReadLine();
                    validInput = int.TryParse(input, out result);
                }
                if (result == (firstNumber * secondNumber))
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
