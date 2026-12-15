using ED262C;
using System;
using UnityEngine;

public class CollectionSort : MonoBehaviour
{
    public static void SortArray<T>(T[] array, Comparison<T> criterion, bool ascending = true)
    {
        if (array == null) throw new ArgumentNullException(nameof(array));
        if (criterion == null) throw new ArgumentNullException(nameof(criterion));
        if (array.Length < 2) return;
        Comparison<T> comparison = ascending ? criterion : (x, y) => criterion(y, x);
        QuickSort(array, 0, array.Length - 1, comparison);
    }
    public static void SortList<T>(ISimpleList<T> list, Comparison<T> criterion, bool ascending = true)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (criterion == null) throw new ArgumentNullException(nameof(criterion));
        if (list.Count < 2) return;
        T[] array = list.ToArray();

        SortArray(array, criterion, ascending);
        list.Clear();
        list.AddRange(array);

    }
    private static void QuickSort<T>(T[] array, int low, int high, Comparison<T> criterion)
    {
        if (low < high)
        {
            int pivot = Partition(array, low, high, criterion);
            QuickSort(array, low, pivot - 1, criterion);
            QuickSort(array, pivot + 1, high, criterion);

        }
    }
    private static int Partition<T>(T[] array, int low, int high, Comparison<T> criterion)
    {
        T pivot = array[high];
        int i = low - 1;
        for (int j = low; j < high; j++)
        {
            if (criterion(array[j], pivot) < 0)
            {
                i++;
                Swap(array, i, j);
            }

        }
        Swap(array, i + 1, high);
        return i + 1;
    }
    private static void Swap<T>(T[] array, int i, int j)
    {
        T temp = array[i];
        array[i] = array[j];
        array[j] = temp;
    }

}
