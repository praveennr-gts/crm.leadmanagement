using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.DataMiddleware;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Configuration;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayerContracts.DataMiddleware;

namespace Gabriels.CRM.BusinessLayer.ConfigurationProviders.Endeca
{
	public class EndecaConfigurationProvider : BaseBL, IEndecaConfigurationProvider
	{
		private readonly IConnectionProviderDAL _connectionProviderDAL;
		private IList<ConnectionDetails> ConnectionDetails { get; set; }
		private readonly IWebsiteConfigurationProvider _websiteConfigurationProvider;

		public EndecaConfigurationProvider(IConnectionProviderDAL connectionProviderDAL, IWebsiteConfigurationProvider websiteConfigurationProvider)
		{
			_connectionProviderDAL = connectionProviderDAL;
			_websiteConfigurationProvider = websiteConfigurationProvider;
		}

		private async Task<IList<ConnectionDetails>> GetConnectionDetails()
		{
			if (ConnectionDetails == null)
			{
				ConnectionDetails = (await _connectionProviderDAL.GetAllConnectionDetailsAsync()).Select(connectionDetailsInfo =>
				{
					var connectionDetails = Mapper.Map<ConnectionDetails>(connectionDetailsInfo);
					connectionDetails.IdWebsite = _websiteConfigurationProvider.GetOverrideIdWebsite(connectionDetails.IdWebsite);

					return connectionDetails;
				}).ToList();
			}

			return ConnectionDetails;
		}
		public async Task<ConnectionDetails> GetConnectionInfoAsync(int idWebsite, PipelineType pipelineType)
		{
			var connectionDetails = (await GetConnectionDetails()).FirstOrDefault(connection => connection.IdWebsite == idWebsite && connection.PipelineType == pipelineType);

			if (connectionDetails == null)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("EneConnection data is not available for IdWebsite {0}", idWebsite)));
				return null;
			}

			return connectionDetails;
		}
	}
}
