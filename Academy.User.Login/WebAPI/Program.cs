using Academy.User.Presentation.Modules;
using Academy.User.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Academy.Products API v1");
        //options.RoutePrefix = string.Empty; // Para que se muestre en la raíz: https://localhost:5001/
    });
}

ModulesConfiguration.Configure(app);

app.UseHttpsRedirection();

app.Run();


