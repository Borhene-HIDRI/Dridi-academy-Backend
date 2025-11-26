using Backend.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Members> Members { get; set; }
        public DbSet<MemberPaymentHistory> MemberPayments { get; set; }
    }
}
