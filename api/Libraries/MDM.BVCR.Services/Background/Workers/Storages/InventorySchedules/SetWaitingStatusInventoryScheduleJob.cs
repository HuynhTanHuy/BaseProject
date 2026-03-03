using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Utility.Enums.Storages;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace MDM.BVCR.Services.Background.Workers.Storages.InventorySchedules;

[DisallowConcurrentExecution]
public class SetWaitingStatusInventoryScheduleJob(IRepository<InventorySchedule> repository) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var now = DateTime.Now;
        var truncatedNow = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);

        var schedules = await repository.Queryable()
            .Where(x => !x.Delete
                        && Math.Abs(EF.Functions.DateDiffSecond(x.StartDate, truncatedNow)) <= 5
                        && (x.Status == InventoryScheduleStatus.Aprroved || x.Status == InventoryScheduleStatus.SentNotification))
            .ToListAsync();


        if (schedules.Count > 0)
        {
            schedules.ForEach(x => x.Status = InventoryScheduleStatus.WaitingForExecution);

            await repository.UpdateRangeAsync(schedules);
            await repository.SaveNowAsync();
        }
    }
}