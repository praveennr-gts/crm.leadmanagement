using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Abstract;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements.RentalPeriod;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Abstract
{
    public interface IListingES : IRawSalesRecord
    {
        new ListingAdvertiser Advertiser { get; }
        BuildingOrCommunity BuildingOrCommunity { get; }
        new ListingFeatures Features { get; }
        ListingFlags Flags { get; }
        new ListingMedia Media { get; }
        new ListingMeta Meta { get; }
        OpenHouse[] OpenHouses { get; }
        //ListingPrice Price { get; }
        ListingSizes Size { get; }
        RentalInfo Rental { get; }
    }
}