using aspiCore.Model;
using Microsoft.EntityFrameworkCore;

namespace aspiCore.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            //truyền thông tin config vào applicationDBcontext, r lấy dữ liệu đó ném lên thằng cha

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Role { get; set; }
    }
}
