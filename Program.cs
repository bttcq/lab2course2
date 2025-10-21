using System;
using System.Diagnostics;

class SortingBenchmark
{
    
    public static void ShellSort(int[] array)
    {
        int n = array.Length;
        int gap = 1;

        while (gap < n / 3)
        {
            gap = 3 * gap + 1;
        }

        while (gap >= 1)
        {
            for (int i = gap; i < n; i++)
            {
                int temp = array[i];
                int j = i;

                while (j >= gap && array[j - gap] > temp)
                {
                    array[j] = array[j - gap];
                    j -= gap;
                }
                array[j] = temp;
            }
            gap /= 3;
        }
    }

   
    public static void QuickSort(int[] array)
    {
        if (array == null || array.Length <= 1)
            return;

        QuickSortRecursive(array, 0, array.Length - 1);
    }

    private static void QuickSortRecursive(int[] array, int left, int right)
    {
        
        if (right - left < 16)
        {
            InsertionSort(array, left, right);
            return;
        }

        if (left < right)
        {
            int pivotIndex = Partition(array, left, right);

           
            if (pivotIndex - left < right - pivotIndex)
            {
                QuickSortRecursive(array, left, pivotIndex - 1);
                QuickSortRecursive(array, pivotIndex + 1, right);
            }
            else
            {
                QuickSortRecursive(array, pivotIndex + 1, right);
                QuickSortRecursive(array, left, pivotIndex - 1);
            }
        }
    }

    private static int Partition(int[] array, int left, int right)
    {
        
        int pivot = array[left + (right - left) / 2];
        int i = left - 1;
        int j = right + 1;

        while (true)
        {
            do
            {
                i++;
            } while (array[i] < pivot);

            do
            {
                j--;
            } while (array[j] > pivot);

            if (i >= j)
                return j;

            Swap(array, i, j);
        }
    }

    private static void InsertionSort(int[] array, int left, int right)
    {
        for (int i = left + 1; i <= right; i++)
        {
            int key = array[i];
            int j = i - 1;

            while (j >= left && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = key;
        }
    }

    private static void Swap(int[] array, int i, int j)
    {
        int temp = array[i];
        array[i] = array[j];
        array[j] = temp;
    }

    
    public static long MeasureSortingTime(Action<int[]> sortMethod, int[] array)
    {
        int[] copy = new int[array.Length];
        Array.Copy(array, copy, array.Length);

        Stopwatch stopwatch = Stopwatch.StartNew();
        sortMethod(copy);
        stopwatch.Stop();

        return stopwatch.ElapsedMilliseconds;
    }

    public static void PrintTable(string title, int[] sizes, long[,] results)
    {
        Console.WriteLine($"\n{title}");
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("| Размер массива |   Шелл (мс) | QuickSort (мс) | Встроенная (мс) |");
        Console.WriteLine(new string('=', 70));

        for (int i = 0; i < sizes.Length; i++)
        {
            Console.WriteLine($"| {sizes[i],14} | {results[i, 0],11} | {results[i, 1],14} | {results[i, 2],15} |");
        }
        Console.WriteLine(new string('=', 70));
    }

    public static void Main()
    {
        int[] sizes = { 5000, 10000, 50000, 100000 };
        string[] arrayTypes = {
            "Случайные числа",
            "Возрастающий",
            "Убывающий",
            "Наполовину возрастающий/убывающий"
        };

        long[][,] allResults = new long[4][,];

        for (int typeIndex = 0; typeIndex < 4; typeIndex++)
        {
            long[,] results = new long[sizes.Length, 3];

            for (int sizeIndex = 0; sizeIndex < sizes.Length; sizeIndex++)
            {
                int size = sizes[sizeIndex];
                int[] array = new int[size];

                
                switch (typeIndex)
                {
                    case 0: 
                        Random rand = new Random();
                        for (int i = 0; i < size; i++)
                            array[i] = rand.Next(1, 1000000);
                        break;

                    case 1: 
                        for (int i = 0; i < size; i++)
                            array[i] = i;
                        break;

                    case 2: 
                        for (int i = 0; i < size; i++)
                            array[i] = size - i;
                        break;

                    case 3: 
                        for (int i = 0; i < size; i++)
                        {
                            if (i <= size / 2)
                                array[i] = i;
                            else
                                array[i] = size - i;
                        }
                        break;
                }

                results[sizeIndex, 0] = MeasureSortingTime(ShellSort, array);
                results[sizeIndex, 1] = MeasureSortingTime(QuickSort, array);
                results[sizeIndex, 2] = MeasureSortingTime(Array.Sort, array);
            }

            allResults[typeIndex] = results;
        }

       
        Console.Clear();
        Console.WriteLine("РЕЗУЛЬТАТЫ СРАВНЕНИЯ АЛГОРИТМОВ СОРТИРОВКИ");
        Console.WriteLine("==========================================\n");

        for (int typeIndex = 0; typeIndex < 4; typeIndex++)
        {
            PrintTable($"Тип массива: {arrayTypes[typeIndex]}", sizes, allResults[typeIndex]);
        }
    }
}