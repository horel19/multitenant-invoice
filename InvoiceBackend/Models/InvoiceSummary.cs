using System;

namespace InvoiceBackend.Models
{
    public class InvoiceSummary
    {
        public string CompanyName { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public decimal TotalHoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmountOwed { get; set; }
        public int TotalLogCount { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}