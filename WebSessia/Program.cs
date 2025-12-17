using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebSessia.Models;


var builder = WebApplication.CreateBuilder(args);



builder.WebHost.UseUrls("http://localhost:7104", "http://0.0.0.0:7104");


builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});

builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<SessiaContext>(options =>
    options.UseNpgsql("Host=127.0.0.1;Username=postgres;Password=1;Database=sessia"));


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "WebSessia",
            ValidAudience = "WebSessiaClient",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("my_super_secret_key_here_min_32_chars_long_12345"))
        };
    });


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

Console.WriteLine(" Application starting...");
Console.WriteLine($" Open in browser: http://localhost:7104"); 
Console.WriteLine($" API Base URL: http://localhost:7104/api");
Console.WriteLine($" Swagger UI: http://localhost:7104/swagger");



app.Run();