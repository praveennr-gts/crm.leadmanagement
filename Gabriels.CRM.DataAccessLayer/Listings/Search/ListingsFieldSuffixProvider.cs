namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	class ListingsFieldSuffixProvider : IListingsFieldSuffixProvider
	{
		private const string language = "eng";
		private const string suggest = "suggest";

		public string Language
		{
			get
			{
				return language;
			}
		}

		public string Suggest
		{
			get
			{
				return suggest;
			}
		}
	}
}
