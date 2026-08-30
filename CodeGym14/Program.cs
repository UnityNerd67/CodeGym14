using System;

namespace DeleteElementApp
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 10, 4, 6, 7, 8, 6, 5, 1, 1, 1 };
            Console.Write("Mảng ban đầu: ");
            PrintArray(array);

            Console.Write("Nhập phần tử cần xoá (X): ");
            int x = int.Parse(Console.ReadLine() ?? "");

            int indexDel = FindElement(array, x);

            if (indexDel != -1)
            {
                Console.WriteLine($"Tìm thấy phần tử {x} tại vị trí (index): {indexDel}");
                DeleteElement(array, indexDel);
                Console.Write("Mảng sau khi xoá: ");
                PrintArray(array);
            }
            else
            {
                Console.WriteLine($"Phần tử {x} không tồn tại trong mảng.");
            }
        }

        static int FindElement(int[] arr, int value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value)
                {
                    return i;
                }
            }
            return -1;
        }

        static void DeleteElement(int[] arr, int indexDel)
        {
            for (int i = indexDel; i < arr.Length - 1; i++)
            {
                arr[i] = arr[i + 1];
            }
            arr[arr.Length - 1] = 0;
        }

        static void PrintArray(int[] arr)
        {
            foreach (int element in arr)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }
    }
}
