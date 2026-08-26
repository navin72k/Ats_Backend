using AtsProject.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Syncfusion.Licensing;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var syncfusionLicenseKey = builder.Configuration["Syncfusion:LicenseKey"];
if (string.IsNullOrWhiteSpace(syncfusionLicenseKey))
{
    throw new InvalidOperationException(
        "Syncfusion:LicenseKey must be configured for resume conversion.");
}

SyncfusionLicenseProvider.RegisterLicense(syncfusionLicenseKey);

// Controllers
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    // options.Filters.Add(new AuthorizeFilter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var signingKeyValue = builder.Configuration["Jwt:Key"];
    var encryptionKeyValue = builder.Configuration["Jwt:EncryptionKey"];
    var issuer = builder.Configuration["Jwt:Issuer"];
    var audience = builder.Configuration["Jwt:Audience"];

    if (string.IsNullOrWhiteSpace(signingKeyValue))
        throw new InvalidOperationException("Jwt:Key must be configured.");
    if (string.IsNullOrWhiteSpace(encryptionKeyValue))
        throw new InvalidOperationException("Jwt:EncryptionKey must be configured.");
    if (string.IsNullOrWhiteSpace(issuer))
        throw new InvalidOperationException("Jwt:Issuer must be configured.");
    if (string.IsNullOrWhiteSpace(audience))
        throw new InvalidOperationException("Jwt:Audience must be configured.");

    byte[] encryptionKeyBytes;
    try
    {
        encryptionKeyBytes = Convert.FromBase64String(encryptionKeyValue);
    }
    catch (FormatException ex)
    {
        throw new InvalidOperationException("Jwt:EncryptionKey must be a valid Base64 value.", ex);
    }

    if (encryptionKeyBytes.Length != 32)
        throw new InvalidOperationException("Jwt:EncryptionKey must decode to exactly 32 bytes for A256KW.");

    var signingKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(signingKeyValue));
    var decryptionKey = new SymmetricSecurityKey(encryptionKeyBytes);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = signingKey,
        TokenDecryptionKey = decryptionKey,
        ClockSkew = TimeSpan.FromMinutes(1)
    };

});

builder.Services.AddAuthorization();
// Register project services, DbContexts and mappings
builder.Services.AddProjectServices(builder.Configuration);

// Distributed SQL Cache
builder.Services.AddDistributedSqlServerCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.SchemaName = "dbo";
    options.TableName = "SqlCache";
});

// CORS
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowSpecific", policy =>
//    {
//        policy.WithOrigins(
//            "https://demourl.com",
//            "http://localhost:5173",
//            "http://localhost:3000"
//            )
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecific", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
                new Uri(origin).Host == "localhost" ||
                origin == "https://demourl.com"
              )
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromSeconds(10);
    });
    options.RejectionStatusCode = 429;
});
builder.Services.AddHttpContextAccessor();
var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();
// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = string.Empty;
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "AtsProject v1");
    });

    
}

// HSTS — non-development only
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Security Headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
    await next();
});

app.UseHttpsRedirection();
app.UseCors("AllowSpecific");
app.UseAuthentication();        // ✅ 1st
app.UseAuthorization();         // ✅ 2nd
app.UseRateLimiter();
app.MapControllers();

app.Run();
