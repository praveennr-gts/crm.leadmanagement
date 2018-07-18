using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickSearchResultItem : IBusinessEntity
	{
		public string Id { get; set; }

		public string Title { get; set; }

		public string SubTitle { get; set; }

		public string SearcherTypeName { get; set; }
	}
}