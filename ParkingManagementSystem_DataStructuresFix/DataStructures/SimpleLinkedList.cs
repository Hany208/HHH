using System.Collections.Generic;

namespace ParkingManagementSystem_WinForms.DataStructures
{
    // Singly Linked List
    public class SimpleLinkedList<T> // A simple implementation of a singly linked list data structure
    {
        private class Node // A private class representing a node in the linked list
        {
            public T Data; // The data stored in this node
            public Node Next; // The next node in the linked list

            public Node(T data) // Constructor to initialize a node with the given data
            {
                Data = data; // Initialize the data
                Next = null; // Initialize the next node to null
            }
        }

        private Node head; // The first node in the linked list
        private Node tail; // The last node in the linked list

        public int Count { get; private set; } // The number of items in the linked list

        public void Add(T item) //  Method to add an item to the end of the linked list
        {
            Node newNode = new Node(item); // Create a new node with the given item

            if (head == null) // If the list is empty, set both head and tail to the new node 
            {
                head = newNode; // If the list is empty, set both head and tail to the new node
                tail = newNode; // Set tail to the new node
            }
            else
            {
                tail.Next = newNode; // Link the new node to the end of the list
                tail = newNode; //  Update the tail to the new node
            }

            Count++;
        }

        // Walks the list once from head to tail: O(n) for the whole loop.
        public IEnumerable<T> Items()
        {
            for (Node current = head; current != null; current = current.Next) // Iterate through the linked list from head to tail
                yield return current.Data; // Yield each item's data in the linked list
        }
    }
}
