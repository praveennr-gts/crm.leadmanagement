using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickSearchResultSection : IBusinessEntity
	{
		public string Name { get; set; }
		public IEnumerable<QuickSearchResultItem> Results { get; set; }
		public IEnumerable<Task<IEnumerable<QuickSearchResultItem>>> Tasks { get; set; }
	}
}