using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using restApi.Services;
using System.Text;

namespace restApi;

public class Program
{
    private const string Policy = "AllowAll";

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // --JWT Authentication
        var jwtSettings = builder.Configuration.GetSection("Jwt");
        var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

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
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
        });

        builder.Services.AddAuthorization();

        // Add services to the container.

        // --CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy(name: Policy,
                                      policy =>
                                      {
                                          policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                                      });
        });

        // --Database connection string and dependency injection for the MeasurementsRepoDbEfCore
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' blev ikke fundet.");
        builder.Services.AddDbContext<MeasurementsDbContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddScoped<IMeasurementsRepo, MeasurementsRepoDbEfCore>();

        builder.Services.AddControllers();

        // --Swagger
        builder.Services.AddEndpointsApiExplorer();
        //builder.Services.AddSwaggerGen();
        builder.Services.AddSwaggerGen(opt =>
        {
            opt.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

            opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Indtast din JWT token"
            });

            opt.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
            {
                {
                new OpenApiSecuritySchemeReference("Bearer", doc),
                new List<string>()
                }
            });
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        // --StartMockdataFeeder
        //builder.Services.AddHostedService<MockDataFeedService>();

        var app = builder.Build();

        // --Swagger pt 2
        app.UseSwagger();
        app.UseSwaggerUI();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        // --CORS part 2
        app.UseCors(Policy);

        app.UseAuthorization();

        // --JWT Authentication part 2
        app.UseAuthentication(); // Checks "Who are you?"
        app.UseAuthorization();  // Checks "Are you allowed to be here?"


        app.MapControllers();

        app.Run();
    }
}
