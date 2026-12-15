using System;
using UnityEngine;

public class SimpleArrayPriorityQueue<T> : ISimplePriorityQueue<T>
{
    int count = 0;
    T[] internalArray;
    int defaultCapacity = 4;
    int[] priorities;

    public SimpleArrayPriorityQueue()
    {
        internalArray = new T[defaultCapacity];
        priorities = new int[defaultCapacity];
    }
    public int Count => count;

    public bool IsEmpty => count == 0;

    public void Clear()
    {

        internalArray = new T[internalArray.Length];
        priorities = new int[internalArray.Length];
        count = 0;
    }

    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Cannot Dequeue from empty Queue");
        T result = internalArray[0];
        ShiftLeft(0, 1);
        count--;
        return result;
    }

    public void Enqueue(T item, int priority)
    {
        ValidateSize(count + 1);

        int insertIndex = count;
        //REcorremos de atras para adelante, hasta 1 (no 0)
        //Solo seguimos iterando si la prioridad es menor (mas prioritario)
        // que el indice anterior
        for (int i = count; i > 0 && priority < priorities[i - 1]; i--)
        {
            //Corremos lo que esta en el indice anterior al indice actual
            //Movemos para la derecha, dejando un hueco en el indice anterior
            internalArray[i] = internalArray[i - 1];
            priorities[i] = priorities[i - 1];
            //Vamos a insertar ese hueco
            insertIndex = i - 1;
        }
        internalArray[insertIndex] = item;
        priorities[insertIndex] = priority;

        count++;
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Cannot Peek from empty PriorityQueue");
        return internalArray[0];
    }
    public int GetHighestPriority()
    {
        if (IsEmpty) throw new InvalidOperationException("Cannot Peek from empty PriorityQueue");
        return priorities[0];
    }
    public T[] ToArray()
    {
        T[] result = new T[count];

        for (int i = 0; i < count; i++)
            result[i] = internalArray[i];

        return result;
    }
    void ShiftLeft(int index, int offset)
    {
        for (int i = index; i < count - offset; i++)
        {
            // Lo que esta en el casillero actual se pisa con el siguiente
            internalArray[i] = internalArray[i + offset];
            priorities[i] = priorities[i + offset];
        }
        for (int i = count - offset; i < count; i++)
        {
            internalArray[i] = default;
            priorities[i] = default;
        }
    }

    void ValidateSize(int nextIndex)
    {
        if (nextIndex >= internalArray.Length) Resize(nextIndex);
    }
    //CAmbia
    void Resize(int targetAmount)
    {
        int currentLength = internalArray.Length;

        while (targetAmount > currentLength)
            currentLength *= 2;

        // Creamos un array del doble de largo que el actual
        T[] nextArray = new T[currentLength];
        int[] nextPriorities = new int[currentLength];

        // Copiamos todo lo que hay en el array actual al nuevo
        for (int i = 0; i < count; i++)
        {
            nextArray[i] = internalArray[i];
            nextPriorities[i] = priorities[i];
        }

        // Reemplazamos los array actual por el nuevo
        internalArray = nextArray;
        priorities = nextPriorities;
    }
}

