using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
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


        builder.Services.AddControllers();

        // --Dependency Injection
        builder.Services.AddSingleton<MeasurementsRepoList>(new MeasurementsRepoList());
        // --StartMockdataFeeder
        builder.Services.AddHostedService<MockDataFeedService>();

        var app = builder.Build();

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
