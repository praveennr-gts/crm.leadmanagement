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
		Task<IEnumerable<MassEmailStats>> GetGetMassEmailStatsAsync(int idCampaign);
		Task<Tuple<IEnumerable<MassEmailContactStats>, int>> GetMassEmailContactStatsAsync(int idCampaign, int idAppUser, string clickThroughUrl, int? validationStatus, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending);
		Task<IEnumerable<MassEmailClickThroughUrlStats>> GetMassEmailClickThroughUrlStatsAsync(int idCampaign);
	}
}
