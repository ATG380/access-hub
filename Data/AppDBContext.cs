using AccssesHab.Models;
using Microsoft.EntityFrameworkCore;

namespace AccssesHab.Data;

public class AppDBContext: DbContext
{
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") 
                                  ?? throw new Exception("DB_CONNECTION_STRING не найден в .env файле");
        optionsBuilder.UseSqlServer(connectionString);
    }
}