using UnityEngine;
namespace ED262C
{
    public class TreeNode<T>
    {
        public T Value;
        public TreeNode<T> Left = null;
        public TreeNode<T> Right = null;
        public TreeNode(T value) => Value = value;
    }
}
