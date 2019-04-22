using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20190422_01_migrate_external_sync_info : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = (await sqlDAL.QueryAsync<ExternalSyncInfo>(@"SELECT * FROM dbo.Contact_ExternalSync", commandType: System.Data.CommandType.Text)).ToList();

			return results.GroupBy(item => item.IdContact);
		}

		public override async Task ProcessContact(dynamic contact)
		{
			var externalSyncInfos = ((IGrouping<int, ExternalSyncInfo>)contact).ToList();

			await esDAL.UpdatePartialAsync<ContactESInfo>(externalSyncInfos.First().IdContact, new ContactESInfo()
			{
				ExternalSyncInfos = externalSyncInfos.ConvertAll(item => new ExternalSyncESInfo { ExternalSyncId = item.ExternalSyncId, SyncProviderType = item.SyncProviderType })
			});
		}
	}
}
