using System;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearcherFactory : IQuickSearcherFactory
	{

		public ISearcher LeadsDetailsSearcher { get; set; }
		public ISearcher LeadsAdditionalDocsSearcher { get; set; }
		public ISearcher MyListingsDocumentsSearcher { get; set; }
		public ISearcher MyListingsDetailsSearcher { get; set; }
		public ISearcher MyListingsAdditionalDocsSearcher { get; set; }
		public ISearcher ExpiredListingsDetailsSearcher { get; set; }
		public ISearcher PocketListingsDetailsSearcher { get; set; }
		public ISearcher ListingAlertsSearcher { get; set; }
		public ISearcher MassEmailsSearcher { get; set; }
		public ISearcher TemplatesSearcher { get; set; }
		public ISearcher ContactDetailsSearcher { get; set; }
		public ISearcher BusinessDealsSearcher { get; set; }
		public ISearcher BusinessDocumentsSearcher { get; set; }
		public ISearcher BusinessReportsSearcher { get; set; }
		public ISearcher ServiceProvidersSearcher { get; set; }
		public ISearcher TeamsSearcher { get; set; }
		public ISearcher UsersSearcher { get; set; }
		public ISearcher RSVPSearcher { get; set; }
		public ISearcher ProjectDetailsSearcher { get; set; }
	
		public QuickSearcherFactory(Func<LeadsDetailsSearcher> leadsDetailsSearcherDelegate,
									Func<LeadsAdditionalDocsSearcher> LeadsAdditionalDocsSearcherDelegate,
									Func<MyListingsDocumentsSearcher> MyListingsDocumentsSearcherDelegate,
									Func<MyListingsDetailsSearcher> MyListingsDetailsSearcherDelegate,
									Func<MyListingsAdditionalDocsSearcher> MyListingsAdditionalDocsSearcherDelegate,
									Func<ExpiredListingsDetailsSearcher> ExpiredListingsDetailsSearcherDelegate,
									Func<PocketListingsDetailsSearcher> PocketListingsDetailsSearcherDelegate,
									Func<ListingAlertsSearcher> ListingAlertsSearcherDelegate,
									Func<MassEmailsSearcher> MassEmailsSearcherDelegate,
									Func<TemplatesSearcher> TemplatesSearcherDelegate,
									Func<ContactDetailsSearcher> ContactDetailsSearcherDelegate,
									Func<BusinessDealsSearcher> BusinessDealsSearcherDelegate,
									Func<BusinessDocumentsSearcher> BusinessDocumentsSearcherDelegate,
									Func<BusinessReportsSearcher> BusinessReportsSearcherDelegate,
									Func<ServiceProvidersSearcher> ServiceProvidersSearcherDelegate,
									Func<TeamsSearcher> TeamsSearcherDelegate,
									Func<UsersSearcher> UsersSearcherDelegate,
									Func<RSVPSearcher> RSVPSearcherDelegate,
									Func<ProjectDetailsSearcher> ProjectDetailsSearcherDelegate)
		{
			LeadsDetailsSearcher = leadsDetailsSearcherDelegate();
			LeadsAdditionalDocsSearcher = LeadsAdditionalDocsSearcherDelegate();
			MyListingsDocumentsSearcher = MyListingsDocumentsSearcherDelegate();
			MyListingsDetailsSearcher = MyListingsDetailsSearcherDelegate();
			MyListingsAdditionalDocsSearcher = MyListingsAdditionalDocsSearcherDelegate();
			ExpiredListingsDetailsSearcher = ExpiredListingsDetailsSearcherDelegate();
			PocketListingsDetailsSearcher = PocketListingsDetailsSearcherDelegate();
			ListingAlertsSearcher = ListingAlertsSearcherDelegate();
			MassEmailsSearcher = MassEmailsSearcherDelegate();
			TemplatesSearcher = TemplatesSearcherDelegate();
			ContactDetailsSearcher = ContactDetailsSearcherDelegate();
			BusinessDealsSearcher = BusinessDealsSearcherDelegate();
			BusinessDocumentsSearcher = BusinessDocumentsSearcherDelegate();
			BusinessReportsSearcher = BusinessReportsSearcherDelegate();
			ServiceProvidersSearcher = ServiceProvidersSearcherDelegate();
			TeamsSearcher = TeamsSearcherDelegate();
			UsersSearcher = UsersSearcherDelegate();
			RSVPSearcher = RSVPSearcherDelegate();
			ProjectDetailsSearcher = ProjectDetailsSearcherDelegate();
		}

		public ISearcher GetSearcher(string typeName)
		{
			if (string.Equals(typeName, typeof(LeadsDetailsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return LeadsDetailsSearcher;
			}
			if (string.Equals(typeName, typeof(LeadsAdditionalDocsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return LeadsAdditionalDocsSearcher;
			}
			if (string.Equals(typeName, typeof(MyListingsDocumentsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return MyListingsDocumentsSearcher;
			}
			if (string.Equals(typeName, typeof(MyListingsDetailsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return MyListingsDetailsSearcher;
			}
			if (string.Equals(typeName, typeof(MyListingsAdditionalDocsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return MyListingsAdditionalDocsSearcher;
			}
			if (string.Equals(typeName, typeof(ExpiredListingsDetailsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return ExpiredListingsDetailsSearcher;
			}
			if (string.Equals(typeName, typeof(PocketListingsDetailsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return PocketListingsDetailsSearcher;
			}
			if (string.Equals(typeName, typeof(ListingAlertsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return ListingAlertsSearcher;
			}
			if (string.Equals(typeName, typeof(MassEmailsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return MassEmailsSearcher;
			}
			if (string.Equals(typeName, typeof(TemplatesSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return TemplatesSearcher;
			}
			if (string.Equals(typeName, typeof(ContactDetailsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return ContactDetailsSearcher;
			}
			if (string.Equals(typeName, typeof(BusinessDealsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return BusinessDealsSearcher;
			}
			if (string.Equals(typeName, typeof(BusinessDocumentsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return BusinessDocumentsSearcher;
			}
			if (string.Equals(typeName, typeof(BusinessReportsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return BusinessReportsSearcher;
			}
			if (string.Equals(typeName, typeof(ServiceProvidersSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return ServiceProvidersSearcher;
			}
			if (string.Equals(typeName, typeof(TeamsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return TeamsSearcher;
			}
			if (string.Equals(typeName, typeof(UsersSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return UsersSearcher;
			}
			if (string.Equals(typeName, typeof(RSVPSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return RSVPSearcher;
			}
			if (string.Equals(typeName, typeof(ProjectDetailsSearcher).Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return ProjectDetailsSearcher;
			}

			return null;
		}
	}
}
