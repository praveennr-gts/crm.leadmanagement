using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactValidator
	{
		public IEnumerable<FieldValidator> FieldValidators { get; set; }
	}
}
