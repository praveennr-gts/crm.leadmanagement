namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	class FieldSuffixProvider : IFieldSuffixProvider
	{
		private const string keyword = "keyword";
		private const string raw = "raw";

		public string Keyword
		{
			get
			{
				return keyword;
			}
		}

		public string Raw
		{
			get
			{
				return raw;
			}
		}
	}
}
