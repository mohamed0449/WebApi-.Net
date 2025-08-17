using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Models
{
    public class ITIContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Department> departments { get; set; }
        public DbSet<Employee> employees { get; set; }
        public ITIContext(DbContextOptions<ITIContext> options): base(options)
        { }
    }
}
