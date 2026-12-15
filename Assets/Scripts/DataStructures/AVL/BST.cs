using UnityEngine;
using ED262C;
using System;
public class BST<T> where T : IComparable
{
    int count = 0;
    public int Count { get => count; }
    protected TreeNode<T> root = null;
    public bool IsEmpty { get => Count == 0; }
    public int Height { get => GetNodeHeight(root); }
    public int BalanceFactor { get => GetNodeBalanceFactor(root); }

    public virtual void Insert(T value)
    {
        root = InsertRecursive(root, value);
    }
    //Recibe un nodo/posicion, devuelve el nodo que deberia quedar en esa posicion
    protected virtual TreeNode<T> InsertRecursive(TreeNode<T> current, T value)
    {
        //Chequear si el nodo es null
        //Caso base: Creamos y devolvemos un nuevo nodo

        if (current == null)
        {
            count++;
            return new TreeNode<T>(value);
        }

        //Usamos una comparación para saber si el valor es "Mayor" o "menor"
        int comparison = value.CompareTo(current.Value);

        //Si es menor, recursion a la izquierda
        if (comparison < 0)
            current.Left = InsertRecursive(current.Left, value);
        //Si es mayor-igual, recursion a la derecha
        if (comparison >= 0)
            current.Right = InsertRecursive(current.Right, value);

        //Devolvemos el mismo nodo que recibimos
        return current;

    }
    public virtual void Remove(T value)
    {
        root = RemoveRecursive(root, value);
    }
    protected virtual TreeNode<T> RemoveRecursive(TreeNode<T> current, T value)
    {
        if (current == null)
        {
            return null;
        }
        int comparison = value.CompareTo(current.Value);

        if (comparison == 0)
        {

            //Caso 1: No tiene hijos -> REtorna null
            if (current.Left == null || current.Right == null)
            {
                count--;
                if (current.Left == null && current.Right == null)
                    return null;
                else if (current.Right == null)
                    return current.Left;
                else if (current.Left == null)
                    return current.Right;
            }
            else
            {
                TreeNode<T> succesor = FindMinChild(current.Right);
                current.Value = succesor.Value;
                current.Right = RemoveRecursive(current.Right, succesor.Value);
            }

        }

        if (comparison < 0)
            current.Left = RemoveRecursive(current.Left, value);
        if (comparison > 0)
            current.Right = RemoveRecursive(current.Right, value);

        return current;
    }
    private TreeNode<T> FindMinChild(TreeNode<T> current)
    {
        while (current.Left != null)
            current = current.Left;
        return current;
    }
    public bool Contains(T value)
    {
        return ContainsRecursive(root, value);
    }
    private bool ContainsRecursive(TreeNode<T> current, T value)
    {
        if (current == null) return false;


        int comparison = value.CompareTo(current.Value);

        if (comparison < 0)
            return ContainsRecursive(current.Left, value);
        if (comparison > 0)
            return ContainsRecursive(current.Right, value);

        return true;
    }

    //AVL
    protected int GetNodeHeight(TreeNode<T> node)
    {
        if (node == null) return -1;
        return 1 + Mathf.Max(GetNodeHeight(node.Left), GetNodeHeight(node.Right));
    }
    protected int GetNodeBalanceFactor(TreeNode<T> node)
    {
        return GetNodeHeight(node.Left) - GetNodeHeight(node.Right);
    }




    //DFS(pre, in ,post order)
    public void PreOrder()
    {
        PreOrderRecursive(root);
    }
    private void PreOrderRecursive(TreeNode<T> current)
    {
        //Por ahora no lo vamos a usar
        if (current == null) return;

        Debug.Log(current.Value.ToString());
        PreOrderRecursive(current.Left);
        PreOrderRecursive(current.Right);

    }
    public ISimpleList<T> InOrder(bool descending = false)
    {
        ISimpleList<T> result = new SimpleArrayList<T>(count);
        InOrderRecursive(root, result, descending);
        return result;
    }
    private void InOrderRecursive(TreeNode<T> current, ISimpleList<T> result, bool descending)
    {
        if (current == null) return;


        InOrderRecursive(descending ? current.Right : current.Left, result, descending);
        result.Add(current.Value);
        //Debug.Log(current.Value.ToString());
        InOrderRecursive(descending ? current.Left : current.Right, result, descending);

    }
    public void PostOrder()
    {
        PostOrderRecursive(root);
    }
    private void PostOrderRecursive(TreeNode<T> current)
    {
        //Por ahora no lo vamos a usar
        if (current == null) return;


        PostOrderRecursive(current.Left);
        PostOrderRecursive(current.Right);
        Debug.Log(current.Value.ToString());

    }
    public ISimpleList<T> LevelOrder()
    {
        ISimpleList<T> result = new SimpleArrayList<T>(count);
        SimpleLinkedQueue<TreeNode<T>> queue = new SimpleLinkedQueue<TreeNode<T>>();

        queue.Enqueue(root);
        while (queue.Count > 0)
        {
            TreeNode<T> current = queue.Dequeue();
            result.Add(current.Value);
            queue.Enqueue(current.Left);
            queue.Enqueue(current.Right);
        }
        return result;
    }
}
