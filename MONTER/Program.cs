using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MONTER.Data;
using MONTER.Hubs;
using MONTER.Models;
using MONTER.Services.Auth;
using MONTER.Services.Message;
using MONTER.Services.MyProfile;
using MONTER.Services.Notification;
using MONTER.Services.Search;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

if (Environment.GetEnvironmentVariable("MONTER_KEY") == null || Environment.GetEnvironmentVariable("MONTER_KEY").ToString().Length < 32
    || Environment.GetEnvironmentVariable("FirebaseAdminSDKAddress") == null)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Create a \"MONTER_KEY\" and \"FirebaseAdminSDKAddress\" as EnviromentVariable or \"MONTER_KEY\" is not 256 bits => 32 characters");
    Console.ForegroundColor = ConsoleColor.White;
    return;
}

var builder = WebApplication.CreateBuilder(args);

//add scope
builder.Services.AddScoped<SignUp>();
builder.Services.AddScoped<Login>();
builder.Services.AddScoped<Search>();
builder.Services.AddScoped<Messager>();
builder.Services.AddScoped<MyProfile>();
builder.Services.AddScoped<Group>();
builder.Services.AddScoped<HashingService>();
builder.Services.AddScoped<PasswordHasher<object>>();
builder.Services.AddScoped<MONTER.Services.Notification.Notification>();




// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


//Database
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));


//jwt

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // JWT Validation
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = false,
        ValidateIssuerSigningKey = true,

        ValidIssuer = "Monter",
        ValidAudience = "MonterClient",

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("MONTER_KEY"))
        ),

        ClockSkew = TimeSpan.Zero
    };

    // SignalR JWT Support
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) &&
                (path.StartsWithSegments("/chathub") ||
                 path.StartsWithSegments("/profilehub") ||
                 path.StartsWithSegments("/grouphub") ||
                 path.StartsWithSegments("/notification")))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// Swagger JWT Configuration
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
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


//signalR
builder.Services.AddSignalR();

builder.Services.AddSignalR(hubOptions =>
{
    hubOptions.EnableDetailedErrors = true;
    hubOptions.MaximumReceiveMessageSize = 15 * 1024 * 1024;
});

//database
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapSwagger();
    app.UseSwaggerUI();
}

app.MapHub<ChatHub>("/chathub");
app.MapHub<ProfileHub>("/profilehub");
app.MapHub<GroupHub>("/grouphub");
app.MapHub<MONTER.Hubs.Notification>("/Notification");

//Firebase (Notification)
FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile(Environment.GetEnvironmentVariable("FirebaseAdminSDKAddress"))
});


app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("----------------------------------------------");
Console.ForegroundColor = ConsoleColor.White;

app.Run();

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("----------------------------------------------");
Console.ForegroundColor = ConsoleColor.White;
