using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	class ContactSearchFilterProvider : IContactSearchFilterProvider
	{
		public QueryContainer GetAccountFilter(int idAccountGroup, int idAccount)
		{
			var result = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAccountGroup).Value(idAccountGroup))
						&& new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IsActive).Value(true));
			if (idAccount != 0)
			{
				return result && new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAccount).Value(idAccount));
			}

			return result;
		}
		
		public QueryContainer GetAgentFilter(string idAgent, bool allowAccessAgentContacts, bool allowAccessBrokerContacts, IEnumerable<ContactGroupInfo> sharedContactGroupInfoCollection, bool enableAgentContactGroup)
		{
			QueryContainer result = null;

			var agentFilter = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAgent).Value(idAgent));

			if (!allowAccessBrokerContacts)
			{
				var sharedFilter = new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.ContactGroup).Terms(sharedContactGroupInfoCollection.ToList().ConvertAll(item => item.Key)));

				if (string.IsNullOrEmpty(idAgent))
				{
					if (allowAccessAgentContacts)
					{
						result = sharedFilter;
					}
					else
					{
						result = sharedFilter || new QueryContainerDescriptor<ContactESInfo>().Nested(nested => nested.Path(path => path.Lead).Query(query => query.Term(term => term.Field(field => field.Lead.Flag).Value("Company Lead"))));
					}
				}
				else
				{
					result = sharedFilter || agentFilter;
				}
			}

			if (!enableAgentContactGroup && !string.IsNullOrEmpty(idAgent))
			{
				result = result && agentFilter;
			}

			return result;
		}

		public QueryContainer GetIdContactsFilter(IEnumerable<int> idContacts)
		{
			if (idContacts != null && idContacts.Any())
			{
				return new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.IdContact).Terms(idContacts));
			}
			return null;
		}

		public QueryContainer GetSearchTermFilter(string searchTerm)
		{
			if (!string.IsNullOrEmpty(searchTerm))
			{
				return new QueryContainerDescriptor<ContactESInfo>().Match(match => match.Field(field => field.Name).Query(searchTerm))

						|| (new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested =>
								nested.Path(path => path.Emails)
									.Query(query => query.Term(term => term.Field(field => field.Emails.First().IsPrimary).Value(true))))
								&& new QueryContainerDescriptor<ContactESInfo>().Nested(
									nested =>
										nested.Path(path => path.Emails)
											.Query(query => query.Match(match => match.Field(field => field.Emails.First().EmailAddress).Query(searchTerm)))))

						|| new QueryContainerDescriptor<ContactESInfo>().Match(match => match.Field(field => field.ContactGroup).Query(searchTerm));
			}
			return null;
		}

		public QueryContainer GetContactGroupFilter(string contactGroup)
		{
			if (!string.IsNullOrEmpty(contactGroup))
			{
				return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.ContactGroup).Value(contactGroup));
			}
			return null;
		}

		public QueryContainer GetTagsFilter(IEnumerable<string> tags)
		{
			if (tags != null && tags.Any())
			{
				if (!string.Equals(tags.First(), "-1"))
				{
					return new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Tags).Terms(tags));
				}
				return !new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.Tags));
			}
			return null;
		}

		public QueryContainer GetContactsTypesFilter(IEnumerable<string> contactTypes, bool exclude = false)
		{
			if (contactTypes != null && contactTypes.Any())
			{
				if (!exclude)
				{
					return new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Types).Terms(contactTypes));
				}
				return new QueryContainerDescriptor<ContactESInfo>().Bool(b => b.MustNot(query => query.Terms(term => term.Field(field => field.Types).Terms(contactTypes))));
			}
			return null;
		}

		public QueryContainer GetLeadStatusesFilter(IEnumerable<string> leadStatuses)
		{
			if (leadStatuses != null && leadStatuses.Any())
			{
				return
					new QueryContainerDescriptor<ContactESInfo>().Nested(
						nested =>
							nested.Path(path => path.Lead)
								.Query(query => query.Terms(term => term.Field(field => field.Lead.Status).Terms(leadStatuses))));
			}
			return null;
		}

		public QueryContainer GetLeadTypesFilter(IEnumerable<string> leadTypes)
		{
			if (leadTypes != null && leadTypes.Any())
			{
				return
					new QueryContainerDescriptor<ContactESInfo>().Nested(
						nested =>
							nested.Path(path => path.Lead)
								.Query(query => query.Terms(term => term.Field(field => field.Lead.Type).Terms(leadTypes))));
			}
			return null;
		}
	}
}
