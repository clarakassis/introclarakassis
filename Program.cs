using System.Diagnostics;

namespace introclarakassis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sizes = { 1000, 5000, 10000, 20000 };

            Console.WriteLine("----- Sorting Algorithms Performance -----\n");
            Console.WriteLine("Size\tInsertionSort(ms)\tMergeSort(ms)");

            for (int i = 0; i< sizes.Length; i++)
            {
                int size = sizes[i];
                int[] arr1 = GenerateArray(size);
                int[] arr2 = (int[])arr1.Clone();

                double insertionTime = MeasureTime(() => InsertionSort(arr1));
                double mergeTime = MeasureTime(() => MergeSort(arr2, 0, arr2.Length - 1));

                Console.WriteLine($"{size}\t{insertionTime:F4}\t\t{mergeTime:F4}");
            }


            Console.WriteLine("\nDone.");
        }

        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }

                arr[j + 1] = key;
            }
        }

        static void MergeSort(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;

                MergeSort(arr, left, mid);
                MergeSort(arr, mid + 1, right);

                Merge(arr, left, mid, right);
            }
        }

        static void Merge(int[] arr, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] L = new int[n1];
            int[] R = new int[n2];

            Array.Copy(arr, left, L, 0, n1);
            Array.Copy(arr, mid + 1, R, 0, n2);

            int i = 0, j = 0, k = left;

            while (i < n1 && j < n2)
            {
                if (L[i] <= R[j])
                    arr[k++] = L[i++];
                else
                    arr[k++] = R[j++];
            }

            while (i < n1)
            {
                arr[k++] = L[i++];
            }
            while (j < n2)
            {
                arr[k++] = R[j++];
            }
        }

        static int[] GenerateArray(int size)
        {
            Random rand = new Random();
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = rand.Next(0, 100000);

            }
            return arr;
        }

        static double MeasureTime(Action action)
        {
            Stopwatch sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }
    }
}
