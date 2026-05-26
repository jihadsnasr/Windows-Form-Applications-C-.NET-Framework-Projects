using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HotelBookingAPI.Models;
using HotelBookingAPI.Data;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class HotelBookingController : ControllerBase
    {
        private readonly ApiContext _context;

        public HotelBookingController(ApiContext context)
        {
            _context = context;
        }

        [HttpPost]
        public JsonResult CreateEdit(HotelBooking booking)
        {
            var bookingInDb = _context.Bookings.Find(booking.Id);
            if (bookingInDb == null)
            {
                _context.Bookings.Add(booking);
            }
            else
            {
                return new JsonResult("Booking with the same ID already exists. Please use a different ID for creating a new booking or use the Edit endpoint to update the existing booking.");
            }
            bookingInDb = booking;
            _context.SaveChanges();
            return new JsonResult(Ok(booking));
        }

        [HttpGet]
        public JsonResult Get(int id)
        {
            var result = _context.Bookings.Find(id);

            if (result == null)
                return new JsonResult(NotFound());
            return new JsonResult(Ok(result));
        }

        [HttpDelete]
        public JsonResult Delete(int id)
        {
            var result = _context.Bookings.Find(id);

            if (result == null)
                return new JsonResult(NotFound());
            _context.Bookings.Remove(result);
            _context.SaveChanges();

            return new JsonResult(NoContent());

        }

        [HttpGet()]

        public JsonResult GetAll()
        {
            var result = _context.Bookings.ToList();
            return new JsonResult(Ok(result));
        }

    }
}
