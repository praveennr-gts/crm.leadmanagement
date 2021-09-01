using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Sharing
{
	public class ShareUser: IBusinessEntity
	{
		public int IdAppUser { get; set; }

		public string Name { get; set; }

		public string IdAgent { get; set; }
	}
}
