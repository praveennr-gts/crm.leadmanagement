using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickSearchSectionConfiguration : IBusinessEntity
	{
		public string Name { get; set; }
		public IEnumerable<QuickSearcherConfiguration> Searchers { get; set; }
	}
}