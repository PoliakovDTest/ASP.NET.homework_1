using homework_1.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;


public class Program
{
    public static void Main(string[] args)
    {
        const string versionApi = "v1";
        
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddRazorPages();

        builder.Services.AddControllersWithViews();
        
        builder.Services.AddSession();
        
        builder.Services.AddOpenApi();


        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc(versionApi, new OpenApiInfo { Title = builder.Environment.ApplicationName, Version = versionApi });
        });

        var app = builder.Build();


        if (!app.Environment.IsDevelopment())
        {
          
        }
        
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint($"/swagger/{versionApi}/swagger.json",
                $"{builder.Environment.ApplicationName} {versionApi}");
            c.RoutePrefix = "swagger"; // Доступ по /swagger
        });
        


        
        


        app.UseStaticFiles();
        app.UseRouting();
        
        app.UseSession();
        
        
        app.MapOpenApi();
        app.MapControllers();
        app.MapRazorPages();

        List<Astronaut> astronauts =
        [
            new() { Name = "Steve", Specializations = ["Biologist", "Physician"] },
            new() { Name = "John", Specializations = ["Footballer", "Alchemist"] },
            new() { Name = "Dave", Specializations = ["Alchemist", "Biologist"] },
            new() { Name = "Bob", Specializations = ["Physician", "Footballer"] }
        ];

        List<CosmoNews> cosmoNews =
        [
            new()
            {
                Id = 1,
                Title = "Astro birthday",
                Content =
                    "Lorem ipsum dolor sit amet consectetur adipisicing elit. Amet alias repellat quam omnis eum natus sit perspiciatis velit optio deserunt quibusdam voluptate in, quisquam tenetur."
            },
            new()
            {
                Id = 2,
                Title = "Astro party",
                Content =
                    "Illum nemo commodi dignissimos dolorem, sed officia quae ad nisi in numquam. Dolores architecto id accusantium? Quo ipsa fugit eum? Velit quidem saepe sed dolorum?"
            },
            new()
            {
                Id = 3,
                Title = "Astro weekend",
                Content =
                    "Velit deserunt fugit accusantium unde corrupti temporibus dolor, voluptates qui atque nesciunt odio, reiciendis officia maxime, magnam commodi perspiciatis voluptas veritatis voluptatibus inventore iste nemo."
            },
            new()
            {
                Id = 4,
                Title = "Astro day",
                Content =
                    "Corrupti ut temporibus dicta autem tempora recusandae expedita rem ad suscipit natus nostrum vel sit, officia quia repudiandae iste a sed dignissimos dolores vero? Totam."
            },
            new()
            {
                Id = 5,
                Title = "Astro monday",
                Content =
                    "Natus nemo adipisci quis ipsum quisquam exercitationem amet officia? Alias quasi deleniti in ipsam sit dolorem maxime iure! Aliquid reprehenderit nemo accusamus, nesciunt dicta veniam.\n"
            }
        ];
        
        app.MapGet("/news/latest", (HttpContext httpContext) => cosmoNews.Last())
            .WithName("GetLatestNews");
        app.MapGet("/news/{id:int}",
                (HttpContext httpContext) => cosmoNews.Where((news, id) => id == news.Id).FirstOrDefault())
            .WithName("GetNewsById");
        app.MapGet("/astronauts", (HttpContext httpContext) => astronauts)
            .WithName("GetAstronauts");

        
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Crew}/{action=Index}/{id?}");
        
        app.MapGet("/", () => Results.Redirect("/MissionSignUp"));

        app.Run();
    }
}