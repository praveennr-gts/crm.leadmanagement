namespace Gabriels.CRM.Domain.Entities.Listings;

public class CrossMarketingListingShareOption
{
    public int IsSharedGlobally { get; set; }
    public List<CrossMarketingListingShareUser> Users { get; set; } = [];
}
