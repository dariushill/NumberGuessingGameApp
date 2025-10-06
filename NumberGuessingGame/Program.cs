namespace NumberGuessingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Please pick a number between 1 and 100");

            int input = int.Parse(Console.ReadLine());


            Random random = new Random();
            int randomNumber = random.Next(1, 100);

            int count = 0;

            bool isCorrect = input == randomNumber;

            while (!isCorrect)
            {
                if (input < randomNumber)
                {
                    Console.WriteLine("Too low. Please try again: ");
                    input = int.Parse(Console.ReadLine());
                 
                }
                else if(input > randomNumber) 
                {
                    Console.WriteLine("Too high. Please try again: ");
                    input = int.Parse(Console.ReadLine());
                }
                else if (input == randomNumber)
                {
                    isCorrect = true;
                    Console.WriteLine($"Correct, the answer was:  {randomNumber}. Took you {count} trys.");
                }


                count++;
            }



        }
    }
}
