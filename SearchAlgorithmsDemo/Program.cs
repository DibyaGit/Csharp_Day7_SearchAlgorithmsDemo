using System;
using System.Diagnostics; // This is just for the Stopwatch

namespace SimpleSearch
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 2: Take input from user for array
            Console.Write("How many numbers do you want in your array? ");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[size];

            // A simple loop to get each number one by one
            for (int i = 0; i < size; i++)
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            // Take input for the element to be searched
            Console.Write("Enter the number you want to search for: ");
            int target = Convert.ToInt32(Console.ReadLine());

           
            // Step 3 & 5: Call Linear Search and show time
            
            Stopwatch watch1 = new Stopwatch();
            watch1.Start();

            int linearResult = LinearSearch(numbers, target);

            watch1.Stop();

            // Step 4: Display Linear Result
            Console.WriteLine("\n--- LINEAR SEARCH ---");
            if (linearResult == -1)
            {
                Console.WriteLine("Result: Number not found!");
            }
            else
            {
                Console.WriteLine("Result: Found at index " + linearResult);
            }
            Console.WriteLine("Time taken: " + watch1.Elapsed.TotalMilliseconds + " ms");


            // Note: Binary Search ONLY works if the array is sorted from lowest to highest.
            Console.WriteLine("\n(Sorting the array so Binary Search will work...)");
            Array.Sort(numbers);

            
            // Step 3 & 5: Call Binary Search and show time
            
            Stopwatch watch2 = new Stopwatch();
            watch2.Start();

            int binaryResult = BinarySearch(numbers, target);

            watch2.Stop();

            // Step 4: Display Binary Result
            Console.WriteLine("\n--- BINARY SEARCH ---");
            if (binaryResult == -1)
            {
                Console.WriteLine("Result: Number not found!");
            }
            else
            {
                Console.WriteLine("Result: Found at index " + binaryResult + " (in the sorted array)");
            }
            Console.WriteLine("Time taken: " + watch2.Elapsed.TotalMilliseconds + " ms");

            // Keep the console open
            Console.ReadLine();
        }

        // Step 1: Create a method for linear search
        static int LinearSearch(int[] arr, int target)
        {
            // Just loop through every single item until we find it
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    return i; // Found it! Return the index position
                }
            }
            return -1; // -1 means it wasn't found
        }

        // Step 1: Create a method for binary search
        static int BinarySearch(int[] arr, int target)
        {
            int start = 0;
            int end = arr.Length - 1;

            // Keep chopping the array in half
            while (start <= end)
            {
                int mid = (start + end) / 2;

                if (arr[mid] == target)
                {
                    return mid; // Found it!
                }
                else if (arr[mid] < target)
                {
                    start = mid + 1; // It's in the right half
                }
                else
                {
                    end = mid - 1; // It's in the left half
                }
            }
            return -1; // Not found
        }
    }
}