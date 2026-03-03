using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.AuditLogs;

public class AuditLog : Entity
{
    public Guid UserId { get; set; }
    
    [MaxLength(50)]
    public required string EntityName { get; set; }
    
    [MaxLength(10)]
    public required string Action { get; set; }
    
    public DateTime Timestamp { get; set; }
    
    public required string Changes { get; set; }
}