using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.AuditLogs;
using MDM.BVCR.Domain.ViewModels.AuditLogs;

namespace MDM.BVCR.Services.AuditLogs;

public class AuditLogService(IRepository<AuditLog> repository, IMapper mapper) : IAuditLogService
{
    public async Task<IQueryable<AuditLogViewModel>> GetAll()
    {
        var auditLogs = await Task.Run(repository.QueryableAsNoTracking);

        return auditLogs.ProjectTo<AuditLogViewModel>(mapper.ConfigurationProvider);
    }
}