namespace Week_1_Practical
{
    public static class Question5
    {
        public static void question5()
        {
            Console.WriteLine("Please enter a number to check if it is an odd or even number: ");
            int userNumberEO = Convert.ToInt32(Console.ReadLine());

            
            if (userNumberEO % 2 == 0 )
                Console.WriteLine($"The Number: {userNumberEO} is an even number.");
            else
                Console.WriteLine($"The Year: {userNumberEO} is an odd number.");
        }
    }
}