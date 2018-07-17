using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickSearcherConfiguration : IBusinessEntity
	{
		public string TypeName { get; set; }
		public string UrlFormat { get; set; }
		public IEnumerable<string> Permissions { get; set; }
		public int ResultCount { get; set; }
	}
}