using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class StaffApiController : ControllerBase
{
    #region Configuration Fields
    private readonly HotelContext _context;

    public StaffApiController(HotelContext context)
    {
        _context = context;
    }
    #endregion

    #region GetAllStaff
    [HttpGet]
    public async Task<IActionResult> GetAllStaff()
    {
        var staffs = await _context.Staff.ToListAsync();
        return Ok(staffs);
    }
    #endregion

    #region GetStaffById
    [HttpGet("{id}")]
    public async Task<IActionResult> GetStaffById(int id)
    {
        var staff = await _context.Staff.FindAsync(id);
        if (staff == null)
        {
            return NotFound();
        }
        return Ok(staff);
    }
    #endregion

    #region DeleteStaffById
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStaffById(int id)
    {
        var staff = await _context.Staff.FindAsync(id);
        if (staff == null)
        {
            return NotFound();
        }
        _context.Staff.Remove(staff);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region InsertStaff
    [HttpPost]
    public async Task<IActionResult> InsertStaff(Staff staff)
    {
        await _context.Staff.AddAsync(staff);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region UpdateStaff
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStaff(int id, Staff staff)
    {
        if (id != staff.StaffId)
        {
            return BadRequest();
        }

        var existing = await _context.Staff.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.FullName = staff.FullName;
        existing.Role = staff.Role;
        existing.ContactNumber = staff.ContactNumber;
        existing.Email = staff.Email;
        existing.JoiningDate = staff.JoiningDate;

        _context.Staff.Update(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion
}
