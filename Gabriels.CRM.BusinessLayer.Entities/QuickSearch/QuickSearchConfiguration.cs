using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickSearchConfiguration : IBusinessEntity
	{
		public IEnumerable<QuickSearchSectionConfiguration> Sections { get; set; }

		public IEnumerable<QuickLinkConfiguration> QuickLinks { get; set; }
	}
}