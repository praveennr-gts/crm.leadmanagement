using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Base.Contracts
{
	internal interface IElasticSearchDataAccessLayer
	{
		Task IndexAsync<T>(T document) where T : class;

		Task UpdateAsync<T>(T document, string script, Dictionary<string, object> scriptParams) where T : class;

		Task UpdatePartialAsync<T>(int id, object partialDocument) where T : class;

		Task DeleteAsync<T>(T document) where T : class;
		Task DeleteByQueryAsync<T>(Func<DeleteByQueryDescriptor<T>, IDeleteByQueryRequest> selector) where T : class;
	}
}