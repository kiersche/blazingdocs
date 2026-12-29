using blazingdocs.Repositories;
using blazingdocs.ApplicationServices;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using blazingdocs.Repositories.Files;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace blazingdocs.UI.Server;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllersWithViews();
        builder.Services.AddRazorPages();
        builder.Services.AddRepositories(builder.Configuration.GetConnectionString("Blazingdocs"));
        builder.Services.AddApplicationServices();

        builder.Services.AddOptions<FileStorageConfiguration>()
            .Bind(builder.Configuration)
            .Validate(options => !string.IsNullOrWhiteSpace(options.StorageRootPath) &&
                                 Path.IsPathFullyQualified(options.StorageRootPath),
                      "StorageRootPath must be an absolute directory path.")
            .ValidateOnStart();

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.Use(async (context, next) =>
        {
            try
            {
                await next(context);
            }
            catch (Domain.Documents.DocumentValidationException exception)
            {
                await Results.BadRequest(exception.Message).ExecuteAsync(context);
            }
            catch (Domain.CatalogEntryNotFoundException exception)
            {
                await Results.NotFound(exception.Message).ExecuteAsync(context);
            }
            catch (Domain.CatalogConflictException exception)
            {
                await Results.Conflict(exception.Message).ExecuteAsync(context);
            }
        });

        app.UseStaticFiles();

        app.UseRouting();


        app.MapRazorPages();
        app.MapControllers();
        app.MapFallbackToFile("client/index.html");

        app.Run();
    }
}
