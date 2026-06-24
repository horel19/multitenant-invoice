using System;
using System.Collections.Generic;

namespace InvoiceBackend.Models
{
    public class Tenant
    {
        public Guid TenantId { get; set; } = Guid.NewGuid();
        public string CompanyName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}