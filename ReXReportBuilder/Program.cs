using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using ReXReportBuilder.Config;
using ReXReportBuilder.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors();

builder.Services.AddDbContext<RexDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Host=db;Port=5432;Database=backend;Username=backend;Password=backend")));

builder.Services.AddScoped<RexReportTemplateRepository>();
builder.Services.AddScoped<RexExecutionMetricRepository>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.Authority = "sweeping-boa-3.clerk.accounts.dev";
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = "sweeping-boa-3.clerk.accounts.dev",
            ValidAudience = "sk_test_CMZNFVeRAmKKrz45AwxECneOXijJS8XasXWyR5KJs4"
        };
    });

builder.Services.AddAuthorization();
var app = builder.Build();

app.UseCors(cors => cors.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());


app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseAuthentication();

app.Run();