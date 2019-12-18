using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._10._0
{
	public class _20190225_01_migrate_dateassigned : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT IdContact, DateAssigned 
										 FROM Lead
										 WHERE (IdContact IS NOT NULL) AND (DateAssigned IS NOT NULL)
										 ORDER BY IdContact", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, new ContactESInfo() { Date = new DateContainerESInfo() { DateAssigned = contact.DateAssigned } });
		}
	}
}
