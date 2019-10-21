using Gabriels.CRM.Common.Enums;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Base.Contracts
{
	public interface IElasticSearchDataAccessLayer
	{
		Task IndexAsync<T>(T document) where T : class;

		Task UpdateAsync<T>(T document, string script, Dictionary<string, object> scriptParams) where T : class;

		Task UpdatePartialAsync<T>(int id, object partialDocument, ElasticSearchType type = ElasticSearchType.Contacts) where T : class;

		Task UpdateByQueryAsync<T>(Func<UpdateByQueryDescriptor<T>, IUpdateByQueryRequest> selector) where T : class;

		Task DeleteAsync<T>(T document) where T : class;

		Task DeleteByQueryAsync<T>(Func<DeleteByQueryDescriptor<T>, IDeleteByQueryRequest> selector) where T : class;
	}
}