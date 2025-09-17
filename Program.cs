using System.Text;
using AuthAPI.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins("https://localhost:7264")
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});
// Add services
builder.Services.AddControllers();

// Use Swashbuckle instead of OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "AuthAPI",
        Version = "v1"
    });
});

// Add logging
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//Identity configuration
builder.Services.AddIdentity<ApplicationUser,IdentityRole>(options=>
{
    options.Password.RequireDigit =false;
    options.Password.RequireLowercase =false;
    options.Password.RequireUppercase =false;
    options.Password.RequireNonAlphanumeric =false;
    options.Password.RequiredLength = 1;//set to a very low value if needed
    options.Password.RequiredUniqueChars = 0;//No unique characters required

}).AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

//JWT configuration
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = false,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.
        GetBytes(builder.Configuration["Jwt:key"]))
    };
});


var app = builder.Build();

// Add request logging middleware
app.Use(async (context, next) =>
{
    app.Logger.LogInformation($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
});

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthAPI v1");
        c.RoutePrefix = "swagger";
    });
}
app.UseCors("AllowSpecificOrigin");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();