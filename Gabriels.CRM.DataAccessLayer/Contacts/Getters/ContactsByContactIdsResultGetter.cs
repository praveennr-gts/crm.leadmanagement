using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class ContactsByContactIdsResultGetter : IContactsByContactIdsResultGetter
	{
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;
		private static readonly FieldsDescriptor<ContactESInfo> DefaultFieldsDescriptor = new FieldsDescriptor<ContactESInfo>().Field(x => x.Id).Field(x => x.FirstName).Field(x => x.LastName).Field(x => x.Emails);

		public ContactsByContactIdsResultGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IEnumerable<ContactESInfo>> GetAsync(IEnumerable<int> idContacts, 
			IEnumerable<Expression<Func<ContactESInfo, object>>> fields = null)
		{
			var idContactFilter = _contactSearchFilterProvider.GetIdContactsFilter(idContacts);

			var queryContainer = idContactFilter;

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
				.Source(source => source.Includes(
					includes => fields != null
						? includes.Fields(fields.ToArray())
						: DefaultFieldsDescriptor))
				.Query(query => queryContainer)
				.Size(idContacts.Count());

			var elasticClient = _elasticSearchClientProvider.GetClient();

			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			return result.Documents;
		}
	}
}
