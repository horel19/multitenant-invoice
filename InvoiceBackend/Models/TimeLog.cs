using System;
using System.Collections.Generic;

namespace InvoiceBackend.Models
{
    public class TimeLog
    {
        public Guid LogId { get; set; } = Guid.NewGuid();
        public Guid TenantId { get; set; }
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
        public decimal HoursWorked { get; set; }
        public DateTime LogDate { get; set; }
        public bool IsInvoiced { get; set; } = false;

        public Tenant? Tenant { get; set; }
        public Project? Project { get; set; }
        public User? User { get; set; }
    }
}