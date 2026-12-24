using System;
using System.Collections.Generic;
using System.Globalization;

namespace StudentScoreReport
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            string studentName = "  Alex Smith  ";
            int[] scores = { 75, 82, 68, 90, 79 };
            ShowTitle();
            Console.WriteLine($"Student: {studentName}");
            Console.WriteLine("Scores:");
            foreach (int score in scores)
            {
                Console.WriteLine(score);
            }



            Console.WriteLine(IsValidScore(80));
            Console.WriteLine(IsValidScore(120));
            int total = CalculateTotal(scores);
            double average = CalculateAverage(scores);
            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Average: {average:F2}");
            int highest = FindHighestScore(scores);
            int lowest = FindLowestScore(scores);
            Console.WriteLine($"Highest: {highest}");
            Console.WriteLine($"Lowest: {lowest}");
            List<int> extraScores = new List<int>();
            extraScores.Add(60);
            extraScores.Add(70);
            extraScores.Add(80);
            int extraTotal = CalculateTotal(extraScores);
            Console.WriteLine($"List Total: {extraTotal}");
            Console.WriteLine(GetResult(average));
            Console.WriteLine(GetResult(average, 80));
            Console.WriteLine(GetResult(
                passingScore: 70, average: average));
            int testScore = 80;
            AddBonusByValue(testScore);
            Console.WriteLine($"By Value: {testScore}");
            AddBonusByReference(ref testScore);
            Console.WriteLine($"By Reference: {testScore}");
            int summaryTotal;
            double summaryAverage;
            CalculateSummary(scores, out summaryTotal,
                out summaryAverage);
            Console.WriteLine(summaryTotal);
            Console.WriteLine($"{summaryAverage:F2}");
            int readOnlyScore = 85;
            ShowScore(in readOnlyScore);
            string formattedName = FormatName(studentName);
            Console.WriteLine(formattedName);
            // TODO: Call additional methods here.
        }

        static void ShowTitle()
        {
            Console.WriteLine("========================");
            Console.WriteLine("  STUDENT SCORE REPORT");
            Console.WriteLine("========================");
        }

        static bool IsValidScore(int score)
        {
            if (score >= 0 && score <= 100)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static int CalculateTotal(int[] scores)
        {
            int total = 0;
            foreach (int score in scores)
            {
                total = total + score;
            }
            return total;
        }

        static double CalculateAverage(int[] scores)
        {
            if (scores.Length == 0)
            {
                return 0.0;
            }
            int total = CalculateTotal(scores);
            double average = (double)total / scores.Length;
            return average;
        }

        static int FindHighestScore(int[] scores)
        {
            int highest = scores[0];
            foreach (int score in scores)
            {
                if (score > highest)
                {
                    highest = score;
                }
            }
            return highest;
        }

        static int FindLowestScore(int[] scores)
        {
            int lowest = scores[0];
            foreach (int score in scores)
            {
                if (score < lowest)
                {
                    lowest = score;
                }
            }
            return lowest;
        }

        static int CalculateTotal(List<int> scores)
        {
            int total = 0;
            foreach (int score in scores)
            {
                total = total + score;
            }
            return total;
        }

        static string GetResult(
            double average, int passingScore = 50)
        {
            if (average >= passingScore)
            {
                return "PASS";
            }
            else
            {
                return "FAIL";
            }
        }

        static void AddBonusByValue(int score)
        {
            score = score + 5;
        }

        static void AddBonusByReference(ref int score)
        {
            score = score + 5;
        }

        static void CalculateSummary(
            int[] scores, out int total, out double average)
        {
            total = CalculateTotal(scores);
            average = CalculateAverage(scores);
        }

        static void ShowScore(in int score)
        {
            Console.WriteLine($"Score: {score}");
        }

        static string FormatName(string name)
        {
            string result = name.Trim();
            result = result.ToUpperInvariant();
            return result;
        }

        // TODO: Add additional methods here.
    }
}
