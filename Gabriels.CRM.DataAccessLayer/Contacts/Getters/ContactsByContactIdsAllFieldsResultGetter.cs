using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class ContactsByContactIdsAllFieldsResultGetter : IContactsByContactIdsAllFieldsResultGetter
	{
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public ContactsByContactIdsAllFieldsResultGetter(IElasticSearchClientProvider elasticSearchClientProvider,
			IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IEnumerable<ContactESInfo>> GetAsync(IEnumerable<int> idContacts)
		{
			var queryContainer = _contactSearchFilterProvider.GetIdContactsFilter(idContacts);
			var searchDescriptor = new SearchDescriptor<ContactESInfo>().Query(query => queryContainer);

			var elasticClient = _elasticSearchClientProvider.GetClient();
			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}",
					result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			return result.Documents;
		}
	}
}
