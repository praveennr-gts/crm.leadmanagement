using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._12._0
{
	public class _20190520_01_migrate_idcompany : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT IdContact, CC.* 
															FROM Contact C INNER JOIN ContactCompanies CC 
															ON C.IdCompany = CC.IdCompany", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, new ContactESInfo() { IdCompany = contact.IdCompany });
		}
	}
}
