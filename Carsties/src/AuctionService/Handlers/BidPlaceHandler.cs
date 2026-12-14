using AuctionService.Data;
using Contracts;

namespace AuctionService.Handlers;

public class BidPlaceHandler
{
    public async Task Handle(BidPlaced message, AuctionDbContext dbContext)
    {
        var auction = await dbContext.Auctions.FindAsync(message.AuctionId)
            ?? throw new InvalidOperationException("Aucton not found");

        if (message.BidStatus.Contains("Accepted") && message.Amount > auction.CurrentHighBid)
        {
            auction.CurrentHighBid = message.Amount;
            await dbContext.SaveChangesAsync();
        }
    }
}