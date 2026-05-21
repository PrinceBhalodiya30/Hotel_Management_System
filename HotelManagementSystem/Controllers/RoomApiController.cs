using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class RoomApiController : ControllerBase
{
    #region Configuration Fields 
    private readonly HotelContext _context;

    public RoomApiController(HotelContext context)
    {
        _context = context;
    }
    #endregion

    #region GetAllRooms 
    [HttpGet]
    public async Task<IActionResult> GetAllRooms()
    {
        var rooms = await _context.Rooms.ToListAsync();
        return Ok(rooms);
    }
    #endregion

    #region GetRoomById
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoomById(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }
        return Ok(room);
    }
    #endregion

    #region DeleteRoomById
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomById(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }
        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region InsertRoom
    [HttpPost]
    public async Task<IActionResult> InsertRoom(Room room)
    {
        await _context.Rooms.AddAsync(room);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region UpdateRoom 
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoom(int id, Room room)
    {
        if (id != room.RoomId)
        {
            return BadRequest();
        }

        var existing = await _context.Rooms.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.RoomNumber = room.RoomNumber;
        existing.RoomTypeId = room.RoomTypeId;
        existing.Capacity = room.Capacity;
        existing.PricePerNight = room.PricePerNight;
        existing.IsAvaliable = room.IsAvaliable;

        _context.Rooms.Update(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion
}
