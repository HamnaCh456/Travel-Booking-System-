using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TravelBookingSystem.Models;
namespace TravelBookingSystem.Services
{
   public class TravelService : ITravelService
   {
      private string connString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=MusicDB;Integrated Security=True;TrustServerCertificate=True;";

      public List<TravelPackage> GetAllPackages()
      {
         List<TravelPackage> packages = new List<TravelPackage>();
         SqlConnection connection = new SqlConnection(connString);
         connection.Open();
         string query = "SELECT PackageId, PackageName, Destination, Duration, Price, AvailableSeats, DepartureDate FROM TravelPackages";
         SqlCommand cmd = new SqlCommand(query, connection);
         SqlDataReader reader = cmd.ExecuteReader();

         while (reader.Read())
         {
            var pkg = new TravelPackage(
               reader.GetInt32(reader.GetOrdinal("PackageId")),
               reader.GetString(reader.GetOrdinal("PackageName")),
               reader.GetString(reader.GetOrdinal("Destination")),
               reader.GetInt32(reader.GetOrdinal("Duration")),
               reader.GetDecimal(reader.GetOrdinal("Price")),
               reader.GetInt32(reader.GetOrdinal("AvailableSeats")),
               reader.GetDateTime(reader.GetOrdinal("DepartureDate"))
            );
            packages.Add(pkg);
         }
         reader.Close();
         connection.Close();
         return packages;
      
         }

      public TravelPackage GetPackageById(int id)
      {
         TravelPackage pkg = null;
         SqlConnection connection = new SqlConnection(connString);
         connection.Open();
         string query = "SELECT PackageId, PackageName, Destination, Duration, Price, AvailableSeats, DepartureDate FROM TravelPackages where PackageId=@Id";
         SqlCommand cmd = new SqlCommand(query, connection);
         cmd.Parameters.AddWithValue("Id",id);
         SqlDataReader reader = cmd.ExecuteReader();
         if(reader.Read())
          {    pkg = new TravelPackage(
               reader.GetInt32(reader.GetOrdinal("PackageId")),
               reader.GetString(reader.GetOrdinal("PackageName")),
               reader.GetString(reader.GetOrdinal("Destination")),
               reader.GetInt32(reader.GetOrdinal("Duration")),
               reader.GetDecimal(reader.GetOrdinal("Price")),
               reader.GetInt32(reader.GetOrdinal("AvailableSeats")),
               reader.GetDateTime(reader.GetOrdinal("DepartureDate"))
            );}
         reader.Close();
         connection.Close();
         return pkg;

      }

      public bool CreateBooking(Booking booking)
      {
         SqlConnection connection = new SqlConnection(connString);
         connection.Open();
         string query = "INSERT INTO Bookings (PackageId, CustomerName, CustomerEmail, NumberOfTravelers, TotalAmount, BookingDate) VALUES (@PackageId, @CustomerName, @CustomerEmail, @NumberOfTravelers, @TotalAmount, @BookingDate)";
         SqlCommand cmd = new SqlCommand(query, connection);
         cmd.Parameters.AddWithValue("PackageId", booking.PackageId);
         cmd.Parameters.AddWithValue("CustomerName", booking.CustomerName);
         cmd.Parameters.AddWithValue("CustomerEmail", booking.CustomerEmail);
         cmd.Parameters.AddWithValue("NumberOfTravelers", booking.NumberOfTravelers);
         cmd.Parameters.AddWithValue("TotalAmount", booking.TotalAmount);
         cmd.Parameters.AddWithValue("BookingDate", booking.BookingDate);
         int rowsAffected = cmd.ExecuteNonQuery();
         connection.Close();
         return rowsAffected > 0;
      }

   }
}