//Task: Write a program that checks if a given year is a leap year. A year is a leap year if:

//It is divisible by 4 e.g.the result of a modulus operation is 0
//But not divisible by 100
//Or alternatively it is also divisible by 400
//Use if-else statements to implement the leap year logic.
//Ensure the program handles negative year inputs appropriately.
//Provide feedback to the user that is easy to understand.

//Test your code with -5, 2023 and 2024.
//you’ll need to use the modulus operator. In C# this is the % command.
//Modulus returns the remainder of a division operation between two numbers.
//For example, 7 % 3 would return 1 because when 7 is divided by 3, the remainder is 1.

namespace Week_1_Practical
{
    public static class Question4
    {
        public static void question4()
        {
            Console.WriteLine("Please enter a year to check if it is a leap year: ");
            int userYear = Convert.ToInt32(Console.ReadLine());

            if (userYear <= 0)
                Console.WriteLine($"The Year: {userYear} is invalid, please enter a valid year.");
            else if (userYear % 4 == 0 && userYear % 100 != 0 || userYear % 400 == 0)
                Console.WriteLine($"The Year: {userYear} is a Leap Year.");
            else
                Console.WriteLine($"The Year: {userYear} is not a Leap Year.");
        }
    }
}