using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace searchMethodsPractice
{
    internal class SearchMethods
    {
        // LINEAR SEARCH
        public static int LinearSearch(int[] array, int target, out int comparisons)
        {
            comparisons = 0;

            for (int i = 0; i < array.Length; i++)
            {
                comparisons++;
                if (array[i] == target)
                    return i;
            }
            return -1;
        }

        // BINARY SEARCH
        public static int BinarySearch(int[] array, int target, out int comparisons)
        {
            int left = 0;
            int right = array.Length - 1;
            comparisons = 0;

            while (left <= right)
            {
                comparisons++;
                int middle = (left + right) / 2;

                if (array[middle] == target)
                    return middle;

                if (array[middle] < target)
                    left = middle + 1;
                else
                    right = middle - 1;
            }
            return -1;
        }

        // INTERPOLATION SEARCH
        public static int InterpolationSearch(int[] array, int target, out int comparisons)
        {
            int low = 0;
            int high = array.Length - 1;
            comparisons = 0;

            while (low <= high && target >= array[low] && target <= array[high])
            {
                comparisons++;

                if (low == high)
                {
                    if (array[low] == target) return low;
                    return -1;
                }

                int pos = low + ((target - array[low]) * (high - low))
                                   / (array[high] - array[low]);

                if (array[pos] == target)
                    return pos;

                if (array[pos] < target)
                    low = pos + 1;
                else
                    high = pos - 1;
            }
            return -1;
        }
    }
}