using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickSearchResult : IBusinessEntity
	{
		public IEnumerable<QuickSearchResultSection> Sections { get; set; }
	}
}