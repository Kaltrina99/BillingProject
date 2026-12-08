using BillingSystem.API.Data;
using WebApi.Helpers;
using WebApi.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtSecret = builder.Configuration["AppSettings:Secret"];
if (Encoding.UTF8.GetByteCount(jwtSecret ?? string.Empty) < 32)
{
    throw new InvalidOperationException(
        "Configure AppSettings:Secret with at least 32 UTF-8 bytes before starting the API.");
}

// add services to DI container
{
    var services = builder.Services;

    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    var allowedOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? Array.Empty<string>();

    services.AddCors(options => options.AddDefaultPolicy(policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyMethod()
        .AllowAnyHeader()));
    services.AddControllers();
    services.AddSwaggerGen();
    services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

    services.AddScoped<IUserService, UserService>();
    services.AddScoped<IProductService, ProductService>();
    services.AddScoped<IOrderItemService, OrderItemService>();
    services.AddScoped<IOrderService, OrderService>();
}

var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Billing API v1");
    });
}

app.UseMiddleware<JwtMiddleware>();
app.MapControllers();

app.Run();
