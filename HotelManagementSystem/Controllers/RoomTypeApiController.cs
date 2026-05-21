using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace HotelManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypeApiController : ControllerBase
    {
        #region Configuration Fields 
        private readonly HotelContext _context;

        public RoomTypeApiController(HotelContext context)
        {
            _context = context;
        }
        #endregion

        #region GetAllRoomTypes
        [HttpGet]
        public async Task<IActionResult> GetAllRoomTypes()
        {
            var roomTypes = await _context.RoomTypes.ToListAsync();
            return Ok(roomTypes);
        }
        #endregion

        #region GetRoomTypeById
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomTypeById(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
            {
                return NotFound();
            }
            return Ok(roomType);
        }
        #endregion

        #region DeleteRoomTypeById
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomTypeById(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
            {
                return NotFound();
            }
            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region InsertRoomType
        [HttpPost]
        public async Task<IActionResult> InsertRoomType(RoomType roomType)
        {
            await _context.RoomTypes.AddAsync(roomType);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region UpdateRoomType
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomType(int id, RoomType roomType)
        {
            if (id != roomType.RoomTypeId)
            {
                return BadRequest();
            }

            var existing = await _context.RoomTypes.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.RoomTypeName = roomType.RoomTypeName;

            _context.RoomTypes.Update(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion
    }
}
