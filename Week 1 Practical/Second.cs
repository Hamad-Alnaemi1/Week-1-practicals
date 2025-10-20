namespace Week_1_Practical;

public static class Question2
{
    public static void question2()
    {
        Console.WriteLine("Please Enter Your Age:");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age < 0 || age > 110)
        {
            Console.WriteLine("Invalid age entered. Please enter a valid age between 0 and 110.");
        }
        else if (age < 13)
        {
            Console.WriteLine("You are a child.");
        }
        else if (age >= 13 && age <= 19)
        {
            Console.WriteLine("You are a teenager.");
        }
        else
        {
            Console.WriteLine("You are an adult.");
        }

    }
}