using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Lead
{
	public class FilteredTableSearchResult
	{
		public IEnumerable<LeadReferral> Data;
		public int TotalResults;
	}
}
