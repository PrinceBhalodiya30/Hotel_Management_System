using HotelManagementSystemAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly HotelContext _context;

        public StaffController(HotelContext context)
        {
            _context = context;
        }

        // GET: api/Staff
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Staff>>> GetAll()
        {
            try
            {
                return Ok(await _context.Staff.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/Staff/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Staff>> GetById(int id)
        {
            try
            {
                var staff = await _context.Staff.FindAsync(id);
                return staff == null ? NotFound() : Ok(staff);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/Staff
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Staff staff)
        {
            try
            {
                _context.Staff.Add(staff);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = staff.StaffId }, staff);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/Staff/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Staff staff)
        {
            try
            {
                if (id != staff.StaffId)
                    return BadRequest("Staff ID mismatch");

                _context.Entry(staff).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE: api/Staff/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var staff = await _context.Staff.FindAsync(id);
                if (staff == null) return NotFound();

                _context.Staff.Remove(staff);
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