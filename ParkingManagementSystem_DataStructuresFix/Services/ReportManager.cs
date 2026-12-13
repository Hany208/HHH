using System;
using System.Collections.Generic;
using System.Linq;
using ParkingManagementSystem_WinForms.Models;

namespace ParkingManagementSystem_WinForms.Services
{
    public enum ReportPeriod { Daily, Weekly, Monthly } // An enumeration to represent the different report periods: daily, weekly, and monthly

    public class ParkingReport // A class to represent a parking report, containing various statistics and data related to parking records
    {
        public DateTime StartDate { get; set; } // The start date of the report period
        public DateTime EndDate { get; set; } // The end date of the report period
        public int Entries { get; set; } // The total number of entries (cars that entered the parking lot) during the report period
        public int Exits { get; set; } // The total number of exits (cars that left the parking lot) during the report period
        public int CarsInsideAtEnd { get; set; } // The number of cars that were still inside the parking lot at the end of the report period
        public decimal Revenue { get; set; } // The total revenue collected from parking fees during the report period
        public string PeakEntryHour { get; set; } = "N/A"; // The hour of the day with the highest number of entries, formatted as a string (default is "N/A" if no data is available)
        public List<ParkingRecord> Records { get; set; } = new List<ParkingRecord>(); // A list of parking records that fall within the report period, containing details of each parking session
        public List<KeyValuePair<string, decimal>> RevenueByDay { get; set; } = new List<KeyValuePair<string, decimal>>(); // A list of key-value pairs representing the revenue collected for each day within the report period, where the key is the date (formatted as a string) and the value is the revenue amount
    }

    public class ReportManager // A class responsible for generating parking reports based on parking records and specified report periods
    {
        private readonly ParkingManager parkingManager; // A reference to the ParkingManager instance, which manages parking records and operations
        public ReportManager(ParkingManager manager) { parkingManager = manager; } // Constructor that initializes the ReportManager with a ParkingManager instance, allowing access to parking records and operations

        public ParkingReport Generate(ReportPeriod period, DateTime selectedDate) // Method to generate a parking report based on the specified report period (daily, weekly, or monthly) and the selected date
        {
            DateTime start; // The start date of the report period
            DateTime end; // The end date of the report period
            DateTime day = selectedDate.Date; // The selected date, with the time component set to midnight (00:00:00) to ensure accurate comparisons with parking record timestamps

            if (period == ReportPeriod.Daily) // If the report period is daily, set the start and end dates to cover the entire day of the selected date
            {
                start = day; // Set the start date to the selected date at midnight
                end = day.AddDays(1).AddTicks(-1); // Set the end date to the last moment of the selected date (one tick before midnight of the next day)
            }
            else if (period == ReportPeriod.Weekly) // If the report period is weekly, calculate the start and end dates to cover the entire week containing the selected date (from Monday to Sunday)
            {
                int diff = ((int)day.DayOfWeek + 6) % 7; // Calculate the difference in days from the selected date to the previous Monday (0 = Monday, 6 = Sunday)
                start = day.AddDays(-diff); // Set the start date to the previous Monday (or the selected date if it's already Monday)
                end = start.AddDays(7).AddTicks(-1); // Set the end date to the last moment of the following Sunday (one tick before midnight of the next Monday)
            }
            else
            {
                start = new DateTime(day.Year, day.Month, 1); // Set the start date to the first day of the month of the selected date
                end = start.AddMonths(1).AddTicks(-1); // Set the end date to the last moment of the month (one tick before midnight of the first day of the next month)
            }

            var all = new List<ParkingRecord>(parkingManager.History.Items()); // Retrieve all parking records from the ParkingManager's history and store them in a list for further processing

            var entries = all.Where(r => r.EntryTime >= start && r.EntryTime <= end).ToList(); // Filter the parking records to include only those with entry times within the specified report period (between the start and end dates) and store them in a list
            var exits = all.Where(r => r.ExitTime.HasValue && r.ExitTime.Value >= start && r.ExitTime.Value <= end).ToList(); // Filter the parking records to include only those with exit times within the specified report period (between the start and end dates) and store them in a list
            var paidExits = exits.Where(r => r.PaymentCollected).ToList(); // Further filter the exits to include only those records where payment was collected, indicating that the parking fee was paid, and store them in a list

            var report = new ParkingReport // Create a new ParkingReport instance and populate its properties with the calculated statistics and data for the specified report period
            {
                StartDate = start, // Set the start date of the report period
                EndDate = end, // Set the end date of the report period
                Entries = entries.Count, // Set the total number of entries (cars that entered the parking lot) during the report period
                Exits = exits.Count, // Set the total number of exits (cars that left the parking lot) during the report period
                Revenue = paidExits.Sum(r => r.Fee), // Calculate and set the total revenue collected from parking fees during the report period by summing the fees of all paid exits
                CarsInsideAtEnd = all.Count(r => r.EntryTime <= end && (!r.ExitTime.HasValue || r.ExitTime.Value > end)), //    Calculate and set the number of cars that were still inside the parking lot at the end of the report period by counting all records where the entry time is before or equal to the end date and either the exit time is not set (car is still inside) or the exit time is after the end date
                // Include every parking session that overlaps the selected period,
                // including cars that entered before the period and were still inside.
                Records = all.Where(r => r.EntryTime <= end &&
                                         (!r.ExitTime.HasValue || r.ExitTime.Value >= start)) // Filter the parking records to include only those that overlap with the specified report period, including cars that entered before the period and were still inside, and store them in a list
                             .OrderBy(r => r.EntryTime).ToList() // Order the filtered records by entry time in ascending order and convert them to a list for inclusion in the report
            };

            var peak = entries.GroupBy(r => r.EntryTime.Hour).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).FirstOrDefault(); // Group the entries by the hour of their entry time, order the groups by the count of entries in descending order (to find the peak hour), and then by hour in ascending order (to break ties), and select the first group as the peak entry hour
            if (peak != null) report.PeakEntryHour = new DateTime(2000, 1, 1, peak.Key, 0, 0).ToString("hh:mm tt") + " (" + peak.Count() + " cars)"; // If a peak entry hour was found, format it as a string (e.g., "02:00 PM") and include the count of cars that entered during that hour, and set it as the PeakEntryHour property of the report

            int days = Math.Max(1, (end.Date - start.Date).Days + 1); // Calculate the total number of days in the report period, ensuring that it is at least 1 to avoid division by zero or empty reports, and store it in the 'days' variable
            for (int i = 0; i < days; i++) // Loop through each day in the report period to calculate the revenue for each day and add it to the RevenueByDay list in the report
            {
                DateTime date = start.Date.AddDays(i); // Calculate the current date in the loop by adding 'i' days to the start date, ensuring that the time component is set to midnight (00:00:00) for accurate comparisons with parking record timestamps
                decimal amount = paidExits.Where(r => r.ExitTime.Value.Date == date).Sum(r => r.Fee); // Calculate the total revenue collected for the current date by filtering the paid exits to include only those with exit times matching the current date and summing their fees, and store it in the 'amount' variable
                report.RevenueByDay.Add(new KeyValuePair<string, decimal>(date.ToString("dd MMM"), amount)); // Add a new key-value pair to the RevenueByDay list in the report, where the key is the current date formatted as "dd MMM" (e.g., "01 Jan") and the value is the total revenue collected for that day
            }
            return report;
        }
    }
}
