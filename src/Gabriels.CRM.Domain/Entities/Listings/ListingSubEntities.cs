namespace Gabriels.CRM.Domain.Entities.Listings;

public class ListingNote
{
    public int IdListingNote { get; set; }
    public int IdListing { get; set; }
    public string Note { get; set; } = string.Empty;
    public int CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
}

public class PropertyWebsite
{
    public int IdPropertyWebsite { get; set; }
    public int IdListing { get; set; }
    public string? DomainName { get; set; }
    public string? Theme { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Url { get; set; }
}

public class PropertyWebsiteTheme
{
    public string IdTheme { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? PreviewImageUrl { get; set; }
}

public class ComingSoonPropertyWebsite
{
    public int IdComingSoon { get; set; }
    public int IdListing { get; set; }
    public string? DomainName { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LaunchDate { get; set; }
    public string? IdActiveListingMatched { get; set; }
}

public class ListingAmenity
{
    public int IdAmenity { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public bool IsSelected { get; set; }
}

public class ListingSearchFilters
{
    public IReadOnlyList<string> Statuses { get; set; } = [];
    public IReadOnlyList<string> PropertyTypes { get; set; } = [];
    public IReadOnlyList<string> Channels { get; set; } = [];
    public IReadOnlyList<string> Cities { get; set; } = [];
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}

public class RegionalCorporateAddress
{
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class ShowingAgent
{
    public int IdAppUser { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
}

public class DailyQuickLookByRegion
{
    public string RegionName { get; set; } = string.Empty;
    public IReadOnlyList<Listing> Listings { get; set; } = [];
}

public class ListingDraftStatus
{
    public int IdListing { get; set; }
    public string Step { get; set; } = "address";
    public bool IsComplete { get; set; }
    public DateTime? LastSaved { get; set; }
}

public class EnterListingOptions
{
    public IReadOnlyList<object> ListingTypes { get; set; } = [];
    public IReadOnlyList<object> Statuses { get; set; } = [];
    public IReadOnlyList<object> PropertyTypes { get; set; } = [];
    public IReadOnlyList<object> FinancialPeriods { get; set; } = [];
    public IReadOnlyList<object> OpenHouseTimes { get; set; } = [];
    public IReadOnlyList<object> OpenHouseTypes { get; set; } = [];
    public IReadOnlyList<object> PhoneTypes { get; set; } = [];
    public IReadOnlyList<object> Languages { get; set; } = [];
    public IReadOnlyList<object> Countries { get; set; } = [];
    public IReadOnlyList<object> RepresentationTypes { get; set; } = [];
    public IReadOnlyList<object> RecentLocations { get; set; } = [];
}
