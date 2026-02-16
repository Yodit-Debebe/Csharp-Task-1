using System;
using System.Collections.Generic;

class StudentGradeCalculator
{
    static void Main()
    {
        Console.Write("Enter student name: ");
        string studentName = Console.ReadLine() ?? "Unknown";

        int subjectCount;
        while (true)
        {
            Console.Write("Enter number of subjects: ");
            if (int.TryParse(Console.ReadLine(), out subjectCount) && subjectCount > 0)
                break;

            Console.WriteLine("❌ Please enter a valid number.");
        }

        Dictionary<string, double> subjects = new Dictionary<string, double>();

        for (int i = 1; i <= subjectCount; i++)
        {
            Console.Write($"\nEnter name of subject {i}: ");
            string subjectName = Console.ReadLine() ?? $"Subject{i}";

            double grade;
            while (true)
            {
                Console.Write($"Enter grade for {subjectName} (0–100): ");
                if (double.TryParse(Console.ReadLine(), out grade) &&
                    grade >= 0 && grade <= 100)
                    break;

                Console.WriteLine("❌ Invalid grade. Try again.");
            }

            subjects.Add(subjectName, grade);
        }

        double average = CalculateAverage(subjects);

        Console.WriteLine("\n===== Student Report =====");
        Console.WriteLine($"Student Name: {studentName}");

        foreach (var s in subjects)
        {
            Console.WriteLine($"{s.Key}: {s.Value}");
        }

        Console.WriteLine($"Average Grade: {average:F2}");
    }

    static double CalculateAverage(Dictionary<string, double> subjects)
    {
        double total = 0;
        foreach (var grade in subjects.Values)
            total += grade;

        return total / subjects.Count;
    }
}
