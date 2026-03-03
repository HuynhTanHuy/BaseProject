namespace MDM.BVCR.Domain.ViewModels.AuditLogs;

public class AuditLogViewModel : ViewModelEntityId
{
    public Guid UserId { get; set; }
    
    public required string EntityName { get; set; }
    
    public required string Action { get; set; }
    
    public DateTime Timestamp { get; set; }
    
    public required string Changes { get; set; }
}