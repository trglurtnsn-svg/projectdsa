using System;

/// <summary>
/// Unit tests for the three required data structures.
/// Each structure has 5+ tests including boundary cases.
/// </summary>
public static class Tests
{
    public static void RunAll()
    {
        Console.WriteLine("========== DATA STRUCTURE TESTS ==========\n");
        TestCircularQueue();
        TestLinkedList();
        TestBST();
        Console.WriteLine("========== ALL TESTS FINISHED ==========\n");
    }

    static void Check(bool condition, string msg)
    {
        Console.WriteLine(condition ? $"  [PASS] {msg}" : $"  [FAIL] {msg}");
    }

    // ---------- Circular Queue ----------
    static void TestCircularQueue()
    {
        Console.WriteLine("--- CircularQueue ---");
        var q = new CircularQueue<int>(5);

        // 1. Empty dequeue
        bool threw = false;
        try { q.Dequeue(); } catch { threw = true; }
        Check(threw, "1. Dequeue on empty throws");

        // 2. Enqueue + Peek
        q.Enqueue(10);
        Check(q.Peek() == 10 && q.Count == 1, "2. Enqueue and Peek");

        // 3. FIFO order
        q.Enqueue(20);
        q.Enqueue(30);
        Check(q.Dequeue() == 10, "3a. FIFO first");
        Check(q.Dequeue() == 20, "3b. FIFO second");

        // 4. Full queue
        q.Clear();
        for (int i = 0; i < 5; i++) q.Enqueue(i);
        Check(q.IsFull, "4a. Becomes full");
        threw = false;
        try { q.Enqueue(99); } catch { threw = true; }
        Check(threw, "4b. Enqueue on full throws");

        // 5. Circular wrap
        q.Dequeue();
        q.Enqueue(50);
        Check(q.Count == 5, "5a. Wrap-around count");
        Check(q.Dequeue() == 1, "5b. Correct order after wrap");

        // 6. Clear
        q.Clear();
        Check(q.IsEmpty && q.Count == 0, "6. Clear works");
        Console.WriteLine();
    }

    // ---------- Linked List ----------
    static void TestLinkedList()
    {
        Console.WriteLine("--- LinkedList ---");
        var list = new LinkedList<string>();

        // 1. Remove from empty
        Check(!list.Remove("x"), "1. Remove from empty returns false");

        // 2. Add order
        list.AddLast("A");
        list.AddLast("B");
        list.AddFirst("Z");
        var arr = list.ToArray();
        Check(arr[0] == "Z" && arr[1] == "A" && arr[2] == "B", "2. Order is Z A B");

        // 3. Contains
        Check(list.Contains("A") && !list.Contains("X"), "3. Contains works");

        // 4. Remove middle
        Check(list.Remove("A"), "4a. Remove existing");
        Check(!list.Contains("A") && list.Count == 2, "4b. Removed correctly");

        // 5. RemoveFirst
        string first = list.RemoveFirst();
        Check(first == "Z" && list.Count == 1, "5. RemoveFirst returns Z");

        // 6. Clear
        list.Clear();
        Check(list.IsEmpty, "6. Clear works");
        Console.WriteLine();
    }

    // ---------- BST ----------
    static void TestBST()
    {
        Console.WriteLine("--- BinarySearchTree ---");
        var tree = new BinarySearchTree<int>();

        // 1. Empty Min
        bool threw = false;
        try { tree.Min(); } catch { threw = true; }
        Check(threw, "1. Min on empty throws");

        // 2. Insert + Contains
        int[] values = { 50, 30, 70, 20, 40, 60, 80 };
        foreach (int v in values) tree.Insert(v);
        Check(tree.Count == 7, "2a. Count after inserts");
        Check(tree.Contains(40) && !tree.Contains(99), "2b. Contains");

        // 3. Min / Max
        Check(tree.Min() == 20, "3a. Min is 20");
        Check(tree.Max() == 80, "3b. Max is 80");

        // 4. Sorted order
        int[] sorted = tree.ToSortedArray();
        bool ok = true;
        for (int i = 1; i < sorted.Length; i++)
            if (sorted[i] < sorted[i - 1]) ok = false;
        Check(ok && sorted[0] == 20, "4. In-order is sorted");

        // 5. Remove leaf
        Check(tree.Remove(20), "5a. Remove leaf");
        Check(!tree.Contains(20) && tree.Count == 6, "5b. Leaf gone");

        // 6. Remove with two children
        Check(tree.Remove(30), "6a. Remove node with children");
        Check(!tree.Contains(30) && tree.Contains(40), "6b. Structure ok");

        // 7. Remove missing
        Check(!tree.Remove(999), "7. Remove missing returns false");

        // 8. Clear
        tree.Clear();
        Check(tree.IsEmpty, "8. Clear works");
        Console.WriteLine();
    }
}
