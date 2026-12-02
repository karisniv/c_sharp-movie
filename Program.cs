using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using MovieWebAPI.Data;
using MovieWebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Movie Service
builder.Services.AddScoped<IMovieService, MovieService>();

// 2. Configure SQL Server Database
builder.Services.AddDbContext<MovieDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MovieDb")));

// 3. Configure CORS for the jQuery frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("MovieWebPolicy", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 4. Register Controllers and OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 5. Configure Scalar and OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 6. Add Custom Response Headers
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Application-Name"] = "MovieWebAPI";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";

    await next();
});

// 7. HTTPS Redirection
app.UseHttpsRedirection();

// 8. Serve Frontend Files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// 9. Enable CORS
app.UseCors("MovieWebPolicy");

// 10. Enable Authorization
app.UseAuthorization();

// 11. Map API Controllers
app.MapControllers();

// 12. Start Application
app.Run();