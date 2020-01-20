namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	interface IContactsFieldSuffixProvider
	{
		string Keyword { get; }
		
		string Raw { get; }
	}
}