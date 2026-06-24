using System;
using System.Collections.Generic;

namespace InvoiceBackend.Models
{
    public class User
    {
        public Guid UserId { get; set; } = Guid.NewGuid();
        public Guid TenantId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;

        public Tenant? Tenant { get; set; }
    }
}