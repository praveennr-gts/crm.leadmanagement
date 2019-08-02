namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	interface IFieldSuffixProvider
	{
		string Keyword { get; }
		
		string Raw { get; }
	}
}