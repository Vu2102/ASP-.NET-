using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class buoi7SQLContext(DbContextOptions<buoi7SQLContext> options) : IdentityDbContext(options)
{
    public DbSet<buoi7SQL.Models.Genre> Genre { get; set; } = default!;
    public DbSet<buoi7SQL.Models.Moview> Moview { get; set; } = default!;
}
