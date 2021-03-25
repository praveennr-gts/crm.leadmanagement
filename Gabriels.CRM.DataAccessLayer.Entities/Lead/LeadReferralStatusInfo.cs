using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LeadReferralStatusInfo : IEntity
	{
		public int IdContactStatus { get; set; }
		public string Name { get; set; }
	}
}
