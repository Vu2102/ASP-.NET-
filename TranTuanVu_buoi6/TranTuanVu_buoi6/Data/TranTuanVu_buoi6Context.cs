using Microsoft.EntityFrameworkCore;

public class TranTuanVu_buoi6Context(DbContextOptions<TranTuanVu_buoi6Context> options) : DbContext(options)
{
    public DbSet<TranTuanVu_buoi6.Models.Product> Product { get; set; } = default!;
}
