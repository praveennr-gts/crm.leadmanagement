using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract partial class BaseDataAccessLayer
	{

		public async Task IndexAsync<T>(T document) where T : class
		{
			try
			{
				var elasticClient = ElasticSearchClientProvider.GetClient();

				var response = await elasticClient.IndexAsync(document, descriptor => descriptor, CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {response.DebugInformation}"));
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
				var elasticClient = ElasticSearchClientProvider.GetClient();

				var response = await elasticClient.IndexManyAsync(documents);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {response.DebugInformation}"));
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
				var elasticClient = ElasticSearchClientProvider.GetClient();

				IUpdateResponse<T> response = await elasticClient.UpdateAsync<T>(new DocumentPath<T>(document),
					descriptor => descriptor.Script(s => s.Source(script).Params(scriptParams)),
					CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {response.DebugInformation}"));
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
				var elasticClient = ElasticSearchClientProvider.GetClient();

				IUpdateResponse<T> response = await elasticClient.UpdateAsync(new UpdateRequest<T, object>(new Id(id))
				{
					Doc = partialDocument,
					DocAsUpsert = true
				});

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {response.DebugInformation}"));
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task UpdateByQueryAsync<T>(Func<UpdateByQueryDescriptor<T>, IUpdateByQueryRequest> selector) where T : class
		{
			try
			{
				var elasticClient = ElasticSearchClientProvider.GetClient();

				var response = await elasticClient.UpdateByQueryAsync<T>(selector, CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {response.DebugInformation}"));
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
				var elasticClient = ElasticSearchClientProvider.GetClient();

				var response = await elasticClient.DeleteAsync<T>(document, descriptor => descriptor, CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {response.DebugInformation}"));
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
				var elasticClient = ElasticSearchClientProvider.GetClient();

				var response = await elasticClient.DeleteByQueryAsync<T>(selector, CancellationToken.None);

				if (!response.IsValid)
				{
					throw new CRMException(response.DebugInformation, response.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {response.DebugInformation}"));
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
