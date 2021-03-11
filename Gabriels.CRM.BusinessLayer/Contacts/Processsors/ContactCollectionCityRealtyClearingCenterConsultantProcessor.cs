using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.Common.Constants;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public class ContactCollectionCityRealtyClearingCenterConsultantProcessor : IContactCollectionCityRealtyClearingCenterConsultantProcessor
	{
		private readonly IAccountBL _accountBL;
		
		private static readonly Func<SecondaryOwner, string, bool> isConsultant = (consultant, assignmentType) => consultant.AssignmentType == assignmentType && !string.IsNullOrEmpty(consultant.IdAgent);
		
		private static readonly Func<SecondaryOwner, string, bool> isManager = (manager, assignmentType) => manager.AssignmentType == assignmentType && string.IsNullOrEmpty(manager.IdAgent);

		private static readonly Func<IEnumerable<SecondaryOwner>, SecondaryOwner> ownerSelector = secondaryOwners =>
		{
			var ownerCollection = secondaryOwners as SecondaryOwner[] ?? secondaryOwners.ToArray();

			if (ownerCollection.IsNullOrEmpty()) return null;

			var cityRealtyConsultant = ownerCollection.FirstOrDefault(item => isConsultant(item, SecondaryOwnerAssignmentType.CityRealty));

			if (cityRealtyConsultant != null) return cityRealtyConsultant;

			var cityRealtyManager = ownerCollection.FirstOrDefault(item => isManager(item, SecondaryOwnerAssignmentType.CityRealty));

			if (cityRealtyManager != null) return cityRealtyManager;

			var clearingCenterConsultant = ownerCollection.FirstOrDefault(item => isConsultant(item, SecondaryOwnerAssignmentType.ClearingCenter));

			if (clearingCenterConsultant != null) return clearingCenterConsultant;

			var clearingCenterManager = ownerCollection.FirstOrDefault(item => isManager(item, SecondaryOwnerAssignmentType.ClearingCenter));

			return clearingCenterManager;
		};


		public ContactCollectionCityRealtyClearingCenterConsultantProcessor(IAccountBL accountBL)
		{
			_accountBL = accountBL;
		}

		public async Task ProcessAsync(Contact contact)
		{
			var secondaryOwner = ownerSelector(contact.SecondaryOwners);

			var appUser = (await _accountBL.GetApplicationUsersByIdsAsync(new List<int> { secondaryOwner.IdAppUser })).FirstOrDefault();

			if (appUser != null)
			{
				contact.Consultant = $"{appUser.FirstName} {appUser.LastName}".Trim();
			}

		}

		public async Task ProcessAsync(IEnumerable<Contact> contacts, IEnumerable<ContactAssignment> contactAssignments)
		{
			if (!contacts.IsNullOrEmpty())
			{
				var contactOwnerCollection = contacts.Select(item => new { Contact = item, SecondaryOwner = ownerSelector(item.SecondaryOwners) }).Where(item => item.SecondaryOwner != null);

				var idAppUsers = contactOwnerCollection.Select(item => item.SecondaryOwner.IdAppUser).Distinct();

				var appUsersDictionary = (await _accountBL.GetApplicationUsersByIdsAsync(idAppUsers)).Distinct().ToDictionary(appUser => appUser.IdAppUser, value => value);

				var contactAssignmentsDictionary = contactAssignments.ToDictionary(item => item.IdContact, item => item);

				foreach (var contactOwner in contactOwnerCollection)
				{
					if (appUsersDictionary.ContainsKey(contactOwner.SecondaryOwner.IdAppUser) && contactAssignmentsDictionary.ContainsKey(contactOwner.Contact.IdContact))
					{
						var appUser = appUsersDictionary[contactOwner.SecondaryOwner.IdAppUser];

						var contactAssignment = contactAssignmentsDictionary[contactOwner.Contact.IdContact];
						contactAssignment.ConsultantName = $"{appUser.FirstName} {appUser.LastName}";
						contactAssignment.ConsultantDateAssigned = contactOwner.SecondaryOwner.DateAssigned;
					}
				}
			}
		}
	}
}
