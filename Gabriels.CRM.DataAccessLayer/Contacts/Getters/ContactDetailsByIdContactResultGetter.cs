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
	class ContactDetailsByIdContactResultGetter : IContactDetailsByIdContactResultGetter
	{

		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;
		private static readonly FieldsDescriptor<ContactESInfo> DefaultFieldsDescriptor = new FieldsDescriptor<ContactESInfo>().Field(x => x.Id).Field(x => x.FirstName).Field(x => x.LastName).Field(x => x.Emails);

		public ContactDetailsByIdContactResultGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<ContactESInfo> GetRecordAsync(int idContact, IEnumerable<Expression<Func<ContactESInfo, object>>> fields = null)
		{
			var idContactFilter = _contactSearchFilterProvider.GetIdContactsFilter(new List<int> { idContact });

			var queryContainer = idContactFilter;

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
									.Source(source => source.Includes(includes => fields != null ? includes.Fields(fields.ToArray()) : DefaultFieldsDescriptor))
									.Query(query => queryContainer);

			var elasticClient = _elasticSearchClientProvider.GetClient();

			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException(result.DebugInformation, result.OriginalException);
			}

			return result.Documents.FirstOrDefault();
		}
	}
}
