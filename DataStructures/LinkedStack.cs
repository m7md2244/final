using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
    /// <summary>
    /// Generic stack (LIFO) built on linked nodes (Module 5).
    /// Used for the Undo feature: every new operation is pushed, Undo pops the latest one.
    /// Push, Pop and Peek are all O(1).
    /// </summary>
    public class LinkedStack<T> : IEnumerable<T>
    {
        private SinglyNode<T> top;

        public int Count { get; private set; }

        public bool IsEmpty
        {
            get { return top == null; }
        }

        public void Push(T item)
        {
            SinglyNode<T> node = new SinglyNode<T>(item);
            node.Next = top;
            top = node;
            Count++;
        }

        public T Pop()
        {
            if (top == null)
                throw new InvalidOperationException("The stack is empty.");

            T data = top.Data;
            top = top.Next;
            Count--;
            return data;
        }

        public T Peek()
        {
            if (top == null)
                throw new InvalidOperationException("The stack is empty.");
            return top.Data;
        }

        public void Clear()
        {
            top = null;
            Count = 0;
        }

        /// <summary>Enumerates from the top of the stack down to the bottom.</summary>
        public IEnumerator<T> GetEnumerator()
        {
            SinglyNode<T> current = top;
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
