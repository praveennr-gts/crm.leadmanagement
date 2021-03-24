using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LeadReferralCategoryInfo : IEntity
	{
		public int IdCategory { get; set; }
		public string Name { get; set; }
	}
}
