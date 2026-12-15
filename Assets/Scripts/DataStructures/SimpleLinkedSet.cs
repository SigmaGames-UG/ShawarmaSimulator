using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ED262C
{
    public class SimpleLinkedSet<T> : ISimpleSet<T>
    {
        int count = 0;
        LinkedNode<T> first = null;
        LinkedNode<T> last = null;

        public int Count => count;

        public bool IsEmpty => count == 0;

        public SimpleLinkedSet() { }
        public SimpleLinkedSet(ISimpleSet<T> original)
        {
            T[] originalArray = original.ToArray();
            for (int i = 0; i < originalArray.Length; i++)
            {
                Add(originalArray[i]);
            }
        }
        public bool Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            if (Contains(item)) return false;

            LinkedNode<T> newnode = new LinkedNode<T>(item);

            if (count == 0)
                first = newnode;
            else
            {
                newnode.prev = last;
                last.next = newnode;
            }
            last = newnode;
            count++;
            return true;
        }
        public bool Remove(T item)
        {
            LinkedNode<T> current = GetNodeByValue(item);
            if (current == null) return false;
            if (count == 1)
            {
                Clear();
                return true;
            }
            else if (current == first)
            {
                first = first.next;
                first.prev = null;
            }
            else if (current == last)
            {
                last = last.prev;
                last.next = null;
            }
            else
            {
                current.prev.next = current.next;
                current.next.prev = current.prev;
            }
            count--;
            return true;
        }
        public bool Contains(T item) => GetNodeByValue(item) != null;
        public void Clear()
        {
            first = null;
            last = null;
            count = 0;
        }

        public T[] ToArray()
        {
            T[] array = new T[count];
            LinkedNode<T> current = first;
            for (int i = 0; i < count; i++)
            {
                array[i] = current.value;
                current = current.next;
            }
            return array;
        }
        public ISimpleSet<T> UnionWith(ISimpleSet<T> other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            ISimpleSet<T> result = new SimpleLinkedSet<T>(other);

            LinkedNode<T> current = first;
            while (current != null)
            {
                result.Add(current.value);
                current = current.next;
            }
            return result;
        }
        public ISimpleSet<T> IntersectWith(ISimpleSet<T> other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            ISimpleSet<T> result = new SimpleLinkedSet<T>();

            LinkedNode<T> current = first;
            while (current != null)
            {
                if (other.Contains(current.value))
                    result.Add(current.value);
                current = current.next;
            }
            return result;
        }
        public ISimpleSet<T> DifferenceWith(ISimpleSet<T> other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            ISimpleSet<T> result = new SimpleArraySet<T>();
            LinkedNode<T> current = first;
            while (current != null)
            {
                if (!other.Contains(current.value))
                    result.Add(current.value);
                current = current.next;
            }
            return result;
        }
        private LinkedNode<T> GetNodeByValue(T value)
        {
            LinkedNode<T> current = first;
            if (current.value.Equals(value))
                return current;
            while (current != null)
            {
                if (current.value.Equals(value)) return current;
                current = current.next;
            }
            return null;
        }

        public IEnumerator<T> GetEnumerator()
        {
            LinkedNode<T> current = first;
            while (current != null)
            {
                yield return current.value;
                current = current.next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

}
