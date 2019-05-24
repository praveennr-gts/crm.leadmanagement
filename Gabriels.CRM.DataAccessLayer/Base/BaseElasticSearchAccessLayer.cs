using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Elasticsearch.Net;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Enums;
using Nest;
using Nest.JsonNetSerializer;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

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

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task IndexManyAsync<T>(IEnumerable<T> documents) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IBulkResponse response = await elasticClient.IndexManyAsync(documents);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task UpdateAsync<T>(T document, string script, Dictionary<string, object> scriptParams) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IUpdateResponse<T> response = await elasticClient.UpdateAsync<T>(new DocumentPath<T>(document),
					descriptor => descriptor.Script(s => s.Source(script).Params(scriptParams)),
					CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task UpdatePartialAsync<T>(int id, object partialDocument, ElasticSearchType type = ElasticSearchType.Contacts) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IUpdateResponse<T> response = await elasticClient.UpdateAsync(new UpdateRequest<T, object>(ElasticSearchConfigurationProvider.GetAlias(type), TypeName.From<T>(), new Id(id))
				{
					Doc = partialDocument, 
					DocAsUpsert = true
				});

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task DeleteAsync<T>(T document) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IDeleteResponse response = await elasticClient.DeleteAsync<T>(document, descriptor => descriptor, CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task DeleteByQueryAsync<T>(Func<DeleteByQueryDescriptor<T>, IDeleteByQueryRequest> selector) where T : class
		{
			try
			{
				var elasticClient = GetElasticClient();

				IDeleteByQueryResponse response = await elasticClient.DeleteByQueryAsync<T>(selector, CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		protected ElasticClient GetElasticClient(ElasticSearchType type = ElasticSearchType.Contacts)
		{
			var connectionSettings = new ConnectionSettings(new SingleNodeConnectionPool(new Uri(ElasticSearchConfigurationProvider.GetUri(type))),
															(builtin, settings) =>
																new JsonNetSerializer(builtin, settings, () => new JsonSerializerSettings
																												{
																													NullValueHandling = NullValueHandling.Ignore,
																													DefaultValueHandling = DefaultValueHandling.Ignore,
																													DateFormatString = DateTimeFormats.ESDateFormatString
																												}, 
																												resolver => resolver.NamingStrategy = new SnakeCaseNamingStrategy()
												))
												.DefaultIndex(ElasticSearchConfigurationProvider.GetAlias(type))
												.DisableDirectStreaming();

			return new ElasticClient(connectionSettings);

		}
	}
}
