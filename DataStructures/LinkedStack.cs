using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
  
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
