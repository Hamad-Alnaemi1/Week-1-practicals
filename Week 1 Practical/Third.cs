//*Using if-else statements, write a C# program that reads an integer input from the user and determines if the number is positive, negative, or zero.

//Instructions:

//Prompt the user to enter an integer.
//Use an if-else statement to check if the number is positive, negative, or zero.
//Print the appropriate message based on the condition.
//*

namespace Week_1_Practical
{
    public static class Question3
    {
        public static void question3()
        {
            Console.WriteLine("Please enter a number to check if it is a postive or negative one: ");
            int userNumber = Convert.ToInt32(Console.ReadLine());

            if (userNumber == 0)
                Console.WriteLine($"The Number: {userNumber} is neither a negative nor positive number. ");
            else if (userNumber < 0)
                Console.WriteLine($"The Number: {userNumber} is a negative number. ");
            else if (userNumber > 0)
                Console.WriteLine($"The Number: {userNumber} is a postive number. ");
        }
    }
}