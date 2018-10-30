using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactPurchaseType : IKey
	{
		public int IdPurchaseType { get; set; }
		public string Name { get; set; }
		public string Key { get; set; }
	}
}