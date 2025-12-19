using System;
using System.Diagnostics;


namespace Project__into_info
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sizes = { 100, 500, 1000, 2000 };

            for (int i = 0; i < sizes.Length; i++)
            {
                int size = sizes[i];
                int[] array1 = GenerateArray(size);
                int[] array2 = CopyArray(array1);

                Stopwatch sw = new Stopwatch();

                // Bubble Sort
                sw.Start();
                BubbleSort(array1);
                sw.Stop();
                Console.WriteLine("Bubble Sort | Size: " + size +" | Time: " + sw.Elapsed.TotalMilliseconds + " ms");

                sw.Reset();

                // Selection Sort
                sw.Start();
                SelectionSort(array2);
                sw.Stop();
                Console.WriteLine("Selection Sort | Size: " + size + " | Time: " + sw.Elapsed.TotalMilliseconds + " ms");

                Console.WriteLine("----------------------------------");



            }
            // Generate array 
            static int[] GenerateArray(int size)
            {
                int[] arr = new int[size];
                Random rnd = new Random();

                for (int i = 0; i < size; i++)
                {
                    arr[i] = rnd.Next(0, 10000);
                }
                return arr;
            }

            // Copy array
            static int[] CopyArray(int[] arr)
            {
                int[] copy = new int[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                {
                    copy[i] = arr[i];
                }
                return copy;
            }

            // Bubble Sort
            static void BubbleSort(int[] arr)
            {
                int temp;
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    for (int j = 0; j < arr.Length - 1; j++)
                    {
                        if (arr[j] > arr[j + 1])
                        {
                            temp = arr[j];
                            arr[j] = arr[j + 1];
                            arr[j + 1] = temp;
                        }
                    }
                }
            }

            // Selection Sort
            static void SelectionSort(int[] arr)
            {
                int min;
                int temp;

                for (int i = 0; i < arr.Length - 1; i++)
                {
                    min = i;

                    for (int j = i + 1; j < arr.Length; j++)
                    {
                        if (arr[j] < arr[min])
                        {
                            min = j;
                        }
                    }

                    temp = arr[i];
                    arr[i] = arr[min];
                    arr[min] = temp;
                }



            }
        }
    }
}