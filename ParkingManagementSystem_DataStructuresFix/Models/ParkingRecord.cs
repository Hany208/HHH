namespace ParkingManagementSystem_WinForms.Models
{
    public class ParkingRecord
    {
        public Car Car { get; set; } // The car associated with this parking record
        public int SpotNumber { get; set; } // The parking spot number where the car is parked
        public DateTime EntryTime { get; set; } // The date and time when the car entered the parking lot
        public DateTime? ExitTime { get; set; } // The date and time when the car exited the parking lot (nullable, as the car may still be inside)
        public decimal Fee { get; set; }// The parking fee charged for this parking session
        public bool PaymentCollected { get; set; } // A flag indicating whether the payment for this parking session has been collected
        public DateTime? PaymentTime { get; set; } // The date and time when the payment was collected for this parking session (nullable, as payment may not have been collected yet)

        public ParkingRecord(Car car, int spotNumber) // Constructor to initialize a new instance of the ParkingRecord class with the specified car and parking spot number
        {
            Car = car; // Set the car associated with this parking record
            SpotNumber = spotNumber; // Set the parking spot number where the car is parked
            EntryTime = DateTime.Now; // Set the entry time to the current date and time when the parking record is created
            ExitTime = null; // Initialize the exit time to null, as the car has not exited yet
            Fee = 0; // Initialize the parking fee to 0, as it will be calculated when the car exits
            PaymentCollected = false; // Initialize the payment collected flag to false, as payment has not been collected yet
            PaymentTime = null; // Initialize the payment time to null, as payment has not been collected yet
        }
    }
}
