using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public class ContactCollectionParentContactProcessor : IContactCollectionParentContactProcessor
	{
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;

		public ContactCollectionParentContactProcessor(IContactsByContactIdsResultGetter contactsByContactIdsResultGetter)
		{
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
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

				var parentContacts =
					await
						_contactsByContactIdsResultGetter.GetAsync(parentContactIdsToBeProcessed);

				if (parentContacts
					.ToList().Any())
				{

					foreach (var parentcontact in parentContacts)
					{
						childContacts
							.Where(item => item.IdParentContact.Value == parentcontact.Id)
							.ToList()
							.ForEach(item => item.ParentContactName = StringFormatters.JoinStrings(new[] { parentcontact.FirstName, parentcontact.LastName }));
					}
				}
			}

		}
	}
}

