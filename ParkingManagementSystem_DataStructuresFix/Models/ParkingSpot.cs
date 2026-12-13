namespace ParkingManagementSystem_WinForms.Models
{
    public class ParkingSpot
    {
        public int SpotNumber { get; set; }
        public Car ParkedCar { get; set; }

        public ParkingSpot(int spotNumber)
        {
            SpotNumber = spotNumber;
            ParkedCar = null;
        }

        public bool IsEmpty()
        {
            return ParkedCar == null;
        }
    }
}
