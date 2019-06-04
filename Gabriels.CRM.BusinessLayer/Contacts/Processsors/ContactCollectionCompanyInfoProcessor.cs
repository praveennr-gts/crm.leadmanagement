using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public class ContactCollectionCompanyInfoProcessor : IContactCollectionCompanyInfoProcessor
	{
		private readonly IContactsDAL _contactsDAL;

		public ContactCollectionCompanyInfoProcessor(IContactsDAL contactsDAL)
		{
			_contactsDAL = contactsDAL;
		}
		public async Task ProcessAsync(IEnumerable<Contact> contacts)
		{
			if (contacts.IsNullOrEmpty()) return;

			var contactsWithAssignedCompany = contacts.Where(item => item.Company != null && item.Company.IdCompany.HasValue);

			if (contactsWithAssignedCompany.Any())
			{
				var companiesToBeProcessed = contactsWithAssignedCompany
					.Select(item => item.Company.IdCompany.Value)
					.Distinct();

				var contactCompaniesDictionary = (await _contactsDAL.GetContactCompaniesByIdsAsync(companiesToBeProcessed.Select(item => new IntValueInfo { Value = item })))
										.ToDictionary(key => key.IdCompany, value => value);

				foreach (var contact in contactsWithAssignedCompany)
				{
					if (contactCompaniesDictionary.ContainsKey(contact.Company.IdCompany))
					{
						var company = contactCompaniesDictionary[contact.Company.IdCompany];

						contact.Company.Name = company.Name;
						contact.Company.EmployeeCount = company.EmployeeCount;
					}
				}
			}
		}
	}
}

