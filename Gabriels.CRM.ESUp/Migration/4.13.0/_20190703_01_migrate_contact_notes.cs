using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;
using Gabriels.CRM.ESUp.Migration.Base;

namespace Gabriels.CRM.ESUp.Migration._4._13._0
{
	public class _20190703_01_migrate_contact_notes : BaseMigrationCode
	{
		private readonly ITimeZoneBL timeZoneBL = Container.Resolve<ITimeZoneBL>();
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			// There are arpx. 1025182 records in Contact_Note table
			var results = (await sqlDAL.QueryAsync<dynamic>(@"SELECT * FROM 															
															(SELECT C.IdContact,
																(SELECT '!@#$%^&' + convert(VARCHAR(MAX), CN.[Note])  + '~~' + convert(VARCHAR(MAX), IsNull(CN.[IdUser],-1))  + '~~' + convert(VARCHAR(MAX), CN.[DateCreated])
																FROM Contact_Note CN
																WHERE CN.IdContact = C.IdContact
																FOR XML PATH('')) AS Notes
															FROM Contact C ) TMP
															WHERE TMP.Notes IS NOT NULL 
															OR TMP.Notes <> ''
															", commandType: System.Data.CommandType.Text)).ToList();

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			// NotesDbInfo is formatted as !@#$%^&Note~~IdUser~~DateCreated!@#$%^& - don't ask
			var notesDBInfo = !string.IsNullOrEmpty(contact.Notes) ? new List<string>(contact.Notes.Split(new[] { "!@#$%^&" }, StringSplitOptions.RemoveEmptyEntries)).ToList() : null;
			
			var contactESInfo = new ContactESInfo();
			contactESInfo.Notes = notesDBInfo == null
					? new List<ContactNoteESInfo>()
					: notesDBInfo.Select(n => {
							var temp = n.Split(new[] { "~~" }, StringSplitOptions.None);
							return new ContactNoteESInfo { Note = temp[0], IdAppUserCreator = Convert.ToInt32(temp[1]), DateCreated = timeZoneBL.ConvertStringToDateTime(temp[2]) };
						});
			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, contactESInfo);

		}
	}
}

