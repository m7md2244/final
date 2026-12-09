using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
    /// <summary>
    /// Generic circular singly linked list (Module 4).
    /// The last node points back to the first one, so Next() can rotate forever.
    /// Used to assign teller counters in round-robin order.
    /// </summary>
    public class CircularLinkedList<T> : IEnumerable<T>
    {
        private SinglyNode<T> tail;      // tail.Next is the head
        private SinglyNode<T> current;   // rotation pointer

        public int Count { get; private set; }

        // O(1)
        public void Add(T item)
        {
            SinglyNode<T> node = new SinglyNode<T>(item);
            if (tail == null)
            {
                node.Next = node;        // a single node points to itself
                tail = node;
                current = node;
            }
            else
            {
                node.Next = tail.Next;
                tail.Next = node;
                tail = node;
            }
            Count++;
        }

        /// <summary>Returns the item under the pointer and moves the pointer forward (wraps around). O(1)</summary>
        public T Next()
        {
            if (current == null)
                throw new InvalidOperationException("The list is empty.");

            T data = current.Data;
            current = current.Next;
            return data;
        }

        /// <summary>Looks at the item the next call to Next() will return.</summary>
        public T Peek()
        {
            if (current == null)
                throw new InvalidOperationException("The list is empty.");
            return current.Data;
        }

        /// <summary>One full turn around the circle, starting at the head.</summary>
        public IEnumerator<T> GetEnumerator()
        {
            if (tail == null)
                yield break;

            SinglyNode<T> node = tail.Next;
            for (int i = 0; i < Count; i++)
            {
                yield return node.Data;
                node = node.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
