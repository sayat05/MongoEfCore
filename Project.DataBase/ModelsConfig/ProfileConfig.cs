using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.EntityFrameworkCore.Extensions;
using Project.DataBase.MongoModels;

namespace Project.DataBase.ModelsConfig;

public class ProfileConfig : IEntityTypeConfiguration<ProfileMongo>
{
    public void Configure(EntityTypeBuilder<ProfileMongo> builder)
    {
        builder.ToCollection("profiles").HasIndex(p => p.Id);
   }
}