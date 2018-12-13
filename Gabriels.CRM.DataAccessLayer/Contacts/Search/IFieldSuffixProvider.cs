namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	interface IFieldSuffixProvider
	{
		string Keyword { get; }
		
		string Raw { get; }
	}
}