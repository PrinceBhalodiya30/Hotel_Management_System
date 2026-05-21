using HotelManagementSystemAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypeController : ControllerBase
    {
        private readonly HotelContext _context;

        public RoomTypeController(HotelContext context)
        {
            _context = context;
        }

        // GET: api/RoomType
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomType>>> GetAll()
        {
            try
            {
                return Ok(await _context.RoomTypes.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/RoomType/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomType>> GetById(int id)
        {
            try
            {
                var roomType = await _context.RoomTypes.FindAsync(id);
                return roomType == null ? NotFound() : Ok(roomType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/RoomType
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomType roomType)
        {
            try
            {
                _context.RoomTypes.Add(roomType);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = roomType.RoomTypeId }, roomType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/RoomType/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RoomType roomType)
        {
            try
            {
                if (id != roomType.RoomTypeId)
                    return BadRequest("RoomType ID mismatch");

                _context.Entry(roomType).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE: api/RoomType/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var roomType = await _context.RoomTypes.FindAsync(id);
                if (roomType == null) return NotFound();

                _context.RoomTypes.Remove(roomType);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}