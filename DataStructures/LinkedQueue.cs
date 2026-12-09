using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
    /// <summary>
    /// Generic queue (FIFO) built on linked nodes (Module 5).
    /// Used for the "recent activity" feed: new events are enqueued and the oldest is dequeued
    /// when the feed is full. Enqueue and Dequeue are O(1).
    /// </summary>
    public class LinkedQueue<T> : IEnumerable<T>
    {
        private SinglyNode<T> front;
        private SinglyNode<T> rear;

        public int Count { get; private set; }

        public bool IsEmpty
        {
            get { return front == null; }
        }

        public void Enqueue(T item)
        {
            SinglyNode<T> node = new SinglyNode<T>(item);
            if (rear == null)
            {
                front = node;
                rear = node;
            }
            else
            {
                rear.Next = node;
                rear = node;
            }
            Count++;
        }

        public T Dequeue()
        {
            if (front == null)
                throw new InvalidOperationException("The queue is empty.");

            T data = front.Data;
            front = front.Next;
            if (front == null)
                rear = null;
            Count--;
            return data;
        }

        public T Peek()
        {
            if (front == null)
                throw new InvalidOperationException("The queue is empty.");
            return front.Data;
        }

        public void Clear()
        {
            front = null;
            rear = null;
            Count = 0;
        }

        /// <summary>Enumerates from the front (oldest) to the rear (newest).</summary>
        public IEnumerator<T> GetEnumerator()
        {
            SinglyNode<T> current = front;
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
