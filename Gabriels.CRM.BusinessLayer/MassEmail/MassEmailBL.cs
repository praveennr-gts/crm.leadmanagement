using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.MassEmail;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.MassEmail;

namespace Gabriels.CRM.BusinessLayer.MassEmail
{
	public class MassEmailBL: BaseBL, IMassEmailBL
	{
		private readonly IMassEmailDAL _massEmailDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		
		public MassEmailBL(IMassEmailDAL massEmailDAL, IApplicationUserProvider applicationUserProvider)
		{
			_massEmailDAL = massEmailDAL;
			_applicationUserProvider = applicationUserProvider;
			
		}
		public async Task<IEnumerable<MassEmailStats>> GetMassEmailStatsAsync(int idCampaign)
		{
			var result = await _massEmailDAL.GetMassEmailStatsAsync(idCampaign);

			return Mapper.Map<IEnumerable<MassEmailStats>>(result);
		}
		public async Task<IEnumerable<MassEmailClickThroughUrlStats>> GetMassEmailClickThroughUrlStatsAsync(int idCampaign)
		{
			var result = await _massEmailDAL.GetMassEmailClickThroughUrlStatsAsync(idCampaign);

			return Mapper.Map<IEnumerable<MassEmailClickThroughUrlStats>>(result);
		}
		public async Task<Tuple<IEnumerable<MassEmailContactStats>, int>> GetMassEmailContactStatsAsync(int idCampaign,
			string clickThroughUrl, int? validationStatus, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _massEmailDAL.GetMassEmailContactStatsAsync(idCampaign, user.IdAppUser, clickThroughUrl, validationStatus, recordsFrom, recordsTo, orderBy, orderAscending);

			return new Tuple<IEnumerable<MassEmailContactStats>, int>(Mapper.Map<IEnumerable<MassEmailContactStats>>(result.Item1), result.Item2);

		}
	}
}
