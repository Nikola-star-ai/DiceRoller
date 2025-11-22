using System;

namespace DiceRoller
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dice Roller");
            Console.WriteLine("Press ENTER to roll the dice, or type 'exit' to quit.");

            var random = new Random();

            while (true)
            {
                Console.Write("\nYour input: ");
                string input = Console.ReadLine();

                if (input.Trim().ToLower() == "exit")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                int roll = random.Next(1, 7); // 1 to 6 inclusive
                Console.WriteLine($"You rolled: {roll}");
            }
        }
    }
}
