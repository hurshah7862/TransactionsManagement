using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using TransactionsManagement.Data;

namespace TransactionsManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TransactionsController(AppDbContext context) => _context = context;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id) =>
            Ok(await _context.Transactions.FindAsync(id));

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? accountNumber, [FromQuery] string? description)
        {
            var query = _context.Transactions.AsQueryable();
            if (!string.IsNullOrEmpty(accountNumber))
                query = query.Where(t => t.AccountNumber == accountNumber);
            if (!string.IsNullOrEmpty(description))
                query = query.Where(t => t.Description.Contains(description));
            return Ok(await query.ToListAsync());
        }

        [HttpGet("byAccount")]
        public async Task<IActionResult> GetByAccount(string accountNumber) =>
            Ok(await _context.Transactions.Where(t => t.AccountNumber == accountNumber).ToListAsync());

        [HttpGet("byDateRange")]
        public async Task<IActionResult> GetByDateRange(DateTime start, DateTime end) =>
            Ok(await _context.Transactions
                .Where(t => t.EffectiveDate >= start && t.EffectiveDate <= end)
                .ToListAsync());
    }
}
