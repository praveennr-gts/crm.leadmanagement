using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class ContactDetailsByIdContactResultGetter : IContactDetailsByIdContactResultGetter
	{
		
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public ContactDetailsByIdContactResultGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<ContactESInfo> GetRecordAsync(int idContact, string[] fields = null)
		{
			var idContactFilter = _contactSearchFilterProvider.GetIdContactsFilter(new List<int> { idContact });

			var queryContainer = idContactFilter;

			fields = fields ?? new string[] { "Id", "Name", "Emails" };
			List<Field> esfields = new List<Field>();
			
			foreach(string field in fields)
			{
				esfields.Add(new Field(field));
			}

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
									.Source(s => s
											.Includes(i => i
												.Fields(
													esfields
												)
											)
										)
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
