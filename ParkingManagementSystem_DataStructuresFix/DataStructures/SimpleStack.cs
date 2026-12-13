using System.Collections.Generic;

namespace ParkingManagementSystem_WinForms.DataStructures
{
    // Stack: Last In, First Out (LIFO)
    public class SimpleStack<T> // A simple implementation of a stack data structure
    {
        private List<T> items = new List<T>(); // A list to store the elements of the stack

        public int Count // A property to get the number of elements in the stack
        {
            get { return items.Count; } // Return the count of items in the stack
        }

        public void Push(T item) // Method to add a new item to the top of the stack
        {
            items.Add(item); // Add the new item to the end of the list, which represents the top of the stack
        }

        public T Pop() // Method to remove and return the item from the top of the stack
        {
            T lastItem = items[items.Count - 1]; // Store the last item in the list, which represents the top of the stack
            items.RemoveAt(items.Count - 1); // Remove the last item from the list, effectively popping it off the stack
            return lastItem; // Return the item that was removed from the top of the stack
        }

        // From the newest item (top of the stack) to the oldest.
        public IEnumerable<T> Items() // Method to return an enumerable collection of items in the stack, from top to bottom
        {
            for (int i = items.Count - 1; i >= 0; i--) // Iterate through the list in reverse order, starting from the last item (top of the stack) to the first item (bottom of the stack)
                yield return items[i]; // Yield each item in the stack, starting from the top and moving to the bottom
        }
    }
}
