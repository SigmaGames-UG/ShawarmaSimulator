using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ED262C
{
    public class SimpleArrayDictionary<TKey, TValue> : ISimpleDictionary<TKey, TValue>
    {
        KeyValuePair<TKey, TValue>[] internalArray;
        int defaultCapacity = 10;
        int count = 0;

        public SimpleArrayDictionary() => internalArray = new KeyValuePair<TKey, TValue>[defaultCapacity];


        public TValue this[TKey key]
        {
            get
            {
                if (key == null) throw new System.ArgumentNullException("Key cannot be null");
                int index = IndexOf(key);
                if (index == -1) throw new KeyNotFoundException();
                return internalArray[index].Value;
            }
            set
            {
                if (key == null) throw new System.ArgumentNullException("Key cannot be null");
                int index = IndexOf(key);
                if (index == -1) ExecuteAdd(key, value);
                else internalArray[index] = new KeyValuePair<TKey, TValue>(key, value);
            }
        }

        public int Count => count;

        public bool IsEmpty => count == 0;

        public void Add(TKey key, TValue value)
        {
            if (key == null) throw new System.ArgumentNullException("Key cannot be null");
            if (ContainsKey(key)) throw new System.ArgumentException("Key is already in Dictionary");
            ExecuteAdd(key, value);
        }

        public void Clear()
        {
            if (IsEmpty) return;
            internalArray = new KeyValuePair<TKey, TValue>[defaultCapacity];
            count = 0;

        }

        public bool ContainsKey(TKey key)
        {
            if (key == null) throw new System.ArgumentNullException("Key is null");
            return IndexOf(key) >= 0;
        }

        public bool Remove(TKey key)
        {
            if (key == null) throw new System.ArgumentNullException("Key cannot be null");

            int index = IndexOf(key);
            if (index == -1) return false;
            if (index != count - 1)
            {
                internalArray[index] = internalArray[count - 1];
            }
            internalArray[count - 1] = default;
            count--;
            return true;

        }

        public bool TryAdd(TKey key, TValue value)
        {
            if (key == null) throw new System.ArgumentNullException("Key cannot be null");
            if (ContainsKey(key)) return false;
            ExecuteAdd(key, value);
            return true;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (key == null) throw new System.ArgumentNullException("Key cannot be null");
            int index = IndexOf(key);
            if (index == -1)
            {
                value = default;
                return false;
            }
            value = internalArray[index].Value;
            return true;
        }
        public TKey[] Keys()
        {
            TKey[] result = new TKey[count];

            for (int i = 0; i < count; i++)
                result[i] = internalArray[i].Key;
            return result;
        }
        public TValue[] Values()
        {
            TValue[] result = new TValue[count];

            for (int i = 0; i < count; i++)
                result[i] = internalArray[i].Value;
            return result;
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
            KeyValuePair<TKey, TValue>[] nextArray = new KeyValuePair<TKey, TValue>[currentLength];

            // Copiamos todo lo que hay en el array actual al nuevo
            for (int i = 0; i < count; i++)
                nextArray[i] = internalArray[i];

            // Reemplazamos el array actual por el nuevo
            internalArray = nextArray;
        }


        int IndexOf(TKey key)
        {
            for (int i = 0; i < count; i++)
            {
                if (internalArray[i].Key.Equals(key)) return i;
            }
            return -1;
        }
        //Esta funcion asume que ya fueron hechos los chequeos 
        void ExecuteAdd(TKey key, TValue value)
        {
            ValidateSize(count + 1);
            internalArray[count] = new KeyValuePair<TKey, TValue>(key, value);
            count++;
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
                yield return internalArray[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
