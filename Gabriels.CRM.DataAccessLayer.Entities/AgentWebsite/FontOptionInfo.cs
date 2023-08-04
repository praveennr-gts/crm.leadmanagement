using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
	public class FontOptionInfo
	{
		public int IdWebsite { get; set; }

		public string Name { get; set; }

		public List<FontSourceInfo> SourceList { get; set; }

		public FontOptionInfo()
		{
			SourceList = new List<FontSourceInfo>();
		}
	}
}
