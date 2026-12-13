using System.Collections.Generic;

namespace ParkingManagementSystem_WinForms.DataStructures
{
    // Min Heap: the smallest available parking number comes first.
    public class SimpleMinHeap // A simple implementation of a min-heap data structure
    {
        private List<int> items = new List<int>(); // A list to store the elements of the heap

        public int Count // A property to get the number of elements in the heap
        {
            get { return items.Count; } // Return the count of items in the heap
        }

        public void Insert(int value) // Method to insert a new value into the heap
        {
            items.Add(value); // Add the new value to the end of the list
            int current = items.Count - 1; // Get the index of the newly added element

            while (current > 0) //  While the current index is not the root of the heap
            {
                int parent = (current - 1) / 2; // Calculate the index of the parent node

                if (items[parent] <= items[current]) // If the parent is less than or equal to the current node, the heap property is satisfied
                    break;

                int temp = items[parent]; // Swap the current node with its parent to maintain the heap property
                items[parent] = items[current]; // Swap the parent with the current node
                items[current] = temp; // Swap the current node with its parent

                current = parent; // Move up to the parent index and continue checking the heap property
            }
        }

        public int RemoveMin() // Method to remove and return the minimum value (root) from the heap
        {
            int result = items[0]; // Store the minimum value (root) to return later
            int last = items[items.Count - 1]; // Store the last element in the heap to replace the root
            items.RemoveAt(items.Count - 1); // Remove the last element from the heap

            if (items.Count > 0) // If there are still elements in the heap after removing the last element
            {
                items[0] = last; // Replace the root with the last element
                Heapify(0); // Call the Heapify method to restore the heap property starting from the root
            }

            return result; // Return the minimum value that was removed from the heap
        }

        private void Heapify(int index) // Method to restore the heap property starting from a given index
        {
            while (true) // Loop indefinitely until the heap property is restored
            {
                int left = index * 2 + 1; // Calculate the index of the left child
                int right = index * 2 + 2; // Calculate the index of the right child
                int smallest = index; // Assume the current index is the smallest

                if (left < items.Count && items[left] < items[smallest]) // If the left child exists and is smaller than the current smallest, update the smallest index
                    smallest = left; // Update the smallest index to the left child

                if (right < items.Count && items[right] < items[smallest]) // If the right child exists and is smaller than the current smallest, update the smallest index
                    smallest = right; // Update the smallest index to the right child

                if (smallest == index) // If the smallest index is still the current index, the heap property is satisfied, so break out of the loop
                    break;

                int temp = items[index]; // Swap the current index with the smallest child to restore the heap property
                items[index] = items[smallest]; // Swap the current index with the smallest child
                items[smallest] = temp; // Swap the smallest child with the current index

                index = smallest; // Move down to the smallest child index and continue checking the heap property
            }
        }
    }
}
