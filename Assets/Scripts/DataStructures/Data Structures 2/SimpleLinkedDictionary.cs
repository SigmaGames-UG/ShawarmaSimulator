using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ED262C
{
    public class SimpleLinkedDictionary<TKey, TValue> : ISimpleDictionary<TKey, TValue>
    {
        DictionaryNode<TKey, TValue> first;
        DictionaryNode<TKey, TValue> last;
        int count = 0;

        public TValue this[TKey key]
        {
            get
            {
                if (key == null) throw new System.ArgumentNullException("Key cannot be null");
                DictionaryNode<TKey, TValue> node = GetNodeByKey(key);
                if (node == null) throw new KeyNotFoundException();
                return node.value;
            }
            set
            {
                if (key == null) throw new System.ArgumentNullException("Key cannot be null");
                DictionaryNode<TKey, TValue> node = GetNodeByKey(key);
                if (node == null) ExecuteAdd(key, value);
                else node.value = value;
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
            first = null;
            last = null;
            count = 0;
        }

        public bool ContainsKey(TKey key)
        {
            if (key == null) throw new System.ArgumentNullException("Key is null");
            return GetNodeByKey(key) != null;
        }

        public TKey[] Keys()
        {
            TKey[] result = new TKey[count];
            DictionaryNode<TKey, TValue> current = first;
            for (int i = 0; current != null; i++)
            {
                result[i] = current.key;
                current = current.next;
            }
            return result;
        }

        public bool Remove(TKey key)
        {
            if (key == null) throw new System.ArgumentNullException("Key cannot be null");

            if (first == null) return false;
            if (first.key.Equals(key))
            {
                first = first.next;
                if (first == null) last = null;
                count--;
                return true;
            }

            DictionaryNode<TKey, TValue> current = first;
            while (current.next != null)
            {
                if (current.next.key.Equals(key))
                {
                    if (current.next == last) last = current;
                    current.next = current.next.next;
                    count--;
                    return true;
                }
                current = current.next;
            }
            return false;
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
            DictionaryNode<TKey, TValue> node = GetNodeByKey(key);
            if (node == null)
            {
                value = default;
                return false;
            }
            value = node.value;
            return true;
        }

        public TValue[] Values()
        {
            TValue[] result = new TValue[count];
            DictionaryNode<TKey, TValue> current = first;
            for (int i = 0; current != null; i++)
            {
                result[i] = current.value;
                current = current.next;
            }
            return result;
        }
        private DictionaryNode<TKey, TValue> GetNodeByKey(TKey key)
        {
            DictionaryNode<TKey, TValue> current = first;
            while (current != null)
            {
                if (current.key.Equals(key)) return current;
                current = current.next;
            }
            return null;
        }
        private void ExecuteAdd(TKey key, TValue value)
        {
            DictionaryNode<TKey, TValue> newNode = new DictionaryNode<TKey, TValue>(key, value);
            if (first == null) first = newNode;
            else last.next = newNode;
            last = newNode;

            count++;
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            DictionaryNode<TKey, TValue> current = first;
            while (current != null)
            {
                yield return new KeyValuePair<TKey, TValue>(current.key, current.value);
                current = current.next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
