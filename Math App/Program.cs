using GameFunctions;

namespace Math_App
{
    /// <summary>
    /// Console application entry point for the Math App.
    /// Presents a simple menu to run math drills (addition, subtraction, multiplication, division)
    /// and view history. Performs basic input validation and displays a greeting.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Main program loop.
        /// - Displays ASCII title
        /// - Prompts for and validates player name
        /// - Shows menu repeatedly until the user chooses to quit
        /// - Calls into static game functions provided by the GameFunctions namespace
        /// </summary>
        static void Main(string[] args)
        {
            // Capture current UTC date/time for greeting context
            var date = DateTime.UtcNow;

            // Display ASCII art title
            Console.WriteLine(@" __  __      _   _        _             
|  \/  |__ _| |_| |_     /_\  _ __ _ __ 
| |\/| / _` |  _| ' \   / _ \| '_ \ '_ \
|_|  |_\__,_|\__|_||_| /_/ \_\ .__/ .__/
                             |_|  |_|   ");

            // Prompt for the player's name
            Console.WriteLine("Please enter your name:");
            string? name = Console.ReadLine().ToLower();

            // Validate name: must not be null/empty and must not contain digits
            while (string.IsNullOrEmpty(name) || name.Any(char.IsDigit))
            {
                Console.WriteLine("Please enter valid name: ");
                name = Console.ReadLine().ToLower();
            }

            // Greet the player using uppercase name and show current day of week
            Console.WriteLine($"Welcome {name.ToUpper()}, it's {date.DayOfWeek}. Are you ready to do some math drills?");

            string? gameChoice;

            // Main menu loop: continue until player enters 'q' to quit
            do
            {
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine(@"Choose a game from the options below:
    A - Addition
    S - Subtraction
    M - Multiplication
    D - Division
    H - Show History
    Q - Quit");
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine("\nPlease choose a game:");

                // Read choice and normalize to lowercase for comparison
                gameChoice = Console.ReadLine().ToLower();

                // Validate choice:
                // - not null or empty
                // - single character
                // - not a digit
                // - one of allowed letters (a/s/m/d/h/q)
                while (gameChoice.Length > 1 || gameChoice.Any(char.IsDigit) || string.IsNullOrEmpty(gameChoice) || (gameChoice != "a" && gameChoice != "s" && gameChoice != "m" && gameChoice != "d" && gameChoice != "h" && gameChoice != "q"))
                {
                    Console.WriteLine("Please enter a valid choice from the list:");
                    gameChoice = Console.ReadLine().ToLower();
                }

                // Safe to index since validation ensures non-empty string
                char newGameChoice = gameChoice[0];

                // Dispatch to the appropriate game/history function
                switch (newGameChoice)
                {
                    case 'a':
                        // Run addition drill
                        Addition.AdditionFunc();
                        break;
                    case 's':
                        // Run subtraction drill
                        Subtraction.SubtractionFunc();
                        break;
                    case 'm':
                        // Run multiplication drill
                        Multiplication.MultiplicationFunc();
                        break;
                    case 'd':
                        // Run division drill
                        Division.DivisionFunc();
                        break;
                    case 'h':
                        // Show past game history
                        History.ShowHistory();
                        break;
                }
            } while (gameChoice != "q"); // Exit loop when user chooses 'q'

            // Farewell message
            Console.WriteLine("Thanks for playing. See you again playa.");
        }
    }
}
