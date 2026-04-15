using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Models;

namespace Real_Time_Chat_App.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Users> Users => Set<Users>();
}