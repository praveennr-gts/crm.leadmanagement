using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20190703_02_migrate_contact_areas : BaseMigrationCode
	{
		private readonly ITimeZoneBL timeZoneBL = Container.Resolve<ITimeZoneBL>();
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			// There are arpx. 1025182 records in Contact_Note table
			var results = (await sqlDAL.QueryAsync<dynamic>(@"SELECT * FROM 															
															(SELECT C.IdContact,
																(SELECT '|' + convert(VARCHAR(MAX), CA.[Name])  + ',' + convert(VARCHAR(MAX), IsNull(CA.[Region],'-1'))
																FROM ContactArea CA
																WHERE CA.IdContact = C.IdContact
																FOR XML PATH('')) AS Areas
															FROM Contact C ) TMP
															WHERE TMP.Areas IS NOT NULL 
															OR TMP.Areas <> ''
															", commandType: System.Data.CommandType.Text)).ToList();

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			// NotesDbInfo is formatted as |Note,IdUser,DateCreated|
			var areasDBInfo = !string.IsNullOrEmpty(contact.Areas) ? new List<string>(contact.Areas.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)).ToList() : null;
			
			var contactESInfo = new ContactESInfo();
			contactESInfo.Areas = areasDBInfo == null
					? new List<ContactAreaESInfo>()
					: areasDBInfo.Select(n => {
						var temp = n.Split(new[] { "," }, StringSplitOptions.None);
						return new ContactAreaESInfo { Name = temp[0], Region = temp[1] == "-1" ? null: temp[1] };
					});
			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, contactESInfo);

		}
	}
}