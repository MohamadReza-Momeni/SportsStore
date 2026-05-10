using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace SportsStore.Models
{
    public class AppIdentityDbContext(
        DbContextOptions<AppIdentityDbContext> options
        ) : IdentityDbContext<IdentityUser>(options) {}
}