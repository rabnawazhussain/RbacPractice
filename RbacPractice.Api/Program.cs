using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RbacPractice.Api.Authorization;
using RbacPractice.Api.Data;
using RbacPractice.Api.Domain;
using RbacPractice.Api.Services;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ---- Settings ----
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
{"JwtSettings:Issuer", "PracticeIssuer"},
{"JwtSettings:Audience", "PracticeAudience"},
{"JwtSettings:SecretKey", "super-secret-key-for-practice-which-should-be-very-long"},
{"JwtSettings:ExpirationMinutes", "60"}
});

// ---- DbContext (Identity + domain) ----
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseInMemoryDatabase("InMemoryPracticeDb"));


// ---- Identity ----
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ---- Jwt settings binding ----
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

// ---- Authentication ----
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
         ValidIssuer = jwtSettings.Issuer,       // "PracticeIssuer"
        ValidAudience = jwtSettings.Audience,   // "PracticeAudience"
        IssuerSigningKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
    ),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true
    };
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"[JWT ERROR] {context.Exception.Message}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine($"[JWT OK] {context.Principal.Identity?.Name}");
            return Task.CompletedTask;
        }
    };
});

// ---- Swagger ----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Add JWT Bearer definition
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer", // 🔼 uppercase
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer {your JWT token}'"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
// ---- Authorization + custom providers/handlers ----
builder.Services.AddScoped<IAuthorizationHandler, RequirePermissionHandler>();
builder.Services.AddScoped<IAuthorizationHandler, RequireRoleHandler>();
builder.Services.AddScoped<IAuthorizationHandler, TenantAccessAuthorizationHandler>();
builder.Services.AddScoped<IAuthorizationHandler, DeviceAccessAuthorizationHandler>();


builder.Services.AddAuthorization();

// ---- Application services ----
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddScoped<SystemDataSeeder>();


builder.Services.AddControllers().AddJsonOptions(cfg =>
{
    cfg.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();


// Seed DB (identity + domain seed)
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<SystemDataSeeder>();
    await seeder.SeedAsync();
}

// ---- Swagger UI ----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

// Minimal controllers via Map
app.MapPost("/api/auth/login", async (LoginRequest req, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, IJwtTokenService jwtService, ApplicationDbContext db) =>
{
    var user = await userManager.FindByEmailAsync(req.Email);
    if (user == null) return Results.BadRequest(new { error = "Invalid credentials" });


    var result = await signInManager.CheckPasswordSignInAsync(user, req.Password, false);
    if (!result.Succeeded) return Results.BadRequest(new { error = "Invalid credentials" });


    // find domain user record
    var domainUser = await db.DomainUsers.FirstOrDefaultAsync(u => u.IdentityId == user.Id);
    if (domainUser == null) return Results.BadRequest(new { error = "Domain user not found" });


    var token = await jwtService.GenerateTokenAsync(new UserId(domainUser.Id), user.Email);
    return Results.Ok(new { token });
});


app.MapGet("/api/tenants/{tenantId}/devices", [Authorize] (Guid tenantId, ClaimsPrincipal user) =>
{
    return Results.Ok(new { message = "Devices list (auth passed)", tenant = tenantId });
}).RequireAuthorization(new AuthorizeAttribute());


// Example protected endpoint using attribute (Permission)
app.MapGet("/api/devices/read", [RequirePermission(SystemPermissions.DEVICES_READ), Authorize] (ClaimsPrincipal user) =>
{
    var perms = user.FindAll("permission").Select(c => c.Value).ToList();
    return Results.Ok(new { message = "You can read devices", permissions = perms });
});


app.MapGet("/api/devices/control", [RequirePermission(SystemPermissions.DEVICES_CONTROL), Authorize] (ClaimsPrincipal user) =>
{
    return Results.Ok(new { message = "You can control devices" });
});


app.MapGet("/api/me", [Authorize] async (ClaimsPrincipal user, ApplicationDbContext db) =>
{
    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var domainUser = await db.DomainUsers.FirstOrDefaultAsync(d => d.IdentityId == userId);
    return domainUser is null ? Results.NotFound() : Results.Ok(domainUser);
});


app.Run();