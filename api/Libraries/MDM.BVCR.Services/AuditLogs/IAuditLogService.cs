using MDM.BVCR.Domain.ViewModels.AuditLogs;

namespace MDM.BVCR.Services.AuditLogs;

public interface IAuditLogService
{
    public Task<IQueryable<AuditLogViewModel>> GetAll();
}