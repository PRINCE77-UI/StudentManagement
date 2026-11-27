using Microsoft.OpenApi.Models;
using StudentManagement.Middleware;
using StudentManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------
builder.Services.AddControllers();
builder.Services.AddSingleton<IStudentService, StudentService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Student Management API",
        Version = "v1",
        Description = "ASP.NET Core Web API for student CRUD operations with custom middleware."
    });
});

var app = builder.Build();

// ---------- Middleware pipeline (order matters) ----------
app.UseMiddleware<RequestLoggingMiddleware>();      // 1. log every request
app.UseMiddleware<ExceptionHandlingMiddleware>();   // 2. turn exceptions into JSON errors

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student Management API v1");
    c.DocumentTitle = "Student Management API";
    c.InjectStylesheet("/css/swagger-custom.css");
});

app.UseDefaultFiles();   // serves wwwroot/index.html at "/"
app.UseStaticFiles();

app.MapControllers();

app.Run();
