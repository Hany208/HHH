using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ParkingManagementSystem_WinForms.Models;
using ParkingManagementSystem_WinForms.DataStructures;

namespace ParkingManagementSystem_WinForms.Services
{
    public class ParkingManager
    {
        public ParkingSpot[] Spots; // Array of parking spots, indexed from 0 to capacity-1. Each spot has a number (1-based) and may contain a parked car.
        public SimpleQueue<Car> WaitingCars; // FIFO queue for cars waiting to park
        public SimpleStack<string> RecentOperations; // Stack to keep track of recent operations (entries and exits) for display purposes
        public SimpleLinkedList<ParkingRecord> History; // Linked list to store the history of parking records, including entries and exits
        public SimpleHashTable<ParkingRecord> ActiveCars; // Hash table to store active parking records, keyed by car license plate for quick lookup
        public SimpleMinHeap AvailableSpots; // Min-heap to efficiently manage available parking spots, allowing quick retrieval of the smallest available spot number

        public decimal HourlyRate = 10; // The hourly parking rate, which can be adjusted as needed

        public ParkingManager(int capacity) // Constructor to initialize the parking manager with a specified capacity
        {
            Spots = new ParkingSpot[capacity]; // Initialize the array of parking spots with the specified capacity
            WaitingCars = new SimpleQueue<Car>(); // Initialize the waiting cars queue
            RecentOperations = new SimpleStack<string>(); // Initialize the recent operations stack
            History = new SimpleLinkedList<ParkingRecord>(); // Initialize the history linked list to store parking records
            ActiveCars = new SimpleHashTable<ParkingRecord>(101); // Initialize the active cars hash table with a prime number size for better distribution of keys
            AvailableSpots = new SimpleMinHeap(); // Initialize the min-heap to manage available parking spots

            for (int i = 0; i < capacity; i++) // Loop through each index in the parking spots array to create and initialize each parking spot
                Spots[i] = new ParkingSpot(i + 1); // Create a new ParkingSpot object for each index, assigning it a 1-based spot number (i + 1)

            LoadData(); // Load any previously saved parking data from local storage to restore the state of the parking manager
            for (int i = 0; i < Spots.Length; i++) // Loop through each parking spot to check for available spots and add them to the min-heap
                if (Spots[i].IsEmpty()) AvailableSpots.Insert(i + 1); // If a parking spot is empty, insert its 1-based spot number (i + 1) into the min-heap of available spots
        }

        public string EnterCar(Car car) // Method to handle the entry of a car into the parking system
        {
            ParkingRecord existing; // Variable to hold an existing parking record if the car is already parked

            if (ActiveCars.Find(car.LicensePlate, out existing)) // Check if the car is already parked by looking it up in the active cars hash table
                return "This car is already parked."; // If the car is found in the active cars hash table, return a message indicating that the car is already parked

            foreach (Car waiting in WaitingCars.Items()) // Iterate through the waiting cars queue to check if the car is already in the waiting list
            {
                if (waiting.LicensePlate == car.LicensePlate) //    If the car is found in the waiting list, return a message indicating that the car is already in the waiting list
                    return "This car is already in the waiting list."; // If the car is found in the waiting list, return a message indicating that the car is already in the waiting list
            }

            if (AvailableSpots.Count == 0) // If there are no available parking spots, add the car to the waiting list and return a message indicating that the parking is full
            {
                WaitingCars.Enqueue(car); // Add the car to the waiting cars queue
                RecentOperations.Push("Waiting: " + car.LicensePlate); // Push a message onto the recent operations stack indicating that the car is waiting
                SaveData(); // Save the current state of the parking manager to local storage to persist the waiting car information
                return "Parking is full. Car added to waiting list."; // Return a message indicating that the parking is full and the car has been added to the waiting list
            }

            AssignCar(car); // If there are available parking spots, assign the car to a spot and create a new parking record for it
            SaveData(); // Save the current state of the parking manager to local storage to persist the parking information
            return "Car parked successfully."; // Return a message indicating that the car has been parked successfully
        }

        private void AssignCar(Car car) // Method to assign a car to an available parking spot and create a new parking record for it
        {
            int spotNumber = AvailableSpots.RemoveMin(); // Remove the smallest available spot number from the min-heap of available spots and store it in the spotNumber variable
            Spots[spotNumber - 1].ParkedCar = car; //   Assign the car to the corresponding parking spot in the Spots array (adjusting for 0-based indexing)

            ParkingRecord record = new ParkingRecord(car, spotNumber); // Create a new parking record for the car, including its license plate and the assigned spot number
            ActiveCars.Add(car.LicensePlate, record); // Add the new parking record to the active cars hash table, keyed by the car's license plate for quick lookup
            History.Add(record); // Add the new parking record to the history linked list to keep track of all parking records, including entries and exits
            RecentOperations.Push("Entry: " + car.LicensePlate + " -> Spot " + spotNumber); // Push a message onto the recent operations stack indicating that the car has entered and been assigned to a specific parking spot
        }

        public string ExitCar(string plate) // Method to handle the exit of a car from the parking system, including fee calculation and payment collection
        {
            ParkingRecord record; // Variable to hold the parking record of the car that is exiting

            if (!ActiveCars.Find(plate, out record)) // Check if the car is currently parked by looking it up in the active cars hash table
                return "Car was not found."; // If the car is not found in the active cars hash table, return a message indicating that the car was not found

            int spotNumber = record.SpotNumber; // Store the spot number of the parking record for later use in freeing up the parking spot and updating the available spots min-heap

            record.ExitTime = DateTime.Now; // Set the exit time of the parking record to the current date and time to calculate the total parking duration and fee

            double hours = (record.ExitTime.Value - record.EntryTime).TotalHours; // Calculate the total parking duration in hours by subtracting the entry time from the exit time and converting it to total hours
            int chargedHours = (int)Math.Ceiling(hours); // Round up the total parking duration to the nearest whole hour to determine the number of hours to charge for parking

            if (chargedHours < 1) //    Ensure that at least one hour is charged for parking, even if the total duration is less than one hour
                chargedHours = 1; // Set the charged hours to 1 if the calculated charged hours is less than 1

            record.Fee = chargedHours * HourlyRate; //  Calculate the total parking fee by multiplying the charged hours by the hourly rate and store it in the parking record
            // Exiting the car completes the fee collection in this project workflow.
            record.PaymentCollected = true; // Mark the payment as collected in the parking record, indicating that the fee has been paid upon exit
            record.PaymentTime = record.ExitTime; // Set the payment time in the parking record to the exit time, indicating when the payment was collected

            Spots[spotNumber - 1].ParkedCar = null; // Free up the parking spot by setting the ParkedCar property of the corresponding parking spot in the Spots array to null, indicating that the spot is now available for other cars
            ActiveCars.Remove(plate); // Remove the parking record of the exiting car from the active cars hash table, as it is no longer parked in the system
            AvailableSpots.Insert(spotNumber); // Insert the freed-up spot number back into the min-heap of available spots, allowing it to be assigned to other cars in the future
            RecentOperations.Push("Exit: " + plate + " from Spot " + spotNumber); // Push a message onto the recent operations stack indicating that the car has exited from a specific parking spot

            string message = "Car exited. Payment collected = " + record.Fee.ToString("0.00"); //   

            if (WaitingCars.Count > 0) //   If there are cars waiting in the queue, assign the next waiting car to the newly available parking spot and update the message to indicate that a waiting car has been assigned
            {
                Car nextCar = WaitingCars.Dequeue(); // Dequeue the next car from the waiting cars queue to assign it to the newly available parking spot
                AssignCar(nextCar); // Assign the dequeued car to the newly available parking spot and create a new parking record for it
                message += "\nWaiting car " + nextCar.LicensePlate + " assigned to Spot " + spotNumber + "."; // Update the message to indicate that a waiting car has been assigned to the newly available parking spot
            }

            SaveData(); // Save the current state of the parking manager to local storage to persist the exit and any waiting car assignment information
            return message; // Return the message indicating the exit and payment collection, as well as any waiting car assignment information
        }

        private sealed class SavedParkingData // Private class to represent the data structure used for saving and loading parking data to and from local storage
        {
            public List<ParkingRecord> History { get; set; } = new List<ParkingRecord>(); // List to store the history of parking records, including entries and exits
            public List<Car> WaitingCars { get; set; } = new List<Car>(); // List to store the cars that are currently waiting in the queue for parking
        }

        private string GetDataFilePath() // Method to get the file path for saving and loading parking data from local storage
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ParkingManagementSystem_WinForms"); // Get the path to the local application data folder and combine it with the application-specific folder name to create a folder path for storing parking data
            return Path.Combine(folder, "parking-data.json"); // Return the full file path for the parking data JSON file by combining the folder path with the file name
        }

        private void LoadData()  
        {
            try
            {
                string path = GetDataFilePath(); 
                if (!File.Exists(path)) return;
                SavedParkingData data = JsonSerializer.Deserialize<SavedParkingData>(File.ReadAllText(path));
                if (data == null) return;

                foreach (ParkingRecord record in data.History)
                {
                    if (record == null || record.Car == null) continue;
                    History.Add(record);
                    if (!record.ExitTime.HasValue && record.SpotNumber >= 1 && record.SpotNumber <= Spots.Length && Spots[record.SpotNumber - 1].IsEmpty())
                    {
                        Spots[record.SpotNumber - 1].ParkedCar = record.Car;
                        ActiveCars.Add(record.Car.LicensePlate, record);
                    }
                }

                foreach (Car car in data.WaitingCars)
                    if (car != null) WaitingCars.Enqueue(car);
            }
            catch
            {
                // If a saved file is damaged or unavailable, start with an empty parking session.
            }
        }

        private void SaveData()
        {
            try
            {
                var data = new SavedParkingData();
                foreach (ParkingRecord record in History.Items()) data.History.Add(record);
                foreach (Car car in WaitingCars.Items()) data.WaitingCars.Add(car);
                string path = GetDataFilePath();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // Parking operations remain available even if local persistence is unavailable.
            }
        }

        public int GetOccupiedCount()
        {
            return Spots.Length - AvailableSpots.Count;
        }
    }
}
