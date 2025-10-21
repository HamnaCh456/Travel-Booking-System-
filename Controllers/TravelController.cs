using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TravelBookingSystem.Models;
using TravelBookingSystem.Services;

namespace TracvelBookingSystem.controller
{
   public class TravelController : Controller
   {
      private ITravelService _travelService;
      public TravelController(ITravelService service)
      {
         _travelService = service;
      }
      public IActionResult Index()
      {
         var packages = _travelService.GetAllPackages();
         return View(packages); // strongly-typed view: List<TravelPackage>
      }
       public IActionResult Details(int id)
      {
         var package = _travelService.GetPackageById(id);
         ViewBag.Package = package;
         return View();
      }
      public IActionResult Book(int id)
      {
         var package = _travelService.GetPackageById(id);
         return View(package);
      }
      [HttpPost]
      public IActionResult Book(Booking booking)
      {
         if (booking == null)
         {
            ViewBag.Message = "Invalid Booking data";
            return View("Success");
         }
         TravelPackage pkg = _travelService.GetPackageById(booking.PackageId);
         if (pkg == null)
         {
            ViewBag.Message = "Selected package not found.";
            return View("Success");
         }
         booking.TotalAmount = pkg.Price * booking.NumberOfTravelers;
         booking.BookingDate = DateTime.Now; 
         bool created = _travelService.CreateBooking(booking);
         if (created)
         {
            ViewBag.Message = "Booking successful! Total Amount: $" + booking.TotalAmount;
            return View("Success");
         }
         else
         {
            ViewBag.Message = "Booking failed. Please try again.";
            return View("Success");
         }
         
      }
   }
}