using Contracts;
using Meilisearch;
using SearchService.Models;

namespace SearchService.Handlers;

public class AuctionFinishedHandler
{
    public async Task Handle(AuctionFinished message, MeilisearchClient client)
    {
        var auction = await client.Index("item").GetDocumentAsync<Item>(message.AuctionId)
            ?? throw new InvalidOperationException("Could not find auction");
        if(message.ItemSold)
        {
            auction.Winner = message.Winner;
            auction.SoldAmount = message.Amount;
        }
        auction.Status = "Finished";
        await client.Index("items").UpdateDocumentsAsync([auction]);
    }
}