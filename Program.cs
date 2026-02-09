using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Task 1");
        Console.Write("Enter A: ");
        int ValueA = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter N: ");
        int ExponentValue = Convert.ToInt32(Console.ReadLine());

        int PowerResult = 1;
        for (int LoopCounter = 0; LoopCounter < ExponentValue; ++LoopCounter) PowerResult *= ValueA;
        Console.WriteLine($"{ValueA}^{ExponentValue} = {PowerResult}");

        Console.WriteLine("\nTask 2");
        Console.Write("Enter x (>=100): ");
        int InputValue = Convert.ToInt32(Console.ReadLine());

        int temporary = InputValue;
        int NumberOfDigits = 0;
        while (temporary > 0) { temporary /= 10; ++NumberOfDigits; }

        int SecondDigit = (InputValue / (int)Math.Pow(10, NumberOfDigits - 2)) % 10;
        int FirstDigit = InputValue / (int)Math.Pow(10, NumberOfDigits - 1);
        int RemainingPart = InputValue % (int)Math.Pow(10, NumberOfDigits - 2);
        int ModifiedNumber = FirstDigit * (int)Math.Pow(10, NumberOfDigits - 2) + RemainingPart;
        int FinalAnswer = ModifiedNumber * 10 + SecondDigit;

        Console.WriteLine($"x = {InputValue}");
        Console.WriteLine($"Result n = {FinalAnswer}");
    }
}