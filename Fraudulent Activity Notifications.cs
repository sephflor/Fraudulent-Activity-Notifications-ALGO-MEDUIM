using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'activityNotifications' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER_ARRAY expenditure
     *  2. INTEGER d
     */

    public static int activityNotifications(List<int> expenditure, int d)
    {
        int notifications = 0;
        int maxExp = 200; // constraint: expenditure[i] <= 200
        int[] counts = new int[maxExp + 1];

        // Initialize counts for the first d days
        for (int i = 0; i < d; i++)
            counts[expenditure[i]]++;

        for (int i = d; i < expenditure.Count; i++)
        {
            double median = GetMedian(counts, d);
            if (expenditure[i] >= 2 * median)
                notifications++;

            // Update counts
            counts[expenditure[i - d]]--;
            counts[expenditure[i]]++;
        }

        return notifications;
    }

    private static double GetMedian(int[] counts, int d)
    {
        int sum = 0;
        if (d % 2 == 1)
        {
            int medianPos = d / 2 + 1;
            for (int i = 0; i < counts.Length; i++)
            {
                sum += counts[i];
                if (sum >= medianPos)
                    return i;
            }
        }
        else
        {
            int first = -1, second = -1;
            int median1 = d / 2;
            int median2 = median1 + 1;
            for (int i = 0; i < counts.Length; i++)
            {
                sum += counts[i];
                if (sum >= median1 && first == -1)
                    first = i;
                if (sum >= median2)
                {
                    second = i;
                    break;
                }
            }
            return (first + second) / 2.0;
        }
        return 0;
    }

    }

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int n = Convert.ToInt32(firstMultipleInput[0]);

        int d = Convert.ToInt32(firstMultipleInput[1]);

        List<int> expenditure = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(expenditureTemp => Convert.ToInt32(expenditureTemp)).ToList();

        int result = Result.activityNotifications(expenditure, d);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
