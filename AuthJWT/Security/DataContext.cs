using AuthJWT.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthJWT.Data
{
    public partial class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<SecurityUserMaster> sec_user_m { get; set; }
    }
}