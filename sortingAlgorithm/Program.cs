using System;

class Program
{
    static Random rand = new Random();

    static void Main()
    {
        Console.Write("Enter number: ");
        string? input = Console.ReadLine();

        int n;
        while (!int.TryParse(input, out n) || n <= 0)
        {
            Console.Write("Invalid number. Enter a positive n: ");
            input = Console.ReadLine();
        }

        int trials = 100;

        long selectComp = 0, selectSwap = 0;
        long bubbleComp = 0, bubbleSwap = 0;
        long mergeComp = 0, mergeMove = 0;
        long quickComp = 0, quickSwap = 0;
        long betterComp = 0, betterMove = 0;

        for (int t = 0; t < trials; t++)
        {
            int[] baseArray = MakeArray(n);

            int[] a1 = (int[])baseArray.Clone();
            int[] a2 = (int[])baseArray.Clone();
            int[] a3 = (int[])baseArray.Clone();
            int[] a4 = (int[])baseArray.Clone();
            int[] a5 = (int[])baseArray.Clone();

            Shuffle(a1);
            Shuffle(a2);
            Shuffle(a3);
            Shuffle(a4);
            Shuffle(a5);

            var sel = SelectionSort(a1);
            selectComp += sel.comparisons;
            selectSwap += sel.swaps;

            var bub = BubbleSort(a2);
            bubbleComp += bub.comparisons;
            bubbleSwap += bub.swaps;

            var mer = MergeSort(a3);
            mergeComp += mer.comparisons;
            mergeMove += mer.moves;

            var qui = QuickSort(a4, 0, a4.Length - 1);
            quickComp += qui.comparisons;
            quickSwap += qui.swaps;

            var bet = HybridSort(a5);
            betterComp += bet.comparisons;
            betterMove += bet.moves;
        }

        Console.WriteLine("\n===== AVERAGE RESULTS =====");
        Console.WriteLine($"Selection Sort:   Comp={selectComp / trials}, Swaps={selectSwap / trials}");
        Console.WriteLine($"Bubble Sort:      Comp={bubbleComp / trials}, Swaps={bubbleSwap / trials}");
        Console.WriteLine($"Merge Sort:       Comp={mergeComp / trials}, Moves={mergeMove / trials}");
        Console.WriteLine($"Quick Sort:       Comp={quickComp / trials}, Swaps={quickSwap / trials}");
        Console.WriteLine($"Better Algorithm: Comp={betterComp / trials}, Moves={betterMove / trials}");
    }

    // Make array 1..n
    static int[] MakeArray(int n)
    {
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
            arr[i] = i + 1;
        return arr;
    }

    // Fisher-Yates shuffle
    static void Shuffle(int[] arr)
    {
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = rand.Next(i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
    }

    //===========================
    // Selection Sort
    //===========================
    static (long comparisons, long swaps) SelectionSort(int[] arr)
    {
        long comp = 0, swap = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            int min = i;
            for (int j = i + 1; j < arr.Length; j++)
            {
                comp++;
                if (arr[j] < arr[min])
                    min = j;
            }
            if (min != i)
            {
                (arr[i], arr[min]) = (arr[min], arr[i]);
                swap++;
            }
        }
        return (comp, swap);
    }

  
    //===========================
    static (long comparisons, long swaps) BubbleSort(int[] arr)
    {
        long comp = 0, swap = 0;

        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                comp++;
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swap++;
                }
            }
        }
        return (comp, swap);
    }

    //===========================
    // Merge Sort
    //===========================
    static (long comparisons, long moves) MergeSort(int[] arr)
    {
        long comp = 0, moves = 0;
        MergeSortRecursive(arr, 0, arr.Length - 1, ref comp, ref moves);
        return (comp, moves);
    }

    static void MergeSortRecursive(int[] arr, int left, int right, ref long comp, ref long moves)
    {
        if (left >= right) return;

        int mid = (left + right) / 2;
        MergeSortRecursive(arr, left, mid, ref comp, ref moves);
        MergeSortRecursive(arr, mid + 1, right, ref comp, ref moves);

        Merge(arr, left, mid, right, ref comp, ref moves);
    }

    static void Merge(int[] arr, int left, int mid, int right, ref long comp, ref long moves)
    {
        int[] temp = new int[right - left + 1];
        int i = left, j = mid + 1, k = 0;

        while (i <= mid && j <= right)
        {
            comp++;
            if (arr[i] <= arr[j]) temp[k++] = arr[i++];
            else temp[k++] = arr[j++];
            moves++;
        }

        while (i <= mid) { temp[k++] = arr[i++]; moves++; }
        while (j <= right) { temp[k++] = arr[j++]; moves++; }

        for (i = 0; i < temp.Length; i++)
            arr[left + i] = temp[i];
    }

    //===========================
    // Quick Sort
    //===========================
    static (long comparisons, long swaps) QuickSort(int[] arr, int low, int high)
    {
        long comp = 0, swaps = 0;
        QuickSortRec(arr, low, high, ref comp, ref swaps);
        return (comp, swaps);
    }

    static void QuickSortRec(int[] arr, int low, int high, ref long comp, ref long swaps)
    {
        if (low < high)
        {
            int p = Partition(arr, low, high, ref comp, ref swaps);
            QuickSortRec(arr, low, p - 1, ref comp, ref swaps);
            QuickSortRec(arr, p + 1, high, ref comp, ref swaps);
        }
    }

    static int Partition(int[] arr, int low, int high, ref long comp, ref long swaps)
    {
        int pivot = arr[high];
        int i = low;

        for (int j = low; j < high; j++)
        {
            comp++;
            if (arr[j] <= pivot)
            {
                (arr[i], arr[j]) = (arr[j], arr[i]);
                swaps++;
                i++;
            }
        }

        (arr[i], arr[high]) = (arr[high], arr[i]);
        swaps++;

        return i;
    }

    //===========================
    // Better Algorithm: Hybrid Sort
    // QuickSort but switches to insertion sort for small partitions
    //===========================
    static (long comparisons, long moves) HybridSort(int[] arr)
    {
        long comp = 0, moves = 0;
        HybridRec(arr, 0, arr.Length - 1, ref comp, ref moves);
        return (comp, moves);
    }

    static void HybridRec(int[] arr, int low, int high, ref long comp, ref long moves)
    {
        if (high - low < 10)
        {
            InsertionSort(arr, low, high, ref comp, ref moves);
            return;
        }

        int pivot = PartitionHybrid(arr, low, high, ref comp, ref moves);
        HybridRec(arr, low, pivot - 1, ref comp, ref moves);
        HybridRec(arr, pivot + 1, high, ref comp, ref moves);
    }

    static int PartitionHybrid(int[] arr, int low, int high, ref long comp, ref long moves)
    {
        int pivot = arr[high];
        int i = low;

        for (int j = low; j < high; j++)
        {
            comp++;
            if (arr[j] <= pivot)
            {
                (arr[i], arr[j]) = (arr[j], arr[i]);
                moves++;
                i++;
            }
        }

        (arr[i], arr[high]) = (arr[high], arr[i]);
        moves++;

        return i;
    }

    static void InsertionSort(int[] arr, int low, int high, ref long comp, ref long moves)
    {
        for (int i = low + 1; i <= high; i++)
        {
            int key = arr[i];
            int j = i - 1;

            while (j >= low && arr[j] > key)
            {
                comp++;
                arr[j + 1] = arr[j];
                moves++;
                j--;
            }

            comp++;
            arr[j + 1] = key;
            moves++;
        }
    }
}
