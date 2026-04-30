namespace Gabriels.CRM.Domain.Entities.Contacts;

public class LandlordPreference
{
    public List<ListingPreference> ListingPreferences { get; set; } = [];
    public int? IdLevelOfInterest { get; set; }
}
