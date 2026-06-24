using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InvoiceBackend.Data;
using InvoiceBackend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InvoiceBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeLogController : ControllerBase
    {
        private readonly InvoiceDbContext _context;

        public TimeLogController(InvoiceDbContext context)
        {
            _context = context;

            var mockTenant = _context.Tenants.FirstOrDefault(t => t.CompanyName == "Alpha Tech Solutions");
            if (mockTenant != null)
            {
                _context.CurrentTenantId = mockTenant.TenantId;
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TimeLog>>> GetTimeLogs()
        {
            var logs = await _context.TimeLogs
                .Include(t => t.Project)
                .ToListAsync();
            
            return Ok(logs);
        }

        [HttpPost]
        public async Task<ActionResult<TimeLog>> PostTimeLogs(TimeLog newLog)
        {
            newLog.TenantId = _context.CurrentTenantId;
            newLog.LogId = Guid.NewGuid();
            newLog.LogDate = DateTime.UtcNow.Date;

            _context.TimeLogs.Add(newLog);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTimeLogs), new { id = newLog.LogId }, newLog);
        }

        [HttpGet("billing/summary")]
        public async Task<ActionResult<InvoiceSummary>> GetBillingSummary([FromQuery] decimal hourlyRate = 50.00m)
        {
            var activeLogs = await _context.TimeLogs
                .Include(t => t.Project)
                .Include(t => t.Tenant)
                .Where(t => t.IsInvoiced == false)
                .ToListAsync();
            
            if (!activeLogs.Any())
            {
                return NotFound("No outstanding, un-invoced time logs found for this tenant.");
            }

            var totalHours = activeLogs.Sum(log => log.HoursWorked);
            var firstLog = activeLogs.First();

            var summary = new Models.InvoiceSummary
            {
                CompanyName = firstLog.Tenant?.CompanyName ?? "Unknown Company",
                ProjectName = firstLog.Project?.ProjectName ?? "Unknown Project",
                TotalHoursWorked = totalHours,
                HourlyRate = hourlyRate,
                TotalAmountOwed = totalHours * hourlyRate,
                TotalLogCount = activeLogs.Count
            };

            return Ok(summary);
        }

        [HttpPost("billing/finalize")]
        public async Task<IActionResult> FinalizeBilling()
        {
            var activeLogs = await _context.TimeLogs
                .Where(t => t.IsInvoiced == false)
                .ToListAsync();
            
            if (!activeLogs.Any())
            {
                return BadRequest("No outstanding logs available to finalize.");
            }

            foreach (var log in activeLogs)
            {
                log.IsInvoiced = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = $"Successfully finalize {activeLogs.Count} time records." });
        }
    }
}