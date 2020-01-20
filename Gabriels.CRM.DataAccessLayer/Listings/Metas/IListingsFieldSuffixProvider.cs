namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	interface IListingsFieldSuffixProvider
	{
		string Language { get; }
		
		string Suggest { get; }
	}
}