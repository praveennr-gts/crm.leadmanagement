using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.MassEmail;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.MassEmail
{
	[Intercept(InterceptorService.Security)]
	public interface IMassEmailBL
	{
		Task<IEnumerable<MassEmailStats>> GetMassEmailStatsAsync(int idCampaign);

		Task<IEnumerable<MassEmailClickThroughUrlStats>> GetMassEmailClickThroughUrlStatsAsync(int idCampaign);

		Task<Tuple<IEnumerable<MassEmailContactStats>, long>> GetMassEmailContactStatsAsync(int idCampaign, string clickThroughUrl, int? validationStatus, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending);
	}
}