using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MonAPI.Data
{
    public class MaBaseDbContext: IdentityDbContext<ApplicationUser>
    {
        public DbSet<AuthorizedApplication> AuthorizedApplications { get; set; }
        public DbSet<RefreshTokens> RefreshTokens { get; set; }
        public MaBaseDbContext(DbContextOptions<MaBaseDbContext> options) : base(options)
        {
        }
    }
}
