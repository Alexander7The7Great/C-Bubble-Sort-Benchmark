using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        int[] sizes = { 10, 1000, 10000 };
        Console.WriteLine("Bubble Sort Benchmark\n");

        foreach (int size in sizes)
        {
            int[] data1 = GenerateRandomArray(size);
            int[] data2 = (int[])data1.Clone(); // identical copy

            Stopwatch stopwatch = Stopwatch.StartNew();
            BubbleSort(data1);
            stopwatch.Stop();
            Console.WriteLine($"Normal Bubble Sort ({size} items): {stopwatch.ElapsedMilliseconds} ms");

            stopwatch.Restart();
            OptimizedBubbleSort(data2);
            stopwatch.Stop();
            Console.WriteLine($"Optimized Bubble Sort ({size} items): {stopwatch.ElapsedMilliseconds} ms\n");
        }
    }


    // Bubble Sort algorithm
    static void BubbleSort(int[] array)
    {
        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    static void OptimizedBubbleSort(int[] array)
    {
        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                    swapped = true;
                }
                
                    
                
            }
            if (!swapped)
                break;
        }
    }

    // Generate random numbers
    static int[] GenerateRandomArray(int size)
    {
        Random rand = new Random();
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
        {
            array[i] = rand.Next(1, 10000);
        }
        return array;
    }
}
