using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.ESUp.Migration.Base;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;
using log4net;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20181018_01_migrate_all_contacts_to_es : BaseMigrationCode
	{
		private readonly IContactsBL contactsBL = Container.Resolve<IContactsBL>();

		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT IdContact
															FROM Contact
															WHERE Active = 1", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			await contactsBL.IndexByIdContactAsync(contact.IdContact);
		}
	}
}
