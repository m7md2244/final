using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
    /// <summary>Node of a doubly linked list (has Prev and Next).</summary>
    public class DoublyNode<T>
    {
        public T Data;
        public DoublyNode<T> Prev;
        public DoublyNode<T> Next;

        public DoublyNode(T data)
        {
            Data = data;
        }
    }

    /// <summary>
    /// Generic doubly linked list (Module 4).
    /// Used for the transaction history: new transactions are appended at the tail in O(1),
    /// the last one can be removed in O(1) (undo), and the history can be browsed
    /// forward and backward from any node.
    /// </summary>
    public class DoublyLinkedList<T> : IEnumerable<T>
    {
        private DoublyNode<T> first;
        private DoublyNode<T> last;

        public int Count { get; private set; }

        public DoublyNode<T> First
        {
            get { return first; }
        }

        public DoublyNode<T> Last
        {
            get { return last; }
        }

        // O(1)
        public void AddFirst(T item)
        {
            DoublyNode<T> node = new DoublyNode<T>(item);
            if (first == null)
            {
                first = node;
                last = node;
            }
            else
            {
                node.Next = first;
                first.Prev = node;
                first = node;
            }
            Count++;
        }

        // O(1)
        public void AddLast(T item)
        {
            DoublyNode<T> node = new DoublyNode<T>(item);
            if (last == null)
            {
                first = node;
                last = node;
            }
            else
            {
                node.Prev = last;
                last.Next = node;
                last = node;
            }
            Count++;
        }

        // O(1)
        public T RemoveLast()
        {
            if (last == null)
                throw new InvalidOperationException("The list is empty.");

            T data = last.Data;
            RemoveNode(last);
            return data;
        }

        // O(1)
        public T RemoveFirst()
        {
            if (first == null)
                throw new InvalidOperationException("The list is empty.");

            T data = first.Data;
            RemoveNode(first);
            return data;
        }

        // O(1) when the node is already known
        public void RemoveNode(DoublyNode<T> node)
        {
            if (node == null)
                return;

            if (node.Prev != null)
                node.Prev.Next = node.Next;
            else
                first = node.Next;

            if (node.Next != null)
                node.Next.Prev = node.Prev;
            else
                last = node.Prev;

            node.Prev = null;
            node.Next = null;
            Count--;
        }

        // O(n)
        public DoublyNode<T> FindNode(Predicate<T> match)
        {
            DoublyNode<T> current = first;
            while (current != null)
            {
                if (match(current.Data))
                    return current;
                current = current.Next;
            }
            return null;
        }

        public void Clear()
        {
            first = null;
            last = null;
            Count = 0;
        }

        /// <summary>Walks the list from the newest element to the oldest.</summary>
        public IEnumerable<T> Backward()
        {
            DoublyNode<T> current = last;
            while (current != null)
            {
                yield return current.Data;
                current = current.Prev;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            DoublyNode<T> current = first;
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
