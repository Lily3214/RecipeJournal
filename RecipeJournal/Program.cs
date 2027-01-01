using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using RecipeJournal.Interfaces;
using RecipeJournal.Repositories;
using RecipeJournal.Services;

namespace RecipeJournal
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            // Register Blazor root components
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // Register HTTP client
            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri(
                    builder.HostEnvironment.BaseAddress)
            });

            // Register repositories
            builder.Services.AddScoped<
                ICategoryRepository, CategoryRepository>();

            builder.Services.AddScoped<
                IRecipeRepository, RecipeRepository>();

            builder.Services.AddScoped<
                IRecipeEntryRepository, RecipeEntryRepository>();

            // Register services
            builder.Services.AddScoped<CategoryService>();
            builder.Services.AddScoped<RecipeService>();
            builder.Services.AddScoped<RecipeEntryService>();

            // Build and start the application
            await builder.Build().RunAsync();
        }
    }
}
