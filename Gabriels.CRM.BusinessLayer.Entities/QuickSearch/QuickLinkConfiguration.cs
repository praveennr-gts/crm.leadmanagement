using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.QuickSearch
{
	public class QuickLinkConfiguration : IBusinessEntity
	{
		public string Name { get; set; }
		public string Url { get; set; }
		public IEnumerable<string> Permissions { get; set; }
	}
}