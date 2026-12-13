namespace ParkingManagementSystem_WinForms.Models
{
    public class Car
    {
        public string LicensePlate { get; set; } // The license plate number of the car
        public string OwnerName { get; set; } // The name of the owner of the car
        public string CarType { get; set; } // The type or model of the car (e.g., sedan, SUV, etc.)

        public Car(string licensePlate, string ownerName, string carType) // Constructor to initialize a new instance of the Car class with the specified license plate, owner name, and car type
        {
            LicensePlate = licensePlate; // Set the license plate number of the car
            OwnerName = ownerName; // Set the name of the owner of the car
            CarType = carType; // Set the type or model of the car
        }
    }
}
