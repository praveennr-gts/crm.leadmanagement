using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactPhoneType : IKey
	{
		public int IdPhoneType { get; set; }
		public string Name { get; set; }
		public string Key { get; set; }
	}
}
