using System;
using System.Collections.Generic;
using System.Numerics;

public class Factorial
{
    public static long GetFactorial(int n)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException("N cannot be negative.");
        }

        Stack<int> stack = new Stack<int>();

        for (int i = n; i >= 1; i--)
        {
            stack.Push(i);
        }

        long result = 1;

        while (stack.Count > 0)
        {
            result *= stack.Pop();
        }

        return result;
    }

    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(GetFactorial(n));
    }
}