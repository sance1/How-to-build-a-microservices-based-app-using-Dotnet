using System.Text.Json;
using Meilisearch;
using SearchService.Models;
using SearchService.Services;

namespace SearchService.Data;

public class DbInitializer
{
    private const string IndexUid = "items";
    //public static async Task InitDb(WebApplication app)
    public static async Task ConfigureIndex(WebApplication app)
    {
        var client = app.Services.GetRequiredService<MeilisearchClient>();
         var index = client.Index(IndexUid);
         
         var settingsTask = await index.UpdateSettingsAsync(new Settings()
         {
             SearchableAttributes = ["make", "model", "description"],
             FilterableAttributes = ["seller", "winner", "status", "auctionEnd"],
             SortableAttributes = ["auctionEnd", "currentHighBid", "createdAt", "updatedAt", "make", "model"]
         });
         await client.WaitForTaskAsync(settingsTask.TaskUid);
        // if(await IndexHasDocuments(client))
        // {
        //     Console.WriteLine("Search index already has documents. Seeding skipped");
        //     return;
        // }
        // var path = Path.Combine(AppContext.BaseDirectory, "Data", "auctions.json");
        // await using var stream = File.OpenRead(path);
        // var options = new JsonSerializerOptions{PropertyNameCaseInsensitive = true};
        // var items = await JsonSerializer.DeserializeAsync<List<Item>>(stream, options);
       

    }
    
    public static async Task FetchMissingAuction(WebApplication app)
    {
        var client = app.Services.GetRequiredService<MeilisearchClient>();
         var index = client.Index(IndexUid);
          using var scope = app.Services.CreateScope();
                 var auctionSvc = scope.ServiceProvider.GetRequiredService<AuctionSvcHttpClient>();
                 
                 var items = await auctionSvc.GetItemsForSearch();
                 
                 if(items.Count == 0)
                 {
                     //Console.WriteLine("No items found. Seeding skipped");
                     Console.WriteLine("Search index is up to date with the AuctionService");
                     return;
                 }
                 var addTask = await index.AddDocumentsAsync(items, primaryKey: "id");
                 await client.WaitForTaskAsync(addTask.TaskUid);
                 Console.WriteLine($"Search index populated with {items.Count} items");
    }
    // private static async Task<bool> IndexHasDocuments(MeilisearchClient client)
    // {
    //     var indexes = await client.GetAllIndexesAsync();
    //     if(indexes.Results.All(i => i.Uid != IndexUid)) return false;
    //     
    //     var stats = await client.Index(IndexUid).GetStatsAsync();
    //     return stats.NumberOfDocuments > 0;
    // }
}