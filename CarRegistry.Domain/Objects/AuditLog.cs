using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Domain.Objects
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string EntityName { get; set; }    // "Person" or "Operation"
        public string EntityId { get; set; }      // The ID of the record changed
        public string Action { get; set; }        // "Update" or "Delete"
        public string ModifiedBy { get; set; }    // Optional: User ID/Email
        public DateTime Timestamp { get; set; }   // When it happened
        public string? OldValues { get; set; }    // JSON string of data before change
        public string? NewValues { get; set; }    // JSON string of data after change
        public string? ChangedColumns { get; set; } // List of column names that changed
    }
}
