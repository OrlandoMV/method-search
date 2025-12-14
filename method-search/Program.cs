using System;
using System.Diagnostics;

namespace searchMethodsPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = new int[50];
            Random random = new Random();

            for (int i = 0; i < data.Length; i++)
                data[i] = random.Next(1, 101);

            Console.WriteLine("Original Data:");
            Console.WriteLine(string.Join(", ", data));

            Console.Write("\nEnter value to search: ");
            int target = int.Parse(Console.ReadLine());

            Stopwatch timer = new Stopwatch();

            // LINEAR SEARCH
            timer.Start();
            int linearIndex = SearchMethods.LinearSearch(data, target, out int linearComp);
            timer.Stop();

            Console.WriteLine("\n--- Linear Search ---");
            Console.WriteLine("Method: Linear Search");
            Console.WriteLine($"Time: {timer.Elapsed.TotalMilliseconds} ms");
            Console.WriteLine($"Comparisons: {linearComp}");
            Console.WriteLine(linearIndex != -1 ? $"Found at index {linearIndex}" : "Not found");

            // SORT DATA
            Array.Sort(data);

            Console.WriteLine("\nSorted Data:");
            Console.WriteLine(string.Join(", ", data));

            // BINARY SEARCH
            timer.Restart();
            int binaryIndex = SearchMethods.BinarySearch(data, target, out int binaryComp);
            timer.Stop();

            Console.WriteLine("\n--- Binary Search ---");
            Console.WriteLine("Method: Binary Search");
            Console.WriteLine($"Time: {timer.Elapsed.TotalMilliseconds} ms");
            Console.WriteLine($"Comparisons: {binaryComp}");
            Console.WriteLine(binaryIndex != -1 ? $"Found at index {binaryIndex}" : "Not found");

            // INTERPOLATION SEARCH
            timer.Restart();
            int interpolationIndex = SearchMethods.InterpolationSearch(data, target, out int interpolationComp);
            timer.Stop();

            Console.WriteLine("\n--- Interpolation Search ---");
            Console.WriteLine("Method: Interpolation Search");
            Console.WriteLine($"Time: {timer.Elapsed.TotalMilliseconds} ms");
            Console.WriteLine($"Comparisons: {interpolationComp}");
            Console.WriteLine(interpolationIndex != -1 ? $"Found at index {interpolationIndex}" : "Not found");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
