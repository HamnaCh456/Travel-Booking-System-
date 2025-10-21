using System;
using TravelBookingSystem.Models;
using System.Collections.Generic;

namespace TravelBookingSystem.Services
{
   public interface ITravelService
   
   {
      List<TravelPackage> GetAllPackages();
      TravelPackage GetPackageById(int Id);
      bool CreateBooking(Booking booking);
   }
}