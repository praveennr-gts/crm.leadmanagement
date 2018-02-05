using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.InternalClasses;

namespace Gabriels.CRM.LeadManagement
{
    public interface ILoginUser
    {
        string Token { get; }
        string Name { get; }
        string AppUserName { get;  }
        string ProfileImageUrl { get; set; }        
        string FirstName { get; }
        string LastName { get; }
        string DisplayTeams { get; }
        string AgentDecodeSpokenLanguages { get; }        
       
        List<FormConfig> GetFormConfigurations();

        List<Team> Teams { get; }
        string IdUser { get; }
        int IdAppUser { get; }
        int IdAccount { get; }
        int IdAccountGroup { get; }
        int IdPermissionGroup { get; }
        List<string> RestrictedViews { get; }
        UserType UserType { get; }
        RecordType RecordType { get; }
        string Phone { get; }
        string LeadRoutingEnabled { get; }

        string GetPageContent(int idPage);

        string OfficePhone { get; }
        string PhotoUrl { get; }
        string Email { get;  }
        string FacebookUrl { get; }
        string TwitterUrl { get; }
        string LinkedInUrl { get;  }
        string RealtorProfileUrl { get; }
        string InstagramUrl { get; set; }
        string ContactEmail { get; set; }
        string ContactMobile { get; set; }
        string ContactWebsite { get; set; }

        string IdNotificationPreference { get; }

        
        List<PMPDesigner> PMPGetDesigners();
		
		int PMPGetDesignerAvailabilityStatus();
		int PMPSetDesignerAvailabilityStatus(int IdAvailabilityStatus);
		
		string DeleteProjectTask(int IdProjectTask);
        bool TransitionTask(int IdTask, int IdTransition, int? IdAssistant = null);


        //List<AODAssistant> GetAvalableAssistants(string StartDate, string EndDate);
        List<AODAssistant> GetAvalableAssistants(List<AODTaskRequest> AODTaskRequests);
        List<PMPAvaialability> PMPGetAvailabilityStatuses();
        List<AODTaskType> GetAODTaskType();
        Website Website { get; }
        string HeaderLogo { get; }
        //FormConfig GetFormConfiguration(int IdFormType);
        Dictionary<string, object> GetContactContext(string idContact);


        ProjectTask GetProjectTaskDetail(int IdTask);
        List<ProjectSubmission> GetProjectSubmissions(int IdTask);
        List<TaskTransition> GetTaskTransitions(int IdTask, string View ="full");
        List<PMPService> PMPGetServices();
        List<KeyValuePair<int, string>>GetProjectStatus(string IdTaskType = null);
        List<KeyValuePair<int, string>> GetPMPProjectStatus();
        string PropertyWebsiteURL { get; }

        bool Exists();
        Configuration Configuration { get; }
        bool GoogleSyncEnabled { get; set; }

        bool PushLeadSMSMessage(int IdLead, string Body, string ToPhoneNumber);
        List<AgentInfo> GetTeamAgentsByTeamId(int IdTeam);
        QueueDripEmailPending GetQueueDripEmailPending(int id);
        MarketingRequest GetListingMarketingRequest(string IdListing);
        Dictionary<string, object> RenderContext { get; }
        List<SmsTemplate> GetSmsTemplates();
        List<OfficeInfo> Offices { get; }
        //we can return BrokerOffices for Agent login - 

        List<AgentInfo> Agents { get; }
        List<AgentInfo> BrokerAgents { get; }
        List<ListingAgent> GetContactListingAgentInfo(string ListingIdAgents, int IdAccountListing=0);
        List<ListingAgent> GetContactListingAgentInfo(string[] ListingsIdAgents);
        KeyValuePair<string, string> PunchoutToPortalAndGetRedirectUrl(string useragent, string artworkUrl, string returnUrl, string idDocument, string supplierPartID, string byerSessionId);
        List<AgentInfo> GetRegisteredAgents();
        List<FloorDuty> GetFloorDutySchedule(string StartDate = null, string EndDate = null);
        List<MyPortfolioUser> GetPortfolioUsers();

        List<Lead> GetLeads(int Mode = 1, string IdLeads = null, string IdAgent = null);
		FilteredTableSearchResult GetContacts(string IdContacts = null, string IdAgent = null, int? IdContactGroup = null, string Tag = null, int RecordsFrom = 0, int? RecordsTo = null, string SearchTerm = null, string OrderBy = "name", bool OrderAscending = true);

        List<ServiceProvider> GetServiceProviders(int? IdServiceProviderCategory = null);

        List<ServiceProviderReview> GetServiceProviderReviews(int IdServiceProvider);
        List<EventTemplateAssociation> GetEventTemplateAssociations();
        Contact GetContact(int IdContact);

        ServiceProvider GetServiceProvider(int IdServiceProvider);
        List<string> GetPredefinedTagValues();
        List<ContactGroup> GetContactGroups();
        List<KeyValuePair<int, string>> GetServiceProviderCategories();
        List<DripMarketingWorkflow> GetDripMarketingWorkflows(int IdCampaignType = 50);

        
        List<WorkflowTask> GetDripMarketingWorkflowTasks(int IdDripMarketingWorkflow);

        List<ListingSearchCampaign> GetListingSearches();
        //Campaign GetCampaign(int ID);
        ListingSearchCampaign GetListingSearch(int ID);

        List<Template> GetTemplates(int Type = (int)EmailTemplateType.Customized);

        List<KeyValuePair<string, int>> GetEmailTemplateGroups();
        Template GetTemplate(int ID);
        KeyValuePair<Int64, List<Listing>> GetFilteredListings(ActionParams Parameters, 
           ListingFilterType filterType = ListingFilterType.All, 
            Pipeline Pipeline = Pipeline.ActiveListings);
        List<Listing> GetPocketListings();
        KeyValuePair<Int64, List<Listing>> GetOfflineListings();
        bool TagContacts(string contacts, string tag);
        bool RemoveContactsTag(string tag);
        List<Listing> GetExpiredListings(ActionParams Parameters);
        
        Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters();
        Lead GetLead(int IdLead);

        Listing GetListing(string IdListing);
        Listing GetExpiredListing(string IdListing);
        Listing GetOfflineListing(string IdListing);
        Listing GetListingByIdMLS(string IdMls, Pipeline PipelineInfo = Pipeline.ActiveListings);
        Listing GetPocketListing(int IdListing);
        List<Deal> GetDeals();
        Deal GetDeal(int IdDeal);


        ProcessActionResult GetLatestLeadMessage(int RecordCount);
        List<KeyValuePair<string, int>> GetLatestLeadCount(int Mode, string IdAgent = null);
        List<KeyValuePair<string, int>> GetLatestActivityCount(int Mode, int IdActivityType, string IdAgent = null);
        List<ActivitySummary> GetAgentActivitySummary(int TimeUnit, string IdTeam, int IdLeadStatus = 0);
        List<KeyValuePair<string, int>> GetLeadStatusCount(string IdAgent = null);
        List<KeyValuePair<string, int>> GetTagCount();
        List<KeyValuePair<string, int>> GetLeadStatus();
        List<KeyValuePair<string, int>> GetLeadType();
        List<KeyValuePair<string, int>> GetActivityType();
        List<ActivityType> GetAllActivityType(int? IdTeam = null);
        List<KeyValuePair<string, int>> GetCustomerAllStatus();
        List<GTSCustomerLaunchStatus> GetCustomerStatusById(int IdLead);
        List<Listing> GetListingsByIds(string Ids);

        //TODO: AE_Project_Notes ..REMOVE IT 
        List<AEProject> GetAEProjectConfig();

        List<AETaskType> GetAETaskType();

        List<CalendarEvent> GetCalendarEvents(string IdListing = null);
        List<RecurringEvent> GetRecurringEvents();
        RecurringEvent GetRecurringEventById(int Id);
        List<FollowUpLead> GetFollowUpLeads();

        ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters);

        List<Team> GetAgentTeams();
        LeadRouting GetLeadRouting();

        List<KeyValuePair<int, string>> GetLeadRoutingType();
        Notification GetLeadRoutingList();
        Instructions GetInstructions(string IdListing);
        List<Showing> GetShowings(string IdListing);
        List<UploadedProtectedFile> GetProtectedFiles(string IdSource, int IdFileType);
        List<UploadedFile> GetFiles(int IdFileType, string Tag = null);
        List<String> GetFileTag(int IdFileType);
        List<ReportConfig> GetReports();
        
        List<MassEmailCampaign> GetMassEmails();
        List<DripMarketingCampaign> GetDripMarketingCampaigns();
        List<CampaignStats> GetMassEmailUserStatusDetail(int IdCampaign);
        KeyValuePair<Int64, List<Listing>> GetOpenHouseListings();
        List<Contact> GetShowingAgents();
        CustomerInfo GetCustomerInfo(int IdLead);

        LeadReferralInfo GetLeadReferralInfo(int IdReferral);
        bool DeleteLeadReferral(int IdReferral);
        FilteredTableSearchResult GetLeadReferrals(int ReferralType, 
            DateTime? start = null,
            DateTime? end = null,
            string service = null,
            int RecordsFrom = 0,
            int? RecordsTo = null,
            string SearchTerm = null,
            string OrderBy = "Date",
            bool OrderAscending = true);

        ReportConfig GetReportConfigById(int IdReport);
        int ConvertPortfolioUserToLead(int IdUser);
        int AddMassEmailCampaign(string Name, int IdEmailTemplate, string PreviewEmailHTML = null, string PreviewEmailSubject = null );

        List<WidgetConfig> GetWidgetsConfigurations(string Type=null);
        List<KeyValuePair<string, int>> GetWidgetData(ActionParams Parameters);
        List<KeyValuePair<string, int>> GetCustomerDocumentTypes();

        PropertyWebsite GetPropertyWebsite(string IdListing);
        int CreatePropertyWebsite(string IdListing, int? IdTemplate);

        bool UpdatePropertyWebsite(int IdPropertyWebsite, int ProcessStatus, string ResponseLog = null,
                                   string WebsiteUrl = null, string DomainName = null, string Username = null, string Password = null);

        List<KeyValuePair<string, int>> GetDealStatus();
        List<KeyValuePair<string, string>> GetLeadFlag();


        ListingImpressionsReportData GetListingImpressions(string IdListing, int Mode);


        List<KeyValuePair<string, int>> GetContactTags();

        List<CustomWidgetConfig> GetCustomWidgets();

        CustomWidgetConfig GetCustomWidgetByIdWidgetTemplate(int IdCustomWidgetTemplate);
        CampaignReciepientGroups GetMassEmailReciepientGroups(int GetInt);

        SsoCredentials GetSSOLoginCredentials(SSOProvider SsoProvider);
        string GetAgentCMSWebsiteUrl();

        List<RecommendedListing> GetRecommendedListings(string RecommendedLeadToken);

        List<AppUserInfo> GetAppUsers();

        List<AppUserInfo> GetAEProjectUsers();

        List<AODAssistantAvailability> GetAssistantAvailabilityCalendarAdminView();

        List<AODAssistantAvailability> AODAssistantAvailabilityCalendar();

       List< KeyValuePair<int, string>> GetPermissionGroupsLookup();

        string GetTempAuthenticationToken(int IdAppUser);

        List<Showing> GetAllShowings();

        List<Dictionary<string, object>> GetDBAgentsAllFields();

        bool PushMessage(string IdAgents, string Body, int MessageVia);

        List<MessageQueueItem> GetAllMessageQueueItem(int FilterMonthLimit = 2);

        bool EnhanceListing(string IdListing, string IpAddress, ActionParams Parameters);

        List<TypeMultimedia> GetListingMultimedia(string IdListing);

        List<KeyValuePair<string, string>> GetReferralAgents();

        List<ListingDocument> GetListingDocuments(string Idlisting);

        List<PrintOrder> GetPrintOrders();

        List<KeyValuePair<int, string>> GetPropertyWebsiteThemes();

        DripMarketingWorkflow GetDripMarketingWorkflowById(int IDDripMarketingWorkflow);

        AgentBlog GetAgentBlog(int IdAppUser);

        bool AppendAgentBlogLog(string IdAgent, string WebsiteUrl, string Username, string Password);

        bool ForwardLead(int IdLead, string Email);
       
        List<RsvpEvent> GetRsvpEvents();
        bool DeleteRsvpEvent(int IdRsvpEvent);

        bool AcknowledgeRsvpEvent(int IdRsvpEvent);
        RsvpEvent GetRsvpEventById(int IdRsvpEvent);
        LogMPSEmail GetMPSEmailById(int IdEmail);
        List<QuickSearchResult> GetQuickSearchResult(string term);
        bool DeleteListingNote(int IdNote);
        List<Theme> GetThemes(string Section);

        List<ProjectTask> GetProjectTasks(string IdTaskType, string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false);

        List<ProjectTask> GetPMPTasks(string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false);
        List<ProjectTask> GetAQTasks(string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false);

        int AddPMPRequestTask(int PackageId, int Assignee, string IdListing, string Address, string Notes, string ExtraOptions, string selectedImages, string customUrl, int ColistingAgent, int BrochurePrice);
        int CreateALaCarteRequest(string IdListing, string Address, int Assignee, string Services);
        List<int> AddProjectTasks(List<ProjectTask> Tasks);
        List<KeyValuePair<int, string>> GetAllAssistants();
        List<PMPExtraOption> GetPackageExtraOptions();
        List<PMPackage> GetPMPackages();
        bool DeleteLeadRecordAssociation(int IdLead);
        bool GetListingHasPackageRequest(string IdListing);
        string GetTaskPropertyWebsiteDomain(int IdTask);

    }

    
}