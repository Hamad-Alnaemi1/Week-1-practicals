namespace Week_1_Practical;

public static class Question1
{
    public static void question1()
    {
        Console.WriteLine("Please Enter your name :");
        string EnterName = Console.ReadLine();
        Console.WriteLine("Please enter your age :");
        int EnterAge = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Hello {EnterName} , you will be {EnterAge + 5} 5 years");

    }
}