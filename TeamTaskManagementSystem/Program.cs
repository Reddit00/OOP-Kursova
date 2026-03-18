using Microsoft.EntityFrameworkCore;
using TeamTaskManagementSystem.Database;
using TeamTaskManagementSystem.Observer;
using TeamTaskManagementSystem.Repositories;
using TeamTaskManagementSystem.Services;
using TeamTaskManagementSystem.UnitOfWork;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, TeamTaskManagementSystem.UnitOfWork.UnitOfWork>();

builder.Services.AddScoped<ITaskObserver, TelegramNotificationObserver>();
builder.Services.AddScoped<ITaskObserver, NotificationObserver>();
builder.Services.AddScoped<ITaskObserver, LoggerObserver>();

builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddHostedService<TelegramBotService>();

builder.Services.AddControllers();

var app = builder.Build();
app.UseCors("AllowAll"); 
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated(); 
    // Teamlead
    if (!context.Users.Any(u => u.Email == "admin@gmail.com"))
    {
        context.Users.Add(new TeamTaskManagementSystem.Domain.Entities.ApplicationUser 
        { 
            Email = "admin@gmail.com", 
            UserName = "admin@gmail.com", 
            FullName = "Головний Тімлід", 
            Role = "teamlead" 
        });
    }
    // Worker
    if (!context.Users.Any(u => u.Email == "worker@gmail.com"))
    {
        context.Users.Add(new TeamTaskManagementSystem.Domain.Entities.ApplicationUser 
        { 
            Email = "worker@gmail.com", 
            UserName = "worker@gmail.com", 
            FullName = "Звичайний Робітник", 
            Role = "worker" 
        });
    }

    context.SaveChanges();
}

app.Run();