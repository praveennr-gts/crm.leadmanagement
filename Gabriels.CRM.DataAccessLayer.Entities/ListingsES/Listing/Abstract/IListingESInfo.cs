using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Abstract
{
    public interface IListingESInfo : IRawSalesRecord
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