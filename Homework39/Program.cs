using System;
using System.Linq;

public static class IntExtensions
{
    public static bool IsFibonacci(this int number)
    {
        if (number < 0) return false;

        return IsPerfectSquare(5 * number * number + 4) ||
               IsPerfectSquare(5 * number * number - 4);
    }

    private static bool IsPerfectSquare(int x)
    {
        int s = (int)Math.Sqrt(x);
        return s * s == x;
    }
}

public static class StringExtensions
{
    public static int WordCount(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return 0;

        return str.Split(new[] { ' ', '\t', '\n' },
            StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static int LastWordLength(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return 0;

        var words = str.Split(new[] { ' ', '\t', '\n' },
            StringSplitOptions.RemoveEmptyEntries);

        return words.Length == 0 ? 0 : words[^1].Length;
    }
}

public static class ArrayExtensions
{
    public static int[] Filter(this int[] array, Func<int, bool> predicate)
    {
        return array.Where(predicate).ToArray();
    }

    public static int[] GetEven(this int[] array)
    {
        return array.Filter(x => x % 2 == 0);
    }

    public static int[] GetOdd(this int[] array)
    {
        return array.Filter(x => x % 2 != 0);
    }

    public static int[] GetPrimes(this int[] array)
    {
        return array.Filter(IsPrime);
    }

    public static int[] GetFibonacci(this int[] array)
    {
        return array.Filter(x => x.IsFibonacci());
    }

    private static bool IsPrime(int number)
    {
        if (number < 2) return false;

        for (int i = 2; i <= Math.Sqrt(number); i++)
            if (number % i == 0)
                return false;

        return true;
    }
}

class Program
{
    static void Main()
    {
        int n = 21;
        Console.WriteLine(n.IsFibonacci());

        string text = "Hello world from C#";
        Console.WriteLine(text.WordCount());
        Console.WriteLine(text.LastWordLength());

        int[] arr = { 1, 2, 3, 4, 5, 8, 13, 17, 20 };

        Console.WriteLine(string.Join(", ", arr.GetEven()));
        Console.WriteLine(string.Join(", ", arr.GetOdd()));
        Console.WriteLine(string.Join(", ", arr.GetPrimes()));
        Console.WriteLine(string.Join(", ", arr.GetFibonacci()));
    }
}