using System.Collections.Generic;

namespace ParkingManagementSystem_WinForms.DataStructures
{
    // Queue: First In, First Out (FIFO), built with linked nodes.
    // head = next item to leave, tail = last item added.
    public class SimpleQueue<T>
    {
        private class Node
        {
            public T Data; // The data stored in this node
            public Node Next; // The next node in the queue

            public Node(T data)
            {
                Data = data; // Initialize the data
                Next = null; // Initialize the next node to null
            }
        }

        private Node head; // The first node in the queue (next to leave)
        private Node tail; // The last node in the queue (last added)

        public int Count { get; private set; } // 

        public void Enqueue(T item) 
        {
            Node newNode = new Node(item); // Create a new node with the given item

            if (tail == null) // If the queue is empty, set both head and tail to the new node
            {
                head = newNode; // Set head to the new node
                tail = newNode; // Set tail to the new node
            }
            else
            {
                tail.Next = newNode; // Link the new node to the end of the queue
                tail = newNode; // Update the tail to the new node
            }

            Count++; // Increment the count of items in the queue
        }

        public T Dequeue()
        {
            T value = head.Data; // Store the data from the head node
            head = head.Next; // Move the head to the next node in the queue

            if (head == null) // If the queue is now empty, set tail to null as well
                tail = null; // Set tail to null if the queue is empty

            Count--; // Decrement the count of items in the queue
            return value; // Return the data from the dequeued node
        }
         
        // From the first item in line to the last.
        public IEnumerable<T> Items() // Returns an enumerable collection of items in the queue
        {
            for (Node current = head; current != null; current = current.Next) // Iterate through the queue from head to tail
                yield return current.Data; // Yield each item's data in the queue
        }
    }
}
