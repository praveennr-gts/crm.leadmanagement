using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._13._0
{
	public class _20190708_01_migrate_firstname_lastname : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT IdContact, FirstName, LastName FROM Contact", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, new ContactESInfo() { FirstName = contact.FirstName, LastName = contact.LastName });
		}
	}
}
