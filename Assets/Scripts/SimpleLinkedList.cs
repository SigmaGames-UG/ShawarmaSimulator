using ED262C;
using UnityEngine;
using System;
using UnityEngine.Assertions.Must;
public class SimpleLinkedList<T> : ISimpleList<T>
{
    //Cantidad de elementos guardados en el nodo
    int count = 0;
    //Referencias al primer y ultimo nodo
    LinkedNode<T> first = null;
    LinkedNode<T> last = null;

    public T this[int index]
    {
        get => GetNodeByIndex(index).value;
        set => GetNodeByIndex(index).value = value;
    }


    public int Count => count;

    public void Add(T item)
    {

        LinkedNode<T> newNode = new LinkedNode<T>(item);
        if (count == 0)
            first = newNode;
        else
        {
            newNode.prev = last;
            last.next = newNode;
        }
        last = newNode;
        count++;
    }

    public void AddRange(T[] items)
    {
        for (int i = 0; i < items.Length; i++)
        {
            Add(items[i]);
        }
    }

    public void Clear()
    {
        //Si borro el primero y el ultimo, no tengo nada referenciando al resto de la cadena
        //Por esto mismo se borra automaticamente.
        first = null;
        last = null;
        count = 0;

    }

    public bool Contains(T item)
    {
        return GetNodeByValue(item) != null;
    }

    public void Insert(int index, T item)
    {
        if (index == count)
        {
            Add(item);
            return;
        }
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Index is outside of list bounds");

        LinkedNode<T> newNode = new LinkedNode<T>(item);
        LinkedNode<T> currentNode = GetNodeByIndex(index);

        if (index == 0)
        {
            newNode.next = currentNode;
            currentNode.prev = newNode;
            first = newNode;
        }
        else
        {
            newNode.prev = currentNode.prev;
            newNode.next = currentNode;

            currentNode.prev.next = newNode;
            currentNode.prev = newNode;
        }

        count++;
    }

    public bool Remove(T item)
    {
        if (item == null) return false;
        LinkedNode<T> current = GetNodeByValue(item);
        if (current != null)
        {
            if (count == 1)
            {
                Clear();
                return true;
            }
            else if (current.Equals(last))
            {
                last.prev.next = null;
                last = last.prev;
            }
            else if (current.Equals(first))
            {
                first.next.prev = null;
                first = first.next;
            }
            else
            {
                RemoveAndReconnect(current);
            }
            count--;
            return true;
        }
        return false;

    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Index is outside of list bounds");
        if (count == 1)
        {
            Clear();
            return;
        }

        if (index == 0)
        {
            //tengo que asignarle al next del current, asignar first, y borrar
            first.next.prev = null;
            first = first.next;
        }
        else if (index == count - 1)
        {
            last.prev.next = null;
            last = last.prev;
        }
        else
        {
            RemoveAndReconnect(GetNodeByIndex(index));
        }

        count--;
    }

    public void RemoveRange(int index, int count)
    {
        if (index < 0 || index >= this.count)
            throw new ArgumentOutOfRangeException("Index is outside of bounds");

        if (index + count > this.count)
            throw new ArgumentException("Offset and remove count exceed the last element on the list");
        //Primero agarramos el index-1 y el index+count y los conectamos
        if (index == 0 && count == this.count)
        {
            Clear();
            return;
        }
        if (count == 1)
        {
            RemoveAt(index);
        }

        LinkedNode<T> firstToRemove = GetNodeByIndex(index - 1);
        LinkedNode<T> lastToRemove = firstToRemove;
        for (int i = 0; i < count; i++)
        {
            lastToRemove = lastToRemove.next;
        }
        if (firstToRemove == first)
        {
            first = lastToRemove.next;
            first.prev = null;
        }
        else if (lastToRemove == last)
        {
            last = firstToRemove.prev;
            last.next = null;
        }
        else
        {
            firstToRemove.prev.next = lastToRemove.next;
            lastToRemove.next.prev = firstToRemove.prev;
        }

        this.count -= count;
    }

    public T[] ToArray()
    {
        T[] result = new T[count];
        LinkedNode<T> current = first;
        for (int i = 0; i < count; i++)
        {
            result[i] = current.value;
            current = current.next;
        }
        return result;
    }
    private LinkedNode<T> GetNodeByIndex(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Index is outside of list bounds");
        LinkedNode<T> current;
        if (index <= count / 2)
        {
            //Empezamos por el primero
            current = first;
            //Vamos pasando por el siguiente del siguiente hasta llegar al indice
            for (int i = 0; i < index; i++)
                current = current.next;
        }
        else
        {
            //Empezamos por el ultimo
            current = last;
            //Vamos pasando por el anterior del anterior hasta llegar al indice
            for (int i = count - 1; i > index; i--)
                current = current.prev;

        }
        return current;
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
    private void RemoveAndReconnect(LinkedNode<T> nodeToRemove)
    {
        nodeToRemove.next.prev = nodeToRemove.prev;
        nodeToRemove.prev.next = nodeToRemove.next;
        nodeToRemove = null;
    }
}
