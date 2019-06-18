using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class Tab
	{
		public string Type { get; set; }
		public string Title { get; set; }
		public IEnumerable<string> Permissions { get; set; }
		public string FeatureFlag { get; set; }
	}
}
