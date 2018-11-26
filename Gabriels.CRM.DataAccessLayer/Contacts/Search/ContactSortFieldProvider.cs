using System;
using System.Linq;
using System.Linq.Expressions;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	class ContactSortFieldProvider : IContactSortFieldProvider
	{
		public SortField GetSortField(string orderBy, bool orderAscending)
		{
			SortField sortField;

			if (string.Equals(orderBy, "Name", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Name))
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
					Field =  new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails.First().EmailAddress)),
					Nested = new NestedSort
					{
						Path = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails)),
						Filter = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Emails.First().IsPrimary).Value(true))
					}
				};
			}
			else if (string.Equals(orderBy, "LeadStatusName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead.Status)),
					//Nested = new NestedSort
					//{
					//	Path = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead)),
					//}
				};
			}
			else if (string.Equals(orderBy, "LastActive", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.LastActive)),
					//Nested = new NestedSort
					//{
					//	Path = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date)),
					//}
				};
			}
			else if (string.Equals(orderBy, "AgentName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.AgentName))
				};
			}
			else
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateCreated)),
					//Nested = new NestedSort
					//{
					//	Path = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date)),
					//}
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
