using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LeadStatsCountInfo : IEntity
	{
		public string Name { get; set; }
		public int CNT { get; set; }
	}
}
