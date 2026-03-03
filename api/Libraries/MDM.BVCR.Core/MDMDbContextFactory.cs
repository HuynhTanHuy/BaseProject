using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MDM.BVCR.Core
{
    public class MDMDbContextFactory : IDesignTimeDbContextFactory<MDMDbContext>
    {
        public MDMDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MDMDbContext>();
             optionsBuilder.UseSqlServer("Server=202.92.4.188;Database=MDM_BVCR_Test;user id=mdm-tekmedi;password='LanNha@mdm';trustservercertificate=true");

            // Vì CLI chỉ cần DbContext để tạo migration, bạn có thể truyền null cho userService
            return new MDMDbContext(optionsBuilder.Options, new DummyUserResolveService());
        }
    }

    // Dummy service chỉ để migration
    public class DummyUserResolveService : IUserResolveService
    {
        public Guid GetCurrentSessionUserId() => Guid.Empty;
    }
}
