using System;
namespace ED262C
{
    public class SimpleArrayQueue<T> : ISimpleQueue<T>
    {
        int count = 0;
        T[] internalArray;
        //int defaultCapacity = 4;
        public int Count => count;

        public bool IsEmpty => count == 0;

        public void Clear()
        {
            count = 0;
            internalArray = new T[internalArray.Length];
        }

        public T Dequeue()
        {
            if (IsEmpty) throw new InvalidOperationException("Cannot Dequeue from empty Queue");
            T result = internalArray[0];
            ShiftLeft(0, 1);
            count--;
            return result;
        }

        public void Enqueue(T item)
        {
            ValidateSize(count + 1);

            internalArray[count] = item;
            count++;
        }

        public T Peek()
        {
            if (IsEmpty) throw new InvalidOperationException("Cannot Peek from empty Queue");
            return internalArray[0];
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
            }
            for (int i = count - offset; i < count; i++)
            {
                internalArray[i] = default;
            }
        }

        void ValidateSize(int nextIndex)
        {
            if (nextIndex >= internalArray.Length) Resize(nextIndex);
        }

        void Resize(int targetAmount)
        {
            int currentLength = internalArray.Length;

            while (targetAmount > currentLength)
                currentLength *= 2;

            // Creamos un array del doble de largo que el actual
            T[] nextArray = new T[currentLength];

            // Copiamos todo lo que hay en el array actual al nuevo
            for (int i = 0; i < count; i++)
                nextArray[i] = internalArray[i];

            // Reemplazamos el array actual por el nuevo
            internalArray = nextArray;
        }
    }
}
