namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	class FieldSuffixProvider : IFieldSuffixProvider
	{
		private const string keyword = "keyword";
		private const string raw = "raw";

		public string Keyword => keyword;
		
		public string Raw => raw;
	}
}
