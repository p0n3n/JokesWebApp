using ASP.NET_MVC.Models; // make sure this matches your Joke model namespace
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_MVC.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Your DbSet for jokes
        public DbSet<Joke> Jokes { get; set; }
        public DbSet<Comment> Comments { get; set; }
    }
}