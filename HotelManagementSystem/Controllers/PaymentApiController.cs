using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class PaymentApiController : ControllerBase
{
    #region Configuration Fields
    private readonly HotelContext _context;

    public PaymentApiController(HotelContext context)
    {
        _context = context;
    }
    #endregion

    #region GetAllPayments
    [HttpGet]
    public async Task<IActionResult> GetAllPayments()
    {
        var payments = await _context.Payments.ToListAsync();
        return Ok(payments);
    }
    #endregion

    #region GetPaymentById
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment == null)
        {
            return NotFound();
        }
        return Ok(payment);
    }
    #endregion

    #region DeletePaymentById
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePaymentById(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment == null)
        {
            return NotFound();
        }
        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region InsertPayment
    [HttpPost]
    public async Task<IActionResult> InsertPayment(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion

    #region UpdatePayment
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePayment(int id, Payment payment)
    {
        if (id != payment.PaymentId)
        {
            return BadRequest();
        }

        var existing = await _context.Payments.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.BookingId = payment.BookingId;
        existing.PaymentDate = payment.PaymentDate;
        existing.AmountPaid = payment.AmountPaid;
        existing.PaymentMode = payment.PaymentMode;

        _context.Payments.Update(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    #endregion
}
