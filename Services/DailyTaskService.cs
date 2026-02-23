using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Repository;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Services
{
    public class DailyTaskService : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public DailyTaskService(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = DateTime.Today.AddHours(10);

                if (now > nextRun)
                    nextRun = nextRun.AddDays(1);

                var delay = nextRun - now;

                await Task.Delay(delay, stoppingToken);

                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var packageRepo = scope.ServiceProvider.GetRequiredService<IPackageRepository>();
                    var staycationRepo = scope.ServiceProvider.GetRequiredService<IStaycationRepository>();
                    var commonRepo = scope.ServiceProvider.GetRequiredService<ICommonRepository>();
                    var homeRepo = scope.ServiceProvider.GetRequiredService<IHomeRepository>();

                    bool callGenerateSitemap = false;

                    // Handle Package Task
                    try
                    {
                        var packageResult = await packageRepo.InActiveExpPackage();

                        await commonRepo.StoreDailyTaskService(new DailyTaskLogDTO
                        {
                            Module = (int)ProjectModule.Holiday,
                            Status = packageResult.Status,
                            ServiceId = packageResult.Data?.ToString() ?? "",
                            Message = packageResult.Message
                        });

                        if (!string.IsNullOrEmpty(packageResult.Data?.ToString()))
                            callGenerateSitemap = true;

                    }
                    catch (Exception ex)
                    {
                        await commonRepo.StoreDailyTaskService(new DailyTaskLogDTO
                        {
                            Module = (int)ProjectModule.Holiday,
                            Status = StatusEnums.error.ToString(),
                            ServiceId = "",
                            Message = "Package task failed: " + ex.Message
                        });
                    }

                    // Handle Staycation Task
                    try
                    {
                        var staycationResult = await staycationRepo.InActiveExpStaycation();

                        await commonRepo.StoreDailyTaskService(new DailyTaskLogDTO
                        {
                            Module = (int)ProjectModule.Staycation,
                            Status = staycationResult.Status,
                            ServiceId = staycationResult.Data?.ToString() ?? "",
                            Message = staycationResult.Message
                        });

                        if (!string.IsNullOrEmpty(staycationResult.Data?.ToString()))
                            callGenerateSitemap = true;
                    }
                    catch (Exception ex)
                    {
                        await commonRepo.StoreDailyTaskService(new DailyTaskLogDTO
                        {
                            Module = (int)ProjectModule.Staycation,
                            Status = StatusEnums.error.ToString(),
                            ServiceId = "",
                            Message = "Staycation task failed: " + ex.Message
                        });
                    }

                    if (callGenerateSitemap)
                    {
                        var sitemapResult = await homeRepo.GenerateAutoSitemapXML();

                        if (sitemapResult.Status == StatusEnums.error.ToString())
                        {
                            await commonRepo.StoreDailyTaskService(new DailyTaskLogDTO
                            {
                                Module = 0,
                                Status = StatusEnums.error.ToString(),
                                ServiceId = "",
                                Message = "Sitemap generation failed: " + sitemapResult.Message
                            });
                        }
                    }

                }

            }
        }
    }

}
