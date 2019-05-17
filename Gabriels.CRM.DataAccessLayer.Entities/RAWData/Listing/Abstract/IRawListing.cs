using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements.RentalPeriod;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Abstract
{
    public interface IRawListing : IRawSalesRecord
    {
        new ListingAdvertiser Advertiser { get; }
        BuildingOrCommunity BuildingOrCommunity { get; }
        new ListingFeatures Features { get; }
        ListingFlags Flags { get; }
        new ListingMedia Media { get; }
        new ListingMeta Meta { get; }
        OpenHouse[] OpenHouses { get; }
        ListingPrice Price { get; }
        ListingSizes Size { get; }
        RentalInfo Rental { get; }
    }
}