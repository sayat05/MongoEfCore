using Microsoft.EntityFrameworkCore;
using Project.DataBase.MongoModels;

namespace Project.DataBase.Database;

public class MyAppContext(DbContextOptions<MyAppContext> options) : DbContext(options)
{
    public DbSet<UserMongo> Users => Set<UserMongo>();
    public DbSet<ProfileMongo> Profiles => Set<ProfileMongo>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyAppContext).Assembly);
    }
}