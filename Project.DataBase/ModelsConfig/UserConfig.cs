using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.EntityFrameworkCore.Extensions;
using Project.DataBase.MongoModels;

namespace Project.DataBase.ModelsConfig;

public class UserConfig : IEntityTypeConfiguration<UserMongo>
{
    public void Configure(EntityTypeBuilder<UserMongo> builder)
    {
        builder.ToCollection("users").HasKey(u => u.Id);
        builder.HasIndex(u => u.Email).IsUnique();
    }
    
}