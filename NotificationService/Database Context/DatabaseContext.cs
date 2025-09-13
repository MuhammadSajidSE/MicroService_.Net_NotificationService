using Microsoft.EntityFrameworkCore;
using NotificationService.Models;

namespace NotificationService.Database_Context
{
    public class DatabaseContext:DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }
        public DbSet<Notification> Notifications { get; set; }
    }
}
