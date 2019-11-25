using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._12._0
{
	public class _20191121_01_migrate_familymemberfirstlastnames : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT IdContact, Name
															FROM ContactFamilyMembers a
															WHERE (IdContact IS NOT NULL) AND (Name IS NOT NULL) AND (Name <> '')", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			var name = ((string)contact.Name).Trim();
			var lastIndex = name.LastIndexOf(" ");
			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, new FamilyMemberESInfo() { FirstName = name.Substring(0, lastIndex), LastName = name.Substring(lastIndex + 1).Trim() });
		}
	}
}
