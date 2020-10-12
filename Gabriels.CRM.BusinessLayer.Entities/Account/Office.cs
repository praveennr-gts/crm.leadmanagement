using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class Office : IBusinessEntity
	{
		public int IdAccountGroup { get; set; }

		public int IdAccount { get; set; }

		public string AccountName { get; set; }

		public string AccountHierarchy { get; set; }

	}
}