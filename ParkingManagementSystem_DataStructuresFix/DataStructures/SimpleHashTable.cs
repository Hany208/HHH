namespace ParkingManagementSystem_WinForms.DataStructures
{
    // A simple hash table using arrays and linear probing.
    // Each slot has a state: 0 = empty, 1 = used, 2 = deleted (tombstone).
    public class SimpleHashTable<T> // A simple hash table implementation using arrays and linear probing for collision resolution.
    {
        private string[] keys; // Array to store the keys
        private T[] values;// Array to store the corresponding values
        private int[] state; // Array to store the state of each slot: 0 = empty, 1 = used, 2 = deleted (tombstone)
        private int size; // The size of the hash table

        public SimpleHashTable(int capacity) // Constructor to initialize the hash table with a specified capacity
        {
            size = capacity;  // Set the size of the hash table
            keys = new string[size]; // Initialize the keys array
            values = new T[size]; // Initialize the values array
            state = new int[size]; // Initialize the state array
        }

        private int GetIndex(string key) // Method to compute the index for a given key using a simple hash function
        {
            int hash = 0; // Initialize the hash value

            for (int i = 0; i < key.Length; i++) // Iterate through each character in the key
                hash = (hash * 31 + key[i]) % size; // Compute the hash value using a simple polynomial rolling hash function

            return hash; // Return the computed index for the key
        }

        public void Add(string key, T value) // Method to add a key-value pair to the hash table
        {
            int index = GetIndex(key); // Compute the index for the given key

            for (int i = 0; i < size; i++) // Linear probing to find an empty or deleted slot
            {
                if (state[index] != 1 || keys[index] == key) // If the slot is empty or already contains the key, insert/update the value
                {
                    keys[index] = key; // Store the key in the keys array
                    values[index] = value; // Store the value in the values array
                    state[index] = 1; // Mark the slot as used
                    return; // Exit the method after adding/updating the key-value pair
                }

                index = (index + 1) % size; // Move to the next index in a circular manner
            }
        }

        public bool Find(string key, out T value) // Method to find a value by its key in the hash table
        {
            int index = GetIndex(key); // Compute the index for the given key

            for (int i = 0; i < size; i++) // Linear probing to search for the key
            {
                if (state[index] == 0) //  empty slot: key does not exist  
                    break;                       // empty slot: key does not exist

                if (state[index] == 1 && keys[index] == key) // used slot with matching key: return the value
                {
                    value = values[index]; // Set the output parameter to the found value
                    return true; // Return true indicating the key was found
                }

                index = (index + 1) % size;      // used by another key or deleted: keep searching
            }

            value = default(T); // Set the output parameter to the default value of T if the key was not found
            return false; // Return false indicating the key was not found
        }

        public void Remove(string key) // Method to remove a key-value pair from the hash table
        {
            int index = GetIndex(key); // Compute the index for the given key

            for (int i = 0; i < size; i++) // Linear probing to search for the key to remove
            {
                if (state[index] == 0) // empty slot: key does not exist
                    return;

                if (state[index] == 1 && keys[index] == key) // used slot with matching key: mark as deleted
                {
                    state[index] = 2;            // mark as deleted instead of emptying it
                    keys[index] = null; // clear the key
                    values[index] = default(T); // clear the value
                    return;
                }

                index = (index + 1) % size; // used by another key or deleted: keep searching
            }
        }
    }
}
