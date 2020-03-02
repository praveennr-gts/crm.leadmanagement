using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public class ContactCollectionCityRealtyConsultantProcessor : IContactCollectionCityRealtyConsultantProcessor
	{
		private readonly IAccountDAL _accountDAL;

		public ContactCollectionCityRealtyConsultantProcessor(IAccountDAL accountDAL)
		{
			_accountDAL = accountDAL;
		}

		public async Task ProcessAsync(IEnumerable<Contact> contacts)
		{
			var contactsToBeProcessed = contacts.Where(
				contact => !contact.SecondaryOwners.IsNullOrEmpty()
							&& !string.IsNullOrEmpty(contact.IdAgent)
							&& contact.SecondaryOwners.Any(
								i => i.AssignmentType == SecondaryOwnerAssignmentType.CityRealty)).ToList();
			if (contactsToBeProcessed.Any())
			{
				var appUsersDictionary = (await _accountDAL.GetApplicationUsersByIdsAsync(contactsToBeProcessed
																							.Select(c => new IntValueInfo { Value = c.SecondaryOwners.Select(so => so.IdAppUser).First() })
																							.Distinct()))
											.ToDictionary(appUser => appUser.IdAppUser, value => value);

				foreach (var contact in contactsToBeProcessed)
				{
					var idAppUser = contact.SecondaryOwners.First().IdAppUser;
					if (appUsersDictionary.ContainsKey(idAppUser))
					{
						var appUser = appUsersDictionary[idAppUser];
						contact.Consultant = string.Format("{0} {1}", appUser.FirstName, appUser.LastName);
					}
				};
			}
		}
	}
}
