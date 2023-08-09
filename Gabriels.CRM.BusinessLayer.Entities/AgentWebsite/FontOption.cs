using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	public class FontOption
	{
		public string Name { get; set; }

		public List<FontSource> SourceList { get; set; }

		public FontOption()
		{
			SourceList = new List<FontSource>();
		}

	}
}
