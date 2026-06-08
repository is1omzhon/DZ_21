namespace Models.MathUtilities;

public static class MathUtilities
{

    public static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    public static bool IsOdd(int number)
    {
        return number % 2 != 0;
    }

    public static void FactorialNum(int number)
    {
        int result = 1;
        for (int i = 1; i <= number; i++)
        {
            result *= i;
        }
        Console.WriteLine($"{number} ning factoriali: {result}");
    }

    public static double Power(int number, int exponent)
    {
        return Math.Pow(number, exponent);
    }


}