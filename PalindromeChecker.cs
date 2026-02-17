using System;
using System.Text.RegularExpressions;

class PalindromeChecker
{
    public static bool IsPalindrome(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // Convert to lowercase
        input = input.ToLower();

        // Remove spaces and punctuation
        input = Regex.Replace(input, @"[^a-z0-9]", "");

        // Reverse the string
        char[] chars = input.ToCharArray();
        Array.Reverse(chars);
        string reversed = new string(chars);

        return input == reversed;
    }
}
