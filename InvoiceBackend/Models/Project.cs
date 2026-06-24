using System;
using System.Collections.Generic;

namespace InvoiceBackend.Models
{
    public class Project
    {
        public Guid ProjectId { get; set; } = Guid.NewGuid();
        public Guid TenantId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal AllocatedBudget { get; set; }
        
        public Tenant? Tenant { get; set; }
    }
}