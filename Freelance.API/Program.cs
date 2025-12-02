using Freelance.Application.Services;
using Freelance.Core.Abstraction;
using Freelance.Core.Factories;
using Freelance.DataAccess;
using Freelance.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Freelance.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddSignalR();

        // Один раз добавляем CORS с обоими фронтендами
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins("http://localhost:3000", "http://localhost:3001")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials(); // важно для SignalR
            });
        });

        builder.Services.AddDbContext<FreelanceDatabaseContext>(options =>
        {
            options.UseNpgsql(builder.Configuration.GetConnectionString(nameof(FreelanceDatabaseContext)));
        });

        // Scoped сервисы...
        builder.Services.AddScoped<IAuthorizationService, AuthorizationService>();
        builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<ISessionRepository, SessionRepository>();
        builder.Services.AddScoped<IPhotoRepository, PhotoRepository>();
        builder.Services.AddScoped<IResumeRepository, ResumeRepository>();
        builder.Services.AddScoped<IUserFactory, UserFactory>();
        builder.Services.AddScoped<IAuthenticationDataFactory, AuthenticationDataFactory>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        // Важно: CORS **до** Authorization и MapHub
        app.UseCors();

        app.UseAuthorization();

        app.MapControllers();
        app.MapHub<ChatHub>("/chatHub");

        app.Run();
    }
}
