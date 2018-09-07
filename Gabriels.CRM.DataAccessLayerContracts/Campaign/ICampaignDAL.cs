using System;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.Campaign
{
	[Intercept(InterceptorService.Security)]
	public interface ICampaignDAL
	{
		Task<int> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime, string authenticationToken);
	}
}
