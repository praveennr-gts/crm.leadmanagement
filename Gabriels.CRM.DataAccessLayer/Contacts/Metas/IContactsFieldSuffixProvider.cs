namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	public interface IContactsFieldSuffixProvider
	{
		string Keyword { get; }
		
		string Raw { get; }
	}
}