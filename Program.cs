using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using AspNetCoreRateLimit;
using LockerManagementSystem.Helpers;
using LockerManagementSystem.Repositories;
using LockerManagementSystem.Services;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// ------------Add services to the container------------

// --------------Add controllers--------------
builder.Services.AddControllers();

// ------------Add API versioning----------
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// ----------Add Swagger / OpenAPI generation-------------
builder.Services.AddEndpointsApiExplorer();   // Required for Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Locker Management API",
        Version = "v1",
        Description = "API for managing lockers and assignments"
    });

    // Add JWT authentication to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ------------Configure JWT Authentication----------
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT secret key is not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        
        
        NameClaimType = ClaimTypes.NameIdentifier, 
        RoleClaimType = ClaimTypes.Role
    };
});

builder.Services.AddAuthorization();


// ------------Configure Rate Limiting----------------
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.EnableEndpointRateLimiting = true;
    options.StackBlockedRequests = false;
    options.HttpStatusCode = 429;
    options.RealIpHeader = "X-Real-IP";
    options.GeneralRules = new List<RateLimitRule>
    {
        new RateLimitRule
        {
            Endpoint = "*",
            Period = "1m",
            Limit = 10
        },
        new RateLimitRule
        {
            Endpoint = "*",
            Period = "1h",
            Limit = 50
        }
    };
});

builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

// ------------Register Repositories (Database Access)----------------
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILockerRepository, LockerRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();

// ------------Register Services (Business Logic)------------
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILockerService, LockerService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();

// ------------Register Helpers------------
builder.Services.AddScoped<JwtHelper>();

// ------------Add CORS (Cross-Origin Resource Sharing)------------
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

// ------------Configure the HTTP request pipeline-----------

// -----------Enable Swagger ONLY in development------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();          // Generates the JSON
    app.UseSwaggerUI();        // Renders the nice UI
}

app.UseHttpsRedirection();     // Redirect HTTP to HTTPS

app.UseCors("AllowAll");       // Enable CORS

app.UseIpRateLimiting();       // Enable rate limiting

app.UseAuthentication();       // Check JWT tokens

app.UseAuthorization();        // Check roles/permissions

// Map controller endpoints
app.MapControllers();

app.Run();