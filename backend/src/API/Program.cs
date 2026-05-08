using System.Text;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Repositories;
using NovieTech.API.Infrastructure.Services.Accounting;
using NovieTech.API.Infrastructure.Services.Common;
using NovieTech.API.Infrastructure.Services.HRM;
using NovieTech.API.Infrastructure.Services.Inventory;
using NovieTech.API.Infrastructure.Services.Sales;
using NovieTech.API.Infrastructure.Services.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
Configure(app, app.Environment);

app.Run();

void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    // Database
    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

    // Repositories
    services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

    // Services - Security & Authentication
    services.AddScoped<IAuthService, AuthService>();
    services.AddScoped<IUserService, UserService>();
    services.AddScoped<IPermissionService, PermissionService>();

    // Services - HRM
    services.AddScoped<IHRService, HRServiceImpl>();

    // Services - Inventory
    services.AddScoped<IInventoryService, InventoryServiceImpl>();

    // Services - Sales
    services.AddScoped<ISalesService, SalesServiceImpl>();
    services.AddScoped<ICustomerService, CustomerServiceImpl>();

    // Services - Accounting
    services.AddScoped<IAccountingService, AccountingServiceImpl>();

    // Services - Dashboard
    services.AddScoped<IDashboardService, DashboardServiceImpl>();

    // Common Services
    services.AddScoped<DateHelperService>();
    services.AddScoped<TaxCalculationService>();
    services.AddScoped<NotificationService>();

    // Logging
    services.AddLogging(config =>
    {
        config.AddConsole();
        config.AddDebug();
    });

    // AutoMapper
    services.AddAutoMapper(typeof(Program).Assembly);

    // Caching
    services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = configuration.GetConnectionString("Redis");
    });

    // Authentication
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"] ?? string.Empty))
            };
        });

    services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend",
            policy =>
            {
                policy.WithOrigins("http://localhost:4200") // Angular app URL
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
    });

    // Controllers & API
    services.AddFluentValidationAutoValidation();
    services.AddFluentValidationClientsideAdapters();
    services.AddControllers();
}

void Configure(WebApplication app, IWebHostEnvironment env)
{
    if (env.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    app.UseCors("AllowFrontend");
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
}
