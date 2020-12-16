using AutoMapper;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using Gabriels.CRM.ModuleContainer;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._6._6._0
{
	public class _20201130_01_update_all_contacts_with_preferences : BaseMigrationCode
	{
		private readonly IContactESInfoByContactInfoGetter
			_contactESInfoByContactInfoGetter = Container.Resolve<IContactESInfoByContactInfoGetter>();

		public _20201130_01_update_all_contacts_with_preferences()
		{
		}

		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var idContacts = await sqlDAL.QueryAsync<int>(@"SELECT IdContact FROM Contact c
															WHERE c.IdContact IN (SELECT IdContact FROM RenterPreference)
																OR c.IdContact IN (SELECT IdContact FROM SellerPreference)
																OR c.IdContact IN (SELECT IdContact FROM LandlordPreference)", 
				commandType: System.Data.CommandType.Text);
			var results = new List<ContactESInfo>();
			foreach (var idContact in idContacts)
			{
				var contactInfo = await contactsDAL.GetContactByIdContactAsync(idContact, isAdminMode: true);
				if (contactInfo == null)
				{
					continue;
				}

				var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync (contactInfo);
				if (contactESInfo != null)
				{
					results.Add(contactESInfo);
				}
			}
			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			//await esDAL.IndexAsync(contact);
		}
	}
}
