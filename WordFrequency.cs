using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class WordFrequency
{
    public static Dictionary<string, int> CountWords(string input)
    {
        Dictionary<string, int> wordCount = new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(input))
            return wordCount;

        // Convert to lowercase
        input = input.ToLower();

        // Remove punctuation
        input = Regex.Replace(input, @"[^\w\s]", "");

        // Split into words
        string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (wordCount.ContainsKey(word))
                wordCount[word]++;
            else
                wordCount[word] = 1;
        }

        return wordCount;
    }
}


class Program
{
    static void Main()
    {
        string text = "Hello world! Hello C#. Welcome to the world of C#.";

        Dictionary<string, int> result = WordFrequency.CountWords(text);

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
    }
}
