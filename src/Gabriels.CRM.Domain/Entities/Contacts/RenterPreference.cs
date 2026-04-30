namespace Gabriels.CRM.Domain.Entities.Contacts;

public class RenterPreference
{
    public List<ListingPreference> ListingPreferences { get; set; } = [];
    public decimal? Budget { get; set; }
    public int? IdLevelOfInterest { get; set; }
}
