using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._11._0
{
	public class _20190422_01_migrate_external_sync_info : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			return (await sqlDAL.QueryAsync<dynamic>(@"
					SELECT IdContact, [1] AS ExchangeOffice365, [2] AS Google, [3] AS ExchangeServer, [4] AS [ReSource]
					FROM
					(
					  SELECT IdContact, ExternalSyncId, SyncProviderType FROM contact_externalsync
					) d
					PIVOT
					(
					  MAX(ExternalSyncId)
					  FOR SyncProviderType IN ([1], [2], [3], [4])
					) PIV
					ORDER BY IdContact", commandType: System.Data.CommandType.Text)).ToList();
		}

		public override async Task ProcessContact(dynamic contact)
		{
			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, new ContactESInfo()
			{
				ExternalSyncInfo = new ExternalSyncESInfo
				{
					ExchangeOffice365 = contact.ExchangeOffice365, 
					Google = contact.Google,
					ExchangeServer = contact.ExchangeServer,
					ReSource = contact.ReSource
				}
			});
		}
	}
}
