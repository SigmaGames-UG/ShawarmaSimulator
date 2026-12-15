using UnityEngine;
using ED262C;
using System;
public class AVL<T> : BST<T> where T : IComparable
{
    TreeNode<T> RotateRight(TreeNode<T> y)
    {
        TreeNode<T> x = y.Left;
        TreeNode<T> t2 = x.Right;

        x.Right = y;
        y.Left = t2;

        return x;
    }
    TreeNode<T> RotateLeft(TreeNode<T> x)
    {
        TreeNode<T> y = x.Right;
        TreeNode<T> t2 = y.Left;

        y.Left = x;
        x.Right = t2;

        return y;
    }
    TreeNode<T> RotateRightLeft(TreeNode<T> node)
    {
        node.Right = RotateRight(node.Right);
        return RotateLeft(node);
    }
    TreeNode<T> RotateLeftRight(TreeNode<T> node)
    {
        node.Left = RotateLeft(node.Left);
        return RotateRight(node);
    }
    TreeNode<T> RebalanceNode(TreeNode<T> node)
    {
        int bf = GetNodeBalanceFactor(node);
        if (bf > 1)
        {
            if (GetNodeBalanceFactor(node.Left) >= 0)
                return RotateRight(node);
            else return RotateLeftRight(node);
        }
        else if (bf < -1)
        {
            if (GetNodeBalanceFactor(node.Right) <= 0)
                return RotateLeft(node);
            else return RotateRightLeft(node);
        }
        return node;
    }
    protected override TreeNode<T> InsertRecursive(TreeNode<T> current, T value) => RebalanceNode(base.InsertRecursive(current, value));
    protected override TreeNode<T> RemoveRecursive(TreeNode<T> current, T value) => RebalanceNode(base.RemoveRecursive(current, value));

    public override void Insert(T value)
    {
        root = InsertRecursive(root, value);
    }
    public override void Remove(T value)
    {
        root = RemoveRecursive(root, value);
    }
}
