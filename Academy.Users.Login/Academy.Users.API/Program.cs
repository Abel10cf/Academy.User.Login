using Academy.Users.Application;
using Academy.Users.Application.Services.JwtServices;
using Academy.Users.Application.Users.Commands.UserLogin;
using Academy.Users.Domain.Entities.UserEntity.Repositories;
using Academy.Users.Domain.Services.PasswordHashes;
using Academy.Users.Infrastructure.Persistence.Context;
using Academy.Users.Infrastructure.Persistence.Repositories;
using Academy.Users.Infrastructure.Services.JwtServices;
using Academy.Users.Infrastructure.Services.PasswordHasher;
using Academy.Users.Presentation.Middleware;
using Academy.Users.Presentation.Modules;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// DI registrations
builder.Services.AddScoped<IJwtService, JwtService>();

 
// Agregar servicios de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtService, JwtService>();



// Aquí puedes registrar tus servicios de Application, Infrastructure, etc.
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(LoginUserCommandHandler).Assembly));

var app = builder.Build();
 
// Configurar Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Academy.Products API v1");
        
    });
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

ModulesConfiguration.Configure(app);


 
app.Run();