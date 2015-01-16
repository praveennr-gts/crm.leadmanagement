using System;
using System.Collections;
using System.Collections.Generic;

namespace Gabriels.CRM.LeadManagement
{
    public interface ILoginUser
    {
        string Token { get; }
        string Name { get; }
        KeyValuePair<string, string> Country { get; }
        string IdUser { get; }
        int IdAccount { get; }
        int IdAccountGroup { get; }
        string AdvertiserName { get; }
        UserType UserType { get; }
        string AgentWebsite { get; }
        string Phone { get; }
        string Fax { get; }
        string OfficePhone { get; }
        string PhotoUrl { get; }
        string Email { get;  }
        string FacebookUrl { get; }
        string TwitterUrl { get; }
        string LinkedInUrl { get;  }
        string FileServiceUrl { get; }

        Website Website { get; }


        bool Exists();
        Configuration Configuration { get; }
        GoogleSyncConfiguration GoogleSyncConfiguration { get; }
        bool GoogleSyncEnabled { get; set; }

        Dictionary<string, object> RenderContext { get; }
        List<AgentInfo> Agents { get; }
        List<AgentInfo> BrokerAgents { get; }
        List<CSVAgentInfo> GetFitleredAgents(string Filters);
        List<MyPortfolioUser> GetPortfolioUsers();
        int ConvertPortfolioUserToLead(int IdUser);
        ProcessActionResult GetLeads(int Mode = 1, string IdLeads = null);
        ProcessActionResult GetContacts(int Mode = 1, string IdContacts = null);

        List<EventTemplateAssociation> GetEventTemplateAssociations();
        List<Dictionary<string, object>> GetContactsContext(string IdContacts, bool IncludeChildrenContactsOnly = false);
        Contact GetContact(int IdContact);
        List<KeyValuePair<int, string>> GetContactGroups();
        List<DripMarketingWorkflow> GetDripMarketingWorkflows();
        List<ListingSearchCampaign> GetListingSearches();
        //Campaign GetCampaign(int ID);
        ListingSearchCampaign GetListingSearch(int ID);

        List<Template> GetTemplates(int Type = (int)EmailTemplateType.Customized);
        Template GetTemplate(int ID);
        List<Listing> GetFilteredListings(ActionParams Parameters);
        List<Listing> GetPocketListings();
        List<Listing> GetOfflineListings(ActionParams Parameters);
        Lead GetLead(int IdLead);

        Listing GetListing(string IdListing);
        Listing GetPocketListing(int IdListing);
        List<Deal> GetDeals();
        Deal GetDeal(int IdDeal);

        List<LatestLeadMessage> GetLatestLeadMessage(int RecordCount);

        List<KeyValuePair<string, int>> GetLatestLeadCount(int Mode, string IdAgent = null);
        List<KeyValuePair<string, int>> GetLatestActivityCount(int Mode, int IdActivityType, string IdAgent = null);
        List<ActivitySummary> GetAgentActivitySummary(int TimeUnit);
        List<KeyValuePair<string, int>> GetLeadStatusCount(string IdAgent = null);
        List<KeyValuePair<string, int>> GetLeadStatus();
        List<KeyValuePair<string, int>> GetLeadType();
        List<KeyValuePair<string, int>> GetActivityType();
        List<KeyValuePair<string, int>> GetCustomerAllStatus();
        List<GTSCustomerLaunchStatus> GetCustomerStatusById(int IdLead);
        List<Listing> GetListingsByIds(string Ids);
        //calendar
        List<CalendarEvent> GetCalendarEvents();

        ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters);
        
        
        LeadRouting GetLeadRouting();
        Notification GetLeadRoutingList();

        Instructions GetInstructions(string IdListing);
        List<Showing> GetShowings(string IdListing);

        List<UploadedProtectedFile> GetProtectedFiles(string IdSource, int IdFileType);
        List<UploadedFile> GetFiles(int IdFileType);

        //List<KeyValuePair<string, int>> GetReports();
        List<ReportConfig> GetReports();
        ReportConfig GetReportConfigById(int IdReport);

        int AddMassEmailCampaign(string Name, string PreviewEmailHTML = null);

        List<MassEmailCampaign> GetMassEmails();

        List<DripMarketingCampaign> GetDripMarketingCampaigns();

        List<CampaignStats> GetMassEmailUserStatusDetail(int IdCampaign);

        List<Listing> GetOpenHouseListings();


        List<Contact> GetShowingAgents();

        CustomerInfo GetCustomerInfo(int IdLead);
    }

    
}