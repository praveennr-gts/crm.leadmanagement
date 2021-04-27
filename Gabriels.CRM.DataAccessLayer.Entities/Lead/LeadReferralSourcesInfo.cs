using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LeadReferralSourcesInfo : IEntity
	{
		public int IdSource { get; set; }
		public string Name { get; set; }
	}
}
