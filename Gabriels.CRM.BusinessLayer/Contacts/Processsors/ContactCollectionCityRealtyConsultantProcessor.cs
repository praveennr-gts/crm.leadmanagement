using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using System;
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
			Func<SecondaryOwner, bool> isCityRealtyConsultant =
				consultant => consultant.AssignmentType == SecondaryOwnerAssignmentType.CityRealty &&
							!string.IsNullOrEmpty(consultant.IdAgent);
			var contactsToBeProcessed = contacts.Where(
				contact => !contact.SecondaryOwners.IsNullOrEmpty()
							&& contact.SecondaryOwners.Any(isCityRealtyConsultant)).ToList();
			if (contactsToBeProcessed.Any())
			{
				var appUsersDictionary = (await _accountDAL.GetApplicationUsersByIdsAsync(
					contactsToBeProcessed.Select(
							c => new IntValueInfo
							{
								Value = c.SecondaryOwners.Where(isCityRealtyConsultant).Select(so => so.IdAppUser).First()
							})
						.Distinct())).ToDictionary(appUser => appUser.IdAppUser, value => value);

				foreach (var contact in contactsToBeProcessed)
				{
					var consultant = contact.SecondaryOwners.Where(isCityRealtyConsultant).First();

					if (appUsersDictionary.ContainsKey(consultant.IdAppUser))
					{
						var appUser = appUsersDictionary[consultant.IdAppUser];
						contact.Consultant = string.Format("{0} {1}", appUser.FirstName, appUser.LastName);
					}
				};
			}
		}
	}
}
