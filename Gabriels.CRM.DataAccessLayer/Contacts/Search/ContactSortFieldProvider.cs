using System;
using System.Linq;
using System.Linq.Expressions;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	class ContactSortFieldProvider : IContactSortFieldProvider
	{
		private readonly IContactsFieldSuffixProvider _fieldSuffixProvider;

		public ContactSortFieldProvider(IContactsFieldSuffixProvider fieldSuffixProvider)
		{
			_fieldSuffixProvider = fieldSuffixProvider;
		}
		public SortField GetSortField(string orderBy, bool orderAscending, QueryContainer queryContainer)
		{
			SortField sortField;

			if (string.Equals(orderBy, "Name", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Name.Suffix(_fieldSuffixProvider.Keyword)))
				};
			}
			else if (string.Equals(orderBy, "IdContactGroup", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.ContactGroup))
				};
			}
			else if (string.Equals(orderBy, "Email", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails.First().Email.Suffix(_fieldSuffixProvider.Keyword))),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails)),
					NestedFilter = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Emails.First().IsPrimary).Value(true))
				};
			}
			else if (string.Equals(orderBy, "LeadStatusName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead.Status)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead))
				};
			}
			else if (string.Equals(orderBy, "LastActive", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.LastActive)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date))
				};
			}
			else if (string.Equals(orderBy, "AgentName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.AgentName))
				};
			}
			else if (string.Equals(orderBy, "DateAssigned", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateAssigned)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date))
				};
			}
			else
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateCreated)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date))
				};
			}

			if (!orderAscending)
			{
				sortField.Order = SortOrder.Descending;
			}

			return sortField;
		}
	}
}
