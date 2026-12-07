using System;

/// <summary>
/// Binary Search Tree (Variant C requirement).
/// Used in Statistics to store wait times of passed cars.
/// Allows finding minimum wait, maximum wait, and ordered report.
/// </summary>
public class BSTNode<T> where T : IComparable<T>
{
    public T Key;
    public BSTNode<T> Left;
    public BSTNode<T> Right;

    public BSTNode(T key)
    {
        Key = key;
        Left = null;
        Right = null;
    }
}

public class BinarySearchTree<T> where T : IComparable<T>
{
    private BSTNode<T> root;
    private int count;

    public BinarySearchTree()
    {
        root = null;
        count = 0;
    }

    public int Count => count;
    public bool IsEmpty => count == 0;

    public void Insert(T key)
    {
        root = InsertRec(root, key);
        count++;
    }

    private BSTNode<T> InsertRec(BSTNode<T> node, T key)
    {
        if (node == null)
            return new BSTNode<T>(key);

        int cmp = key.CompareTo(node.Key);
        if (cmp < 0)
            node.Left = InsertRec(node.Left, key);
        else
            node.Right = InsertRec(node.Right, key); // allow duplicates to the right

        return node;
    }

    public bool Contains(T key)
    {
        return SearchRec(root, key) != null;
    }

    private BSTNode<T> SearchRec(BSTNode<T> node, T key)
    {
        if (node == null) return null;
        int cmp = key.CompareTo(node.Key);
        if (cmp == 0) return node;
        if (cmp < 0) return SearchRec(node.Left, key);
        return SearchRec(node.Right, key);
    }

    public bool Remove(T key)
    {
        int oldCount = count;
        root = RemoveRec(root, key);
        return count < oldCount;
    }

    private BSTNode<T> RemoveRec(BSTNode<T> node, T key)
    {
        if (node == null) return null;

        int cmp = key.CompareTo(node.Key);
        if (cmp < 0)
            node.Left = RemoveRec(node.Left, key);
        else if (cmp > 0)
            node.Right = RemoveRec(node.Right, key);
        else
        {
            count--;
            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;

            // two children → find inorder successor
            BSTNode<T> minNode = FindMinNode(node.Right);
            node.Key = minNode.Key;
            node.Right = RemoveRec(node.Right, minNode.Key);
            count++; // compensate the extra decrement
        }
        return node;
    }

    private BSTNode<T> FindMinNode(BSTNode<T> node)
    {
        while (node.Left != null)
            node = node.Left;
        return node;
    }

    public T Min()
    {
        if (root == null)
            throw new InvalidOperationException("Tree is empty");
        return FindMinNode(root).Key;
    }

    public T Max()
    {
        if (root == null)
            throw new InvalidOperationException("Tree is empty");
        BSTNode<T> node = root;
        while (node.Right != null)
            node = node.Right;
        return node.Key;
    }

    public void Clear()
    {
        root = null;
        count = 0;
    }

    public void InOrder(Action<T> action)
    {
        InOrderRec(root, action);
    }

    private void InOrderRec(BSTNode<T> node, Action<T> action)
    {
        if (node == null) return;
        InOrderRec(node.Left, action);
        action(node.Key);
        InOrderRec(node.Right, action);
    }

    public T[] ToSortedArray()
    {
        T[] arr = new T[count];
        int index = 0;
        InOrder(k => arr[index++] = k);
        return arr;
    }
}
