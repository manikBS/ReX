using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using ReXReportBuilder.Config;
using ReXReportBuilder.Repository;
using Microsoft.IdentityModel.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors();

builder.Services.AddDbContext<RexDbContext>(options =>
    options.UseNpgsql("Host=db;Port=5432;Database=backend;Username=backend;Password=backend"));

builder.Services.AddScoped<RexReportTemplateRepository>();
builder.Services.AddScoped<RexExecutionMetricRepository>();

IdentityModelEventSource.ShowPII = true;
builder.Services.AddAuthentication();
/*
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.Authority = "https://sweeping-boa-3.clerk.accounts.dev";
        options.Audience = "localhost:3000";
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidIssuer = "https://sweeping-boa-3.clerk.accounts.dev",
            ValidateIssuer = true,
            ValidAudience = "localhost:3000",
            ValidateAudience = true,
            ValidateLifetime = true,
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogError($"Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogWarning($"Authentication challenge triggered: {context.Error}");

                var token = context.Request.Headers["Authorization"];
                logger.LogWarning($"Authorization Header: {token}");
                return Task.CompletedTask;
            }
        };
    });

/*builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CustomPolicy", policy =>
        policy.RequireClaim("roles", "Admin"));
});*/
var app = builder.Build();

app.UseCors(cors => cors.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());


app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();

app.Run();