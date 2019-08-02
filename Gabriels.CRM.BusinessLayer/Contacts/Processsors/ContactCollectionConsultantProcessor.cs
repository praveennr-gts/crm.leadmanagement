using Castle.Core.Internal;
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
		private readonly IConfigurationBL _configurationBL;

		public ContactCollectionConsultantProcessor(IAccountDAL accountDAL, IConfigurationBL configurationBL)
		{
			_accountDAL = accountDAL;
			_configurationBL = configurationBL;
		}

		public async Task ProcessAsync(IEnumerable<Contact> contacts)
		{
			if (contacts.IsNullOrEmpty()) return;

			var contactsToBeProcessed = new List<Contact>();
			var idAppUsers = new List<int>();
			if (_configurationBL.IsConfigurationFeatureEnabled("enableCityRealtyConsultantDisplayOnContactManager"))
			{
				contactsToBeProcessed = contacts.Where(item => !item.SecondaryOwners.IsNullOrEmpty()
													&& item.SecondaryOwners.Where(i => i.AssignmentType == "city-realty").Any()).ToList();
				idAppUsers = contactsToBeProcessed
									.Select(c => c.SecondaryOwners.Select(so => so.IdAppUser).First())
									.Distinct().ToList();
			}
			else
			{
				contactsToBeProcessed = contacts.Where(item => item.IdAppUserConsultant > 0).ToList();
				idAppUsers = contactsToBeProcessed.ToList().ConvertAll(item => (int)item.IdAppUserConsultant).Distinct().ToList();
			}

			if (idAppUsers.Any())
			{
				var appUsersDictionary = (await _accountDAL.GetApplicationUsersByIdsAsync(idAppUsers.ToList().ConvertAll(item => new IntValueInfo { Value = item })))
										.ToDictionary(key => key.IdAppUser, value => value);

				foreach (var contact in contactsToBeProcessed)
				{
					var idAppUser = _configurationBL.IsConfigurationFeatureEnabled("enableCityRealtyConsultantDisplayOnContactManager")
										? contact.SecondaryOwners.First().IdAppUser
										: contact.IdAppUserConsultant.Value;
					if (appUsersDictionary.ContainsKey(idAppUser))
					{
						var appUser = appUsersDictionary[idAppUser];

						contact.Consultant = string.Format("{0} {1}", appUser.FirstName, appUser.LastName);
					}
				}
			}
		}
	}
}
