using EmployeeEvidence.Server.Data;
using EmployeeEvidence.Server.Services;
using EmployeeEvidence.Server.Services.Abstractions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EmployeeEvidence.Server
{
    public class Program
    {
        private const string CorsEmployeePolicy = nameof(CorsEmployeePolicy);

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .CreateLogger();

            builder.Host.UseSerilog((context, config) =>
            {
                config.ReadFrom.Configuration(context.Configuration)
                      .Enrich.FromLogContext();
            });

            try
            {
                Log.Information("Starting server");

                builder.Services.AddDbContextFactory<EmployeeDbContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeEvidence")));

                builder.Services.AddHttpClient<IIPService, IPService>();

                builder.Services.AddControllers();

                builder.Services.AddCors(options =>
                {
                    options.AddPolicy(CorsEmployeePolicy, policy =>
                    {
                        var origins = builder.Configuration.GetSection("ClientURLs").Get<string[]>();
                        policy.WithOrigins(origins ?? [])
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials();
                    });
                });

                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();

                var app = builder.Build();

                RunDbMigrations(app.Services);

                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        context.Response.ContentType = "application/problem+json";

                        var feature = context.Features.Get<IExceptionHandlerFeature>();
                        var error = feature?.Error;

                        Log.Error(error, "Unhandled exception");

                        var problem = new ProblemDetails
                        {
                            Title = "An unexcpected error occured",
                            Detail = app.Environment.IsDevelopment() ? error?.ToString() : null,
                            Status = StatusCodes.Status500InternalServerError
                        };

                        await JsonSerializer.SerializeAsync(context.Response.Body, problem, jsonOptions);
                    });
                });

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseHttpsRedirection();

                app.UseCors(CorsEmployeePolicy);

                app.UseAuthorization();

                app.MapControllers();

                app.Run();

                return;
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Server terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void RunDbMigrations(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            try
            {
                var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
                context.Database.Migrate();
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred while running database migrations");
            }
        }
    }
}
