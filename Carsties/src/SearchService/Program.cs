using Meilisearch;
using SearchService.Data;
using SearchService.EndPoints;
using SearchService.Models;
using SearchService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton(sp => 
    {
        var config = sp.GetRequiredService<IConfiguration>();
        return new MeilisearchClient(
            config["Meilisearch:Url"],
            config["Meilisearch:ApiKey"]);
    });
    builder.Services.AddHttpClient<AuctionSvcHttpClient>()
        .AddStandardResilienceHandler(options => 
        {
            options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(3);
            options.Retry.MaxRetryAttempts = 5;
            options.Retry.Delay = TimeSpan.FromSeconds(10);
            options.Retry.OnRetry = args =>
            {
                Console.WriteLine(
                    $"Auction svc unavailable, Retry {args.AttemptNumber + 1}/5");
                return default;
                
            };
            
        });
var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGet("/api/search", SearchEndPoints.GetSearchResult);
app.MapGet("/api/search/{id}", SearchEndPoints.GetAuctionById);

// app.MapGet("/api/search", async (MeilisearchClient client, string? searchTerm) =>
//     {
//         var query = new SearchQuery();
//         var result = await client.Index("items")
//             .SearchAsync<Item>(searchTerm ?? string.Empty, query);
//         
//         return Results.Ok(new
//         {
//            results = result.Hits 
//         });
//     });
try
{
    //await DbInitializer.InitDb(app);
    await DbInitializer.ConfigureIndex(app);
}
catch (Exception e)
{
    Console.WriteLine($"Failed to seed search: {e.Message}");
    throw;
}

_ = Task.Run(async () => 
    {
       try
       {
           await DbInitializer.FetchMissingAuction(app);
       }
       catch(Exception e)
       {
           Console.WriteLine($"Failed to seed search: {e.Message}");
       }
    });
app.Run();

// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };

// app.MapGet("/weatherforecast", () =>
// {
//     var forecast = Enumerable.Range(1, 5).Select(index =>
//             new WeatherForecast
//             (
//                 DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//                 Random.Shared.Next(-20, 55),
//                 summaries[Random.Shared.Next(summaries.Length)]
//             ))
//         .ToArray();
//     return forecast;
// });



// record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//     public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }