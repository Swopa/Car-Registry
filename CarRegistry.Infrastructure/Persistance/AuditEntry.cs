using CarRegistry.Domain.Objects;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CarRegistry.Infrastructure.Persistance
{
    public class AuditEntry
    {
        public AuditEntry (EntityEntry entry) => Entry = entry;
        public EntityEntry Entry { get; }
        public string EntityName { get; set; }
        public string Action { get; set; }
        public string? ModifiedBy { get; set; }
        public Dictionary<string, object> KeyValues { get; } = new();
        public Dictionary<string, object> OldValues { get; } = new();
        public Dictionary<string, object> NewValues { get; } = new();
        public List<string> ChangedColumns { get; } = new();

        public AuditLog ToAuditLog()
        {
            return new AuditLog
            {
                EntityName = EntityName,
                EntityId = JsonSerializer.Serialize(KeyValues),
                Action = Action,
                Timestamp = DateTime.UtcNow,
                ModifiedBy = this.ModifiedBy ?? "System",
                OldValues = OldValues.Count == 0 ? null : JsonSerializer.Serialize(OldValues),
                NewValues = NewValues.Count == 0 ? null : JsonSerializer.Serialize(NewValues),
                ChangedColumns = ChangedColumns.Count == 0 ? null : JsonSerializer.Serialize(ChangedColumns)
            };
        }
    }
}
