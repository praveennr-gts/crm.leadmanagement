using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.ESUp.Migration.Base;
using Gabriels.CRM.ModuleContainer;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._12._0
{
	public class _20191121_01_migrate_familymemberfirstlastnames : BaseMigrationCode
	{
		private readonly IContactsBL contactsBL = Container.Resolve<IContactsBL>();

		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT IdContact, Name
															FROM ContactFamilyMembers a
															WHERE (IdContact IS NOT NULL) AND (Name IS NOT NULL) AND (Name <> '')", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			await contactsBL.IndexByIdContactAsync(contact.IdContact);
		}
	}
}
