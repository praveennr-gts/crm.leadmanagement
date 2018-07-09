using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickSearchResultSection : IBusinessEntity
	{
		public string Name { get; set; }
		public IEnumerable<QuickSearchResultItem> Results { get; set; }
	}
}