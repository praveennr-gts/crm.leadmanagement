using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public class ContactCollectionConsultantProcessor : IContactCollectionConsultantProcessor
	{
		private readonly IAccountDAL _accountDAL;

		public ContactCollectionConsultantProcessor(IAccountDAL accountDAL, IConfigurationBL configurationBL)
		{
			_accountDAL = accountDAL;
		}

		public async Task ProcessAsync(IEnumerable<Contact> contacts)
		{
			var contactsToBeProcessed = contacts.Where(contact => contact.IdAppUserConsultant > 0);
			if (contactsToBeProcessed.Any())
			{
				var appUsersDictionary = (await _accountDAL.GetApplicationUsersByIdsAsync(contactsToBeProcessed
																							.Select(c => new IntValueInfo { Value = (int)c.IdAppUserConsultant })
																							.Distinct()))
											.ToDictionary(appUser => appUser.IdAppUser, value => value);

				foreach (var contact in contactsToBeProcessed.Where(contact => appUsersDictionary.ContainsKey(contact.IdAppUserConsultant.Value)))
				{
					var appUser = appUsersDictionary[contact.IdAppUserConsultant.Value];
					contact.Consultant = string.Format("{0} {1}", appUser.FirstName, appUser.LastName);
				};
			}
		}
	}
}
