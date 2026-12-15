using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ED262C
{
    public class SimpleArraySet<T> : ISimpleSet<T>
    {

        int count = 0;
        T[] internalArray;
        int defaultCapacity = 4;
        public int Count => count;

        public bool IsEmpty => count == 0;

        public SimpleArraySet() => internalArray = new T[defaultCapacity];
        public SimpleArraySet(ISimpleSet<T> original)
        {
            //Convertimos el set en array
            T[] originalArray = original.ToArray();

            //Inicializamos el array interno con el mismo largo que el original
            internalArray = new T[originalArray.Length];
            //Se copian los elementos
            for (int i = 0; i < originalArray.Length; i++)
            {
                internalArray[i] = originalArray[i];
            }
            //Inicializamos count con la cantidad de elementos del Set original
            count = original.Count;
        }

        public bool Add(T item)
        {
            if (Contains(item)) return false;
            ValidateSize(count);
            internalArray[count] = item;
            count++;
            return true;
        }
        public bool Remove(T item)
        {
            int itemIndex = IndexOf(item);

            if (itemIndex < 0) return false;
            if (itemIndex != count - 1)
                internalArray[itemIndex] = internalArray[count - 1];

            internalArray[count - 1] = default;

            count--;
            return true;
        }
        public void Clear()
        {
            internalArray = new T[defaultCapacity];
            count = 0;
        }

        public bool Contains(T item) => IndexOf(item) >= 0;
        public T[] ToArray()
        {
            T[] result = new T[count];

            for (int i = 0; i < count; i++)
                result[i] = internalArray[i];

            return result;
        }


        //DEvuelve un Set con todos los elementos de ambos Set
        public ISimpleSet<T> UnionWith(ISimpleSet<T> other)
        {
            //Partimos con una copia del otro Set
            ISimpleSet<T> result = new SimpleArraySet<T>(other);
            //Agregamos los elementos de este Set al otro
            for (int i = 0; i < count; i++)
            {
                result.Add(internalArray[i]);
            }
            //DEvolvemos el resultado
            return result;

        }
        public ISimpleSet<T> IntersectWith(ISimpleSet<T> other)
        {
            ISimpleSet<T> result = new SimpleArraySet<T>();

            for (int i = 0; i < count; i++)
            {
                if (other.Contains(internalArray[i]))
                {
                    result.Add(internalArray[i]);
                }
            }

            return result;

        }
        public ISimpleSet<T> DifferenceWith(ISimpleSet<T> other)
        {
            ISimpleSet<T> result = new SimpleArraySet<T>();

            for (int i = 0; i < count; i++)
            {
                if (!other.Contains(internalArray[i]))
                {
                    result.Add(internalArray[i]);
                }
            }

            return result;
        }
        void ValidateSize(int nextIndex)
        {
            if (nextIndex >= internalArray.Length) Resize(nextIndex);
        }

        void Resize(int targetAmount)
        {
            int currentLength = internalArray.Length;

            while (targetAmount >= currentLength)
                currentLength *= 2;

            // Creamos un array del doble de largo que el actual
            T[] nextArray = new T[currentLength];

            // Copiamos todo lo que hay en el array actual al nuevo
            for (int i = 0; i < count; i++)
                nextArray[i] = internalArray[i];

            // Reemplazamos el array actual por el nuevo
            internalArray = nextArray;
        }


        int IndexOf(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (internalArray[i].Equals(item)) return i;
            }
            return -1;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < count; ++i)
            {
                yield return internalArray[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}