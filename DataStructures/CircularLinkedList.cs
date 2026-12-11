using System;
using System.Collections;
using System.Collections.Generic;

namespace BankAccountManagementSystem.DataStructures
{
   
    public class CircularLinkedList<T> : IEnumerable<T>
    {
        private SinglyNode<T> tail;      
        private SinglyNode<T> current;   

        public int Count { get; private set; }

        // O(1)
        public void Add(T item)
        {
            SinglyNode<T> node = new SinglyNode<T>(item);
            if (tail == null)
            {
                node.Next = node;        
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

        public T Next()
        {
            if (current == null)
                throw new InvalidOperationException("The list is empty.");

            T data = current.Data;
            current = current.Next;
            return data;
        }

        public T Peek()
        {
            if (current == null)
                throw new InvalidOperationException("The list is empty.");
            return current.Data;
        }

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
