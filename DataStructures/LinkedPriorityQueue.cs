using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
    /// <summary>
    /// Generic priority queue built on a sorted linked list.
    /// A higher priority number is served first; items with the same priority keep
    /// first-come-first-served order. Used for the teller queue (Normal / Priority / VIP customers).
    /// Enqueue is O(n) (sorted insertion), Dequeue and Peek are O(1).
    /// </summary>
    public class LinkedPriorityQueue<T> : IEnumerable<T>
    {
        private class PriorityNode
        {
            public T Data;
            public int Priority;
            public PriorityNode Next;
        }

        private PriorityNode front;

        public int Count { get; private set; }

        public bool IsEmpty
        {
            get { return front == null; }
        }

        public void Enqueue(T item, int priority)
        {
            PriorityNode node = new PriorityNode();
            node.Data = item;
            node.Priority = priority;

            // goes first if the queue is empty or it has a strictly higher priority than the front
            if (front == null || priority > front.Priority)
            {
                node.Next = front;
                front = node;
            }
            else
            {
                // skip every node with priority >= new priority (keeps FIFO among equals)
                PriorityNode current = front;
                while (current.Next != null && current.Next.Priority >= priority)
                    current = current.Next;

                node.Next = current.Next;
                current.Next = node;
            }
            Count++;
        }

        public T Dequeue()
        {
            if (front == null)
                throw new InvalidOperationException("The queue is empty.");

            T data = front.Data;
            front = front.Next;
            Count--;
            return data;
        }

        public T Peek()
        {
            if (front == null)
                throw new InvalidOperationException("The queue is empty.");
            return front.Data;
        }

        /// <summary>Enumerates in the order the items will be served.</summary>
        public IEnumerator<T> GetEnumerator()
        {
            PriorityNode current = front;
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
