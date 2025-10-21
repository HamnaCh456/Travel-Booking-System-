namespace TravelBookingSystem.Models
{
    public class TravelPackage
   {
     
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public string Destination { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public int AvailableSeats { get; set; }
        public DateTime DepartureDate { get; set; }

        
      public TravelPackage(int packageId, string packageName, string destination, int duration, decimal price, int availableSeats, DateTime departureDate)
      {
         PackageId = packageId;
         PackageName = packageName;
         Destination = destination;
         Duration = duration;
         Price = price;
         AvailableSeats = availableSeats;
         DepartureDate = departureDate;
         
      }
    }
}
