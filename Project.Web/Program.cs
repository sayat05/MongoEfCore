using Microsoft.EntityFrameworkCore;
using Project.Core.Abstractions;
using Project.DataBase.Database;
using Project.DataBase.Repositories;
using Project.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

#region Swagger

builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

#endregion

#region Controller

builder.Services.AddControllers();

#endregion

#region Mongo

var connectionString = builder.Configuration.GetConnectionString("MongoDB");
builder.Services.AddDbContext<MyAppContext>(options =>
{
    if (connectionString != null) options.UseMongoDB(connectionString, "projectTest");
}); 

#endregion

#region Sevices

builder.Services.AddScoped<IUserRepo, UserRepository>();
builder.Services.AddScoped<IProfileRepo, ProfileRepo>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProfileService, ProfileService>();

#endregion

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
