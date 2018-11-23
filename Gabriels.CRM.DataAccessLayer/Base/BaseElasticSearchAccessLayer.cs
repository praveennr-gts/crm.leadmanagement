using System;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Logging;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract partial class BaseDataAccessLayer
	{
		public async Task IndexAsync<T>(T document) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IIndexResponse response = await elasticClient.IndexAsync(document, descriptor => descriptor, CancellationToken.None);

				if (!(response.IsValid && response.Result == Result.Created))
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task UpdateAsync<T>(T document) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IUpdateResponse<T> response = await elasticClient.UpdateAsync<T>(document, descriptor => descriptor, CancellationToken.None);

				if (!(response.IsValid && response.Result == Result.Updated))
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task UpdatePartialAsync<T>(int id, object partialDocument) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IUpdateResponse<T> response = await elasticClient.UpdateAsync(new UpdateRequest<T, object>(ElasticSearchConfigurationProvider.Alias, TypeName.From<T>(), new Id(id))
				{
					Doc = partialDocument
				});

				if (!(response.IsValid && response.Result == Result.Updated))
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		protected ElasticClient GetElasticClient()
		{
			var connectionSettings = new ConnectionSettings(new Uri(ElasticSearchConfigurationProvider.Uri))
												.DefaultIndex(ElasticSearchConfigurationProvider.Alias)
												.DisableDirectStreaming();

			return new ElasticClient(connectionSettings);
		}
	}
}
