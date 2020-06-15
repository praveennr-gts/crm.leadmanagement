using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;

namespace Gabriels.CRM.ESUp.Migration._4._54._0
{
	public class _20200615_01_migrate_region_from_contactlocation : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"
				SELECT IdContactLocation, Region 
				FROM ContactLocation CL 
				WHERE Region IS NOT NULL AND EXISTS(SELECT * FROM dbo.Contact WHERE IdContact = CL.IdContact AND Active = 1)", 
				commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			string[] idRegionArr = contact.Region != null && !string.IsNullOrEmpty(contact.Region.ToString())
				? contact.Region.ToString().Split(':')
				: null;

			if (idRegionArr == null || idRegionArr.Length < 2 || !decimal.TryParse(idRegionArr[1], out var idRegion))
				return;

			var regions = (await dxService.GetRegionsByRegionIdsAsync(new[] {idRegion})).ToArray();

			if (!regions.Any())
				return;

			var suggestRegions = (await dxService.GetLocationsSuggestResultFromRenoRegionAsync(regions)).ToArray();

			await sqlDAL.ExecuteAsync(string.Format(@"
				UPDATE ContactLocation
				SET Region = {0} + ':' + {1}
				WHERE IdContactLocation = {2}
			", suggestRegions[0].IdRegionsFull, suggestRegions[0].IdRegion, contact.IdContactLocation), commandType: System.Data.CommandType.Text);
		}
	}
}
