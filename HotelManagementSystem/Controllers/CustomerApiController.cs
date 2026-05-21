using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HotelManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerApiController : ControllerBase
    {
        #region Configuration Fields 
        private readonly HotelContext _context;
        public CustomerApiController(HotelContext context)
        {
            _context = context;
        }
        #endregion

        #region GetAllCustomers 
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _context.Customers.ToListAsync();
            return Ok(customers);
        }
        #endregion

        #region GetCustomerById
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }
        #endregion

        #region DeleteCustomerById
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomerById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region InsertCustomer
        [HttpPost]
        public async Task<IActionResult> InsertCustomer(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region UpdateCustomer
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return BadRequest();
            }

            var existing = await _context.Customers.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.FullName = customer.FullName;
            existing.Gender = customer.Gender;
            existing.PhoneNumber = customer.PhoneNumber;
            existing.Email = customer.Email;
            existing.Address = customer.Address;

            _context.Customers.Update(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region FilterByName
        [HttpGet("filterbyname")]
        public async Task<IActionResult> FilterByName(string name)
        {
            var result = await _context.Customers
                .Where(c => c.FullName.Contains(name))
                .ToListAsync();

            return Ok(result);
        }
        #endregion
    }
}
