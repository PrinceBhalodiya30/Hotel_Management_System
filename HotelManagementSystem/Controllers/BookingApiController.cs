using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class BookingApiController : ControllerBase
{
    #region Configuration Fields 
    private readonly HotelContext _context;

    public BookingApiController(HotelContext context)
    {
        _context = context;
    }
    #endregion
    
    #region GetAllBookings
    [HttpGet]
    public async Task<IActionResult> GetAllBookings()
    {
        var bookings = await _context.Bookings.ToListAsync();
        return Ok(bookings);
    }
    #endregion

    #region GetBookingById
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingById(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }
        return Ok(booking);
    }
    #endregion

    #region DeleteBookingById
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBookingById(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }
        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region InsertBooking
    [HttpPost]
    public async Task<IActionResult> InsertBooking(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region UpdateBooking
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooking(int id, Booking booking)
    {
        if (id != booking.BookingId)
        {
            return BadRequest();
        }

        var existing = await _context.Bookings.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.CustomerId = booking.CustomerId;
        existing.RoomId = booking.RoomId;
        existing.IdproofType = booking.IdproofType;
        existing.IdproofTypeNo = booking.IdproofTypeNo;
        existing.IdproofUrl = booking.IdproofUrl;
        existing.CheckInDate = booking.CheckInDate;
        existing.CheckOutDate = booking.CheckOutDate;
        existing.NumberOfGuests = booking.NumberOfGuests;
        existing.NumberOfChildrens = booking.NumberOfChildrens;
        existing.TotalAmount = booking.TotalAmount;
        existing.DiscountAmount = booking.DiscountAmount;
        existing.BookingStatus = booking.BookingStatus;

        _context.Bookings.Update(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region GetTop3Bookings
    [HttpGet("Top3")]
    public async Task<IActionResult> GetTop3Bookings()
    {
        var topBookings = await _context.Bookings
            .OrderByDescending(b => b.BookingId)
            .Take(3)
            .ToListAsync();

        return Ok(topBookings);
    }
    #endregion
}
