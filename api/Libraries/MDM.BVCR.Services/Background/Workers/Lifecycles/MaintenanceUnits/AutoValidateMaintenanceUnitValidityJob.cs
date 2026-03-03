using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Lifecycles;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace MDM.BVCR.Services.Background.Workers.Lifecycles.MaintenanceUnits;

[DisallowConcurrentExecution]
public class AutoValidateMaintenanceUnitValidityJob(IRepository<MaintenanceUnit> repository) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var expired = await repository.QueryableAsNoTracking()
            .Where(x => x.To.Date < DateTime.Now.Date && x.IsValidity)
            .ToListAsync();

        if (expired.Count > 0)
        {
            foreach (var item in expired)
            {
                item.IsValidity = false;
            }

            await repository.UpdateRangeAsync(expired);
            await repository.SaveNowAsync();
        }
    }
}