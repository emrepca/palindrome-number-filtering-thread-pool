using System.Collections.Concurrent;

namespace PalindromeNumberFiltering;

public static class Selector
{
    public static IList<int> GetPalindromes(IList<int> numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        var bag = new ConcurrentBag<int>();
        using var countdown = new CountdownEvent(numbers.Count);

        foreach (var number in numbers)
        {
            _ = ThreadPool.QueueUserWorkItem(_ =>
            {
                if (IsPalindrome(number))
                {
                    bag.Add(number);
                }

                _ = countdown.Signal();
            });
        }

        countdown.Wait(); // Wait for all threads to finish
        return bag.ToList(); // Return the result as a list
    }

    /// <summary>
    /// Checks whether the given integer is a palindrome number.
    /// </summary>
    /// <param name="number">The integer to check.</param>
    /// <returns>True if the number is a palindrome, otherwise false.</returns>
    private static bool IsPalindrome(int number)
    {
        if (number < 0)
        {
            return false;
        }
        else
        {
            int length = GetLength(number);
            return IsPositiveNumberPalindrome(number, 0, length - 1);
        }
    }

    /// <summary>
    /// Recursively checks whether a positive number is a palindrome.
    /// </summary>
    /// <param name="number">The positive number to check.</param>
    /// <param name="left">The index of the leftmost digit to compare.</param>
    /// <param name="right">The index of the rightmost digit to compare.</param>
    /// <returns>True if the positive number is a palindrome, otherwise false.</returns>
    private static bool IsPositiveNumberPalindrome(int number, int left, int right)
    {
        if (left >= right)
        {
            return true;
        }

        if (GetDigitInDecimalPlace(number, left) != GetDigitInDecimalPlace(number, right))
        {
            return false;
        }

        return IsPositiveNumberPalindrome(number, left + 1, right - 1);
    }

    /// <summary>
    /// Retrieves the digit at a specified decimal place in a given number.
    /// </summary>
    /// <param name="number">The number from which to retrieve the digit.</param>
    /// <param name="decimalPlace">The decimal place (index) of the desired digit, starting from the rightmost digit (ones place).</param>
    /// <returns>The digit at the specified decimal place.</returns>
    private static int GetDigitInDecimalPlace(int number, int decimalPlace)
    {
        for (int i = 0; i < decimalPlace; i++)
        {
            number /= 10;
        }

        return number % 10;
    }

    /// <summary>
    /// Gets the number of digits in the given integer.
    /// </summary>
    /// <param name="number">The integer to count digits for.</param>
    /// <returns>The number of digits in the integer.</returns>
    private static byte GetLength(int number)
    {
        if (number == 0)
        {
            return 1;
        }

        byte length = 0;

        while (number > 0)
        {
            length++;
            number /= 10;
        }

        return length;
    }
}
