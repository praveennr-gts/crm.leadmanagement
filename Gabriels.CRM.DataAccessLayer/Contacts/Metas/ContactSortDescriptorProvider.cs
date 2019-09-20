using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	class ContactSortDescriptorProvider : IContactSortDescriptorProvider
	{
		private readonly IFieldSuffixProvider _fieldSuffixProvider;

		public ContactSortDescriptorProvider(IFieldSuffixProvider fieldSuffixProvider)
		{
			_fieldSuffixProvider = fieldSuffixProvider;
		}
		public SortDescriptor<ContactESInfo> GetSortDescriptor(string orderBy, bool orderAscending)
		{
			SortDescriptor<ContactESInfo> sortDescriptor = new SortDescriptor<ContactESInfo>();
			List<SortField> sortFields = new List<SortField>();
			var sortOrder = orderAscending ? SortOrder.Ascending : SortOrder.Descending;

			if (string.Equals(orderBy, "Name", StringComparison.CurrentCultureIgnoreCase))
			{
				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.FirstName.Suffix(_fieldSuffixProvider.Keyword))),
					Order = sortOrder
				});

				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.LastName.Suffix(_fieldSuffixProvider.Keyword))),
					Order = sortOrder
				});
			}
			else if (string.Equals(orderBy, "Email", StringComparison.CurrentCultureIgnoreCase))
			{
				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails.First().Email.Suffix(_fieldSuffixProvider.Keyword))),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails)),
					NestedFilter = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Emails.First().IsPrimary).Value(true)),
					Order = sortOrder
				});
			}
			else if (string.Equals(orderBy, "LeadStatusName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead.Status)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead)),
					Order = sortOrder
				});
			}
			else if (string.Equals(orderBy, "LastActive", StringComparison.CurrentCultureIgnoreCase))
			{
				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.LastActive)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date)),
					Order = sortOrder
				});
			}
			else if (string.Equals(orderBy, "AgentName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.AgentName)),
					Order = sortOrder
				});
			}
			else if (string.Equals(orderBy, "DateAssigned", StringComparison.CurrentCultureIgnoreCase))
			{
				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateAssigned)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date)),
					Order = sortOrder
				});
			}
			else
			{
				sortFields.Add(new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateCreated)),
					NestedPath = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date)),
					Order = sortOrder
				});
			}

			foreach(var sortField in sortFields)
			{
				sortDescriptor = sortDescriptor.Field(field => sortField);
			}
			
			return sortDescriptor;
		}
	}
}
