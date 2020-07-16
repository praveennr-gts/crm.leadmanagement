using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processors
{
	public class ContactPhoneProcessor: BaseBL, IContactPhoneProcessor
	{
		private readonly IContactsDAL _contactsDAL;

		public ContactPhoneProcessor()
		{
		}

		public ContactPhoneProcessor(IContactsDAL contactsDAL)
		{
			_contactsDAL = contactsDAL;
		}

		public bool HasContactDuplicatedPhoneNumbers(Contact contact)
		{
			if (!(contact?.Phones?.Any() ?? false))
			{
				return false;
			}

			var numericPhoneNumbers = new List<string>();
			foreach (var newNumber in contact.Phones
				.Where(contactPhone => !string.IsNullOrWhiteSpace(contactPhone.Phone))
				.Select(contactPhone => Regex.Replace(contactPhone.Phone, "[^\\d]", string.Empty)))
			{
				if (numericPhoneNumbers.Contains(newNumber))
				{
					return true;
				}

				numericPhoneNumbers.Add(newNumber);
			}

			return false;
		}

		public async Task<IEnumerable<ContactPhone>> GetContactPhonesByIdContactAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactPhonesByIdContactAsync(idContact);
			return Mapper.Map<IEnumerable<ContactPhone>>(result);
		}
	}
}
