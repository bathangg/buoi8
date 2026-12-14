using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class Buoi8Context(DbContextOptions<Buoi8Context> options) : IdentityDbContext(options)
{
    public DbSet<buoi8.Models.Genre> Genre { get; set; } = default!;
    public DbSet<buoi8.Models.Movie> Movie { get; set; } = default!;
}
