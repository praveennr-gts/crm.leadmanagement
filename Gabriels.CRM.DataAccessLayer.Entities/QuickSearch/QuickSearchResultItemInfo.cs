using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.QuickSearch
{
	public class QuickSearchResultItemInfo : IEntity
	{
		public string Id { get; set; }

		public string Title { get; set; }

		public string SubTitle { get; set; }
	}
}