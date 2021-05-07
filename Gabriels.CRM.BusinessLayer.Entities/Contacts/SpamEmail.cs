using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class SpamEmail : IBusinessEntity
	{
		public string Email { get; set; }

		public int ContactCount { get; set; }
	}
}
