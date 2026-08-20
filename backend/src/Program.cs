using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Backend.Infrastructure.Extensions;
using Backend.Middleware;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Security Services
builder.Services.AddSecurityServices(builder.Configuration);
builder.Services.AddAuthenticationServices(builder.Configuration);
builder.Services.AddAuthorizationServices();
builder.Services.AddEncryptionServices();
builder.Services.AddLoggingServices(builder.Configuration);
builder.Services.AddCachingServices(builder.Configuration);
builder.Services.AddDatabaseServices(builder.Configuration);

// CORS
builder.Services.AddCorsConfiguration(builder.Configuration);

// API Documentation
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Security Middleware
app.UseHttpsRedirection();
app.UseHsts();
app.UseSecurityHeaders();
app.UseCors("SecurePolicy");

// Request/Response Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<RateLimitingMiddleware>();

app.UseRouting();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Endpoints
app.MapControllers();

// Health Check
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }))
    .WithName("HealthCheck")
    .WithOpenApi();

await app.RunAsync();
