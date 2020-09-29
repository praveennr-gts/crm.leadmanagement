using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.MassEmail;

namespace Gabriels.CRM.DataAccessLayerContracts.MassEmail
{
	[Intercept(InterceptorService.Security)]
	public interface IMassEmailDAL
	{
		Task<IEnumerable<MassEmailStatsInfo>> GetMassEmailStatsAsync(int idCampaign);
		Task<Tuple<IEnumerable<MassEmailContactStatsInfo>, long>> GetMassEmailContactStatsAsync(int idCampaign, int idAppUserContext, string clickThroughUrl, int? validationStatus, int recordsFrom, int? recordsTo, string orderBy , bool orderAscending);
		Task<IEnumerable<MassEmailClickThroughUrlStatsInfo>> GetMassEmailClickThroughUrlStatsAsync(int idCampaign);
	}
}