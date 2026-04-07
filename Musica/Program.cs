using Microsoft.EntityFrameworkCore;
using Musica.Application;
using Musica.Application.Commands.User.Validators.User;
using Musica.Application.Interfaces.Other;
using Musica.Application.Interfaces.SongInterface;
using Musica.Application.Interfaces.UserInterface;
using Musica.Application.JwtTokens;
using Musica.Application.Services;
using Musica.Application.Settings;
using Musica.Infrastructure.Persistence.Models;
using Musica.Infrastructure.Repositories;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MusicaDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 33)) // thay version MySQL
    )
);

#region Register Services
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<UserValidator>();
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISongRepository, SongRepository>();
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
Console.WriteLine("JWT Secret = " + builder.Configuration["JwtSettings:SecretKey"]);

// Custom Middleware for Exception Handling
//app.UseValidationExceptionHandler();

// Routing & Authentication & Authorization
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
