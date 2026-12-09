using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
    /// <summary>Node of a singly linked list.</summary>
    public class SinglyNode<T>
    {
        public T Data;
        public SinglyNode<T> Next;

        public SinglyNode(T data)
        {
            Data = data;
            Next = null;
        }
    }

    /// <summary>
    /// Generic singly linked list (Module 4).
    /// Used by the bank to store customers and accounts, so the system has no fixed size limit.
    /// AddLast is O(1) because a tail pointer is kept; search/remove are O(n).
    /// </summary>
    public class SinglyLinkedList<T> : IEnumerable<T>
    {
        private SinglyNode<T> head;
        private SinglyNode<T> tail;

        public int Count { get; private set; }

        public bool IsEmpty
        {
            get { return Count == 0; }
        }

        public SinglyNode<T> Head
        {
            get { return head; }
        }

        // O(1)
        public void AddFirst(T item)
        {
            SinglyNode<T> node = new SinglyNode<T>(item);
            node.Next = head;
            head = node;
            if (tail == null)
                tail = node;
            Count++;
        }

        // O(1)
        public void AddLast(T item)
        {
            SinglyNode<T> node = new SinglyNode<T>(item);
            if (head == null)
            {
                head = node;
                tail = node;
            }
            else
            {
                tail.Next = node;
                tail = node;
            }
            Count++;
        }

        // O(n): removes the first element that matches the condition
        public bool Remove(Predicate<T> match)
        {
            SinglyNode<T> prev = null;
            SinglyNode<T> current = head;

            while (current != null)
            {
                if (match(current.Data))
                {
                    if (prev == null)
                        head = current.Next;
                    else
                        prev.Next = current.Next;

                    if (current == tail)
                        tail = prev;

                    Count--;
                    return true;
                }
                prev = current;
                current = current.Next;
            }
            return false;
        }

        // O(n) iterative search
        public T Find(Predicate<T> match)
        {
            SinglyNode<T> current = head;
            while (current != null)
            {
                if (match(current.Data))
                    return current.Data;
                current = current.Next;
            }
            return default(T);
        }

        public bool Contains(Predicate<T> match)
        {
            SinglyNode<T> current = head;
            while (current != null)
            {
                if (match(current.Data))
                    return true;
                current = current.Next;
            }
            return false;
        }

        // ---------- Recursive operations (Module 6) ----------

        /// <summary>Recursive search: checks the node, then recurses on the rest of the list.</summary>
        public T FindRecursive(Predicate<T> match)
        {
            return FindRecursive(head, match);
        }

        private static T FindRecursive(SinglyNode<T> node, Predicate<T> match)
        {
            if (node == null)                 // base case: end of list, not found
                return default(T);
            if (match(node.Data))             // base case: found
                return node.Data;
            return FindRecursive(node.Next, match);
        }

        /// <summary>Recursive sum of a decimal value (for example the total of all balances).</summary>
        public decimal SumRecursive(Func<T, decimal> selector)
        {
            return SumRecursive(head, selector);
        }

        private static decimal SumRecursive(SinglyNode<T> node, Func<T, decimal> selector)
        {
            if (node == null)                 // base case
                return 0m;
            return selector(node.Data) + SumRecursive(node.Next, selector);
        }

        /// <summary>Recursive count of the elements that satisfy a condition.</summary>
        public int CountRecursive(Predicate<T> match)
        {
            return CountRecursive(head, match);
        }

        private static int CountRecursive(SinglyNode<T> node, Predicate<T> match)
        {
            if (node == null)                 // base case
                return 0;
            int self = match(node.Data) ? 1 : 0;
            return self + CountRecursive(node.Next, match);
        }

        public void Clear()
        {
            head = null;
            tail = null;
            Count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            SinglyNode<T> current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
