using System;

namespace Assignment5._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Problem 1: Length of Last Word
            Console.WriteLine("=== Problem 1: Length of Last Word ===");
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();
            int lastWordLength = LengthOfLastWord(input);
            Console.WriteLine($"Length of last word: {lastWordLength}");
            Console.WriteLine();

            // Problem 2: Print first n natural numbers using recursion
            Console.WriteLine("=== Problem 2: Print First n Natural Numbers ===");
            Console.Write("How many numbers to print: ");
            int n = int.Parse(Console.ReadLine());
            PrintNaturalNumbers(1, n);
            Console.WriteLine();
            Console.WriteLine();

            // Problem 3: Print numbers from n to 1 using recursion
            Console.WriteLine("=== Problem 3: Print Numbers from n to 1 ===");
            Console.Write("How many numbers to print: ");
            int m = int.Parse(Console.ReadLine());
            PrintReverseNumbers(m);
            Console.WriteLine();
            Console.WriteLine();

            // Problem 4: Palindrome check using recursion
            Console.WriteLine("=== Problem 4: Palindrome String (Recursion) ===");
            Console.Write("Input a string: ");
            string str = Console.ReadLine();
            bool isPalindrome = IsPalindromeRecursive(str, 0, str.Length - 1);
            Console.WriteLine(isPalindrome ? "The string is Palindrome." : "The string is not Palindrome.");
            Console.WriteLine();

            Console.WriteLine("All problems solved. Press any key to exit.");
            Console.ReadKey();
        }

        // Problem 1
        static int LengthOfLastWord(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            s = s.TrimEnd();
            int lastSpace = s.LastIndexOf(' ');
            return s.Length - lastSpace - 1;
        }

        // Problem 2
        static void PrintNaturalNumbers(int current, int n)
        {
            if (current > n) return;
            Console.Write(current + " ");
            PrintNaturalNumbers(current + 1, n);
        }

        // Problem 3
        static void PrintReverseNumbers(int n)
        {
            if (n == 0) return;
            Console.Write(n + " ");
            PrintReverseNumbers(n - 1);
        }

        // Problem 4
        static bool IsPalindromeRecursive(string s, int left, int right)
        {
            if (left >= right) return true;
            if (s[left] != s[right]) return false;
            return IsPalindromeRecursive(s, left + 1, right - 1);
        }
    }
}
