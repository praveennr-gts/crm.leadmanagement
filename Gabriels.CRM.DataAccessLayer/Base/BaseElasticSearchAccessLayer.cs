using System;
using System.Threading;
using System.Threading.Tasks;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract partial class BaseDataAccessLayer
	{
		public async Task<bool> Index<T>(T document) where T : class
		{
			try
			{
				var connectionSettings = new ConnectionSettings(new Uri(ElasticSearchConfigurationProvider.Uri))
												.DefaultIndex(ElasticSearchConfigurationProvider.Alias)
												.DisableDirectStreaming();

				var elasticClient = new ElasticClient(connectionSettings);

				IIndexResponse response = await elasticClient.IndexAsync<T>(document, descriptor =>
				{
					return descriptor;
				}, CancellationToken.None);
			}
			catch (Exception)
			{

				throw;
			}


			return true;
		}

		//IndexManyAsync
	}
}
