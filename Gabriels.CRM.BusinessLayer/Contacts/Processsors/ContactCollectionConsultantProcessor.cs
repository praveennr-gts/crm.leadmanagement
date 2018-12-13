using Castle.Core.Internal;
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

		public ContactCollectionConsultantProcessor(IAccountDAL accountDAL)
		{
			_accountDAL = accountDAL;
		}

		public async Task ProcessAsync(IEnumerable<Contact> contacts)
		{
			if (contacts.IsNullOrEmpty()) return;

			var contactsToBeProcessed = contacts.Where(item => item.IdAppUserConsultant > 0);

			var idAppUsers = contactsToBeProcessed.ToList().ConvertAll(item => (int)item.IdAppUserConsultant).Distinct();

			if (idAppUsers.Any())
			{
				var appUsersDictionary = (await _accountDAL.GetApplicationUsersByIdsAsync(idAppUsers.ToList().ConvertAll(item => new IntValueInfo { Value = item })))
										.ToDictionary(key => key.IdAppUser, value => value);

				foreach (var contact in contactsToBeProcessed)
				{
					if (appUsersDictionary.ContainsKey(contact.IdAppUserConsultant.Value))
					{
						var appUser = appUsersDictionary[contact.IdAppUserConsultant.Value];

						contact.Consultant = string.Format("{0} {1}", appUser.FirstName, appUser.LastName);
					}
				}
			}
		}
	}
}
