using Quartz;

namespace MDM.BVCR.StartupConfig;

public static class JobRegistrationExtensions
{
    public static void RegisterBackgroundServices(this IServiceCollection services, JobSettings jobSettings)
    {
        jobSettings.Jobs.Where(s => s.IsActive).ToList().ForEach(setting =>
        {
            services.AddQuartz(options =>
            {
                var f = Type.GetType(setting.TypeName);
                if (f == null) return;
                var jobKey = JobKey.Create(setting.JobKey);

                if (!string.IsNullOrEmpty(setting.CronSchedule))
                    options.AddJob(f, jobKey).AddTrigger(trigger => trigger.ForJob(jobKey).WithCronSchedule(setting.CronSchedule).StartNow());
                else if (setting.IntervalMilliSeconds.HasValue)
                    options.AddJob(f, jobKey).AddTrigger(trigger => trigger.ForJob(jobKey)
                        .WithSimpleSchedule(s => s.WithInterval(TimeSpan.FromMilliseconds(setting.IntervalMilliSeconds.Value)).RepeatForever()));
            });
        });
        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
            options.AwaitApplicationStarted = true;
        });

    }
}