using System;
using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public class ContactCollectionParentContactProcessor : IContactCollectionParentContactProcessor
	{
		private readonly IContactsDAL _contactsDAL;

		public ContactCollectionParentContactProcessor(IContactsDAL contactsDAL)
		{
			_contactsDAL = contactsDAL;
		}
		public async Task ProcessAsync(IEnumerable<Contact> contacts)
		{
			if (contacts.IsNullOrEmpty()) return;

			var childContacts = contacts.Where(item => item.IdParentContact.HasValue && item.IdParentContact.Value > 0);

			if (childContacts.Any())
			{
				var parentContactIdsToBeProcessed = childContacts
					.Select(item => item.IdParentContact.Value)
					.Distinct();

				var result =
					await
						_contactsDAL.SearchContactsByIdsAsync(parentContactIdsToBeProcessed, 0, parentContactIdsToBeProcessed.Count());

				var parentContacts = result.Item1;

				if(parentContacts
					.ToList().Any())
				{

					foreach (var parentcontact in parentContacts)
					{
						childContacts
							.Where(item => item.IdParentContact.Value == parentcontact.Id)
							.ToList()
							.ForEach(item => item.ParentContactName = parentcontact.Name);
					}
				}
			}

		}
	}
}

