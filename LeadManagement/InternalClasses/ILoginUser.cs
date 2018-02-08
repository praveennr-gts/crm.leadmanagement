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
		int PMPSetDesignerAvailabilityStatus(int idAvailabilityStatus);
		
		string DeleteProjectTask(int idTask);
        bool TransitionTask(int idTask, int idTransition, int? idAssistant = null);


        //List<AODAssistant> GetAvalableAssistants(string StartDate, string EndDate);
        List<AODAssistant> GetAvalableAssistants(List<AODTaskRequest> AODTaskRequests);
        List<PMPAvaialability> PMPGetAvailabilityStatuses();
        List<AODTaskType> GetAODTaskType();
        Website Website { get; }
        string HeaderLogo { get; }
        //FormConfig GetFormConfiguration(int IdFormType);
        Dictionary<string, object> GetContactContext(string idContact);


        ProjectTask GetProjectTaskDetail(int idTask);
        List<ProjectSubmission> GetProjectSubmissions(int idTask);
        List<TaskTransition> GetTaskTransitions(int idTask, string view ="full");
        List<PMPService> PMPGetServices();
        List<KeyValuePair<int, string>>GetProjectStatus(string idTaskType = null);
        List<KeyValuePair<int, string>> GetPMPProjectStatus();
        string PropertyWebsiteURL { get; }

        bool Exists { get; }
        Configuration Configuration { get; }
        bool GoogleSyncEnabled { get; set; }

        bool PushLeadSMSMessage(int idLead, string body, string toPhoneNumber);
        List<AgentInfo> GetTeamAgentsByTeamId(int idTeam);
        QueueDripEmailPending GetQueueDripEmailPending(int id);
        Dictionary<string, object> RenderContext { get; }
        List<OfficeInfo> Offices { get; }
        //we can return BrokerOffices for Agent login - 

        List<AgentInfo> Agents { get; }
        List<AgentInfo> BrokerAgents { get; }
        List<ListingAgent> GetContactListingAgentInfo(string ListingIdAgents, int IdAccountListing=0);
        List<ListingAgent> GetContactListingAgentInfo(string[] ListingsIdAgents);
        KeyValuePair<string, string> PunchoutToPortalAndGetRedirectUrl(string userAgent, string artworkUrl, string returnUrl, string idDocument, string supplierPartId, string byerSessionId);
        List<AgentInfo> GetRegisteredAgents();
        List<FloorDuty> GetFloorDutySchedule(string startDate = null, string endDate = null);
        List<MyPortfolioUser> GetPortfolioUsers();

        List<Lead> GetLeads(int mode = 1, string idLeads = null, string idAgent = null);
		FilteredTableSearchResult GetContacts(string idContacts = null, string idAgent = null, int? idContactGroup = null, string tag = null, int recordsFrom = 0, int? recordsTo = null, string searchTerm = null, string orderBy = "name", bool orderAscending = true);

        List<ServiceProvider> GetServiceProviders(int? idServiceProviderCategory = null);

        List<EventTemplateAssociation> GetEventTemplateAssociations();
        Contact GetContact(int idContact);

        ServiceProvider GetServiceProvider(int idServiceProvider);
        List<string> GetPredefinedTagValues();
        List<ContactGroup> GetContactGroups();
        List<KeyValuePair<int, string>> GetServiceProviderCategories();
        List<DripMarketingWorkflow> GetDripMarketingWorkflows(int idCampaignType = 50);

        
        List<WorkflowTask> GetDripMarketingWorkflowTasks(int idDripMarketingWorkflow);

        List<ListingSearchCampaign> GetListingSearches();
        //Campaign GetCampaign(int ID);
        ListingSearchCampaign GetListingSearch(int id);

        List<Template> GetTemplates(int type = (int)EmailTemplateType.Customized);

        List<KeyValuePair<string, int>> GetEmailTemplateGroups();
        Template GetTemplate(int id);
        KeyValuePair<Int64, List<Listing>> GetFilteredListings(ActionParams parameters, 
           ListingFilterType filterType = ListingFilterType.All, 
            Pipeline pipeline = Pipeline.ActiveListings);
        List<Listing> GetPocketListings();
        KeyValuePair<Int64, List<Listing>> GetOfflineListings();
        bool TagContacts(string idContacts, string tag);
        bool RemoveContactsTag(string tag);
        List<Listing> GetExpiredListings(ActionParams parameters);
        
        Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters();
        Lead GetLead(int idLead);

        Listing GetListing(string idListing);
        Listing GetExpiredListing(string idListing);
        Listing GetOfflineListing(string idListing);
        Listing GetListingByIdMLS(string idMls, Pipeline pipelineInfo = Pipeline.ActiveListings);
        Listing GetPocketListing(int idListing);
        List<Deal> GetDeals();
        Deal GetDeal(int idDeal);


        ProcessActionResult GetLatestLeadMessage(int recordCount);
        List<KeyValuePair<string, int>> GetLatestLeadCount(int mode, string idAgent = null);
        List<KeyValuePair<string, int>> GetLatestActivityCount(int mode, int idActivityType, string idAgent = null);
        List<ActivitySummary> GetAgentActivitySummary(int timeUnit, string idTeam, int idLeadStatus = 0);
        List<KeyValuePair<string, int>> GetLeadStatusCount(string idAgent = null);
        List<KeyValuePair<string, int>> GetTagCount();
        List<KeyValuePair<string, int>> GetLeadStatus();
        List<KeyValuePair<string, int>> GetLeadType();
        List<KeyValuePair<string, int>> GetActivityType();
        List<ActivityType> GetAllActivityType(int? idTeam = null);
        List<KeyValuePair<string, int>> GetCustomerAllStatus();
        List<GTSCustomerLaunchStatus> GetCustomerStatusById(int idLead);
        List<Listing> GetListingsByIds(string ids);

        List<CalendarEvent> GetCalendarEvents(string idListing = null);
        List<RecurringEvent> GetRecurringEvents();
        RecurringEvent GetRecurringEventById(int idRecurringEvent);
        List<FollowUpLead> GetFollowUpLeads();

        ProcessActionResult ProcessAction(PageAction action, ActionParams Parameters);

        List<Team> GetAgentTeams();
        LeadRouting GetLeadRouting();

        List<KeyValuePair<int, string>> GetLeadRoutingType();
        Notification GetLeadRoutingList();
        List<Showing> GetShowings(string idListing);
        List<UploadedProtectedFile> GetProtectedFiles(string idSource, int idFileType);
        List<UploadedFile> GetFiles(int idFileType, string tag = null);
        List<String> GetFileTag(int idFileType);
        List<ReportConfig> GetReports();
        
        List<MassEmailCampaign> GetMassEmails();
        List<DripMarketingCampaign> GetDripMarketingCampaigns();
        List<CampaignStats> GetMassEmailUserStatusDetail(int idCampaign);
        KeyValuePair<Int64, List<Listing>> GetOpenHouseListings();
        List<Contact> GetShowingAgents();
        CustomerInfo GetCustomerInfo(int idLead);

        LeadReferralInfo GetLeadReferralInfo(int idReferall);
        bool DeleteLeadReferral(int idReferall);
        FilteredTableSearchResult GetLeadReferrals(int referralType, 
            DateTime? start = null,
            DateTime? end = null,
            string service = null,
            int recordsFrom = 0,
            int? recordsTo = null,
            string searchTerm = null,
            string orderBy = "Date",
            bool orderAscending = true);

        ReportConfig GetReportConfigById(int idReport);
        int ConvertPortfolioUserToLead(int idUser);
        int AddMassEmailCampaign(string campaignName, int idEmailTemplate, string previewEmailHtml = null, string previewEmailSubject = null );

        List<WidgetConfig> GetWidgetsConfigurations(string type=null);
        List<KeyValuePair<string, int>> GetWidgetData(ActionParams parameters);
        List<KeyValuePair<string, int>> GetCustomerDocumentTypes();

        List<KeyValuePair<string, int>> GetDealStatus();

        ListingImpressionsReportData GetListingImpressions(string idListing, int mode);


        List<KeyValuePair<string, int>> GetContactTags();

        List<CustomWidgetConfig> GetCustomWidgets();

        CustomWidgetConfig GetCustomWidgetByIdWidgetTemplate(int idCustomWidget);
        CampaignReciepientGroups GetMassEmailReciepientGroups(int idCampaign);

        SsoCredentials GetSSOLoginCredentials(SSOProvider ssoProvider);
        string GetAgentCMSWebsiteUrl();

        List<RecommendedListing> GetRecommendedListings(string recommendedLeadToken);

        List<AppUserInfo> GetAppUsers();

        List<AppUserInfo> GetAEProjectUsers();

        List<AODAssistantAvailability> GetAssistantAvailabilityCalendarAdminView();

        List<AODAssistantAvailability> AODAssistantAvailabilityCalendar();

       List< KeyValuePair<int, string>> GetPermissionGroupsLookup();

        string GetTempAuthenticationToken(int id);

        List<Showing> GetAllShowings();

        List<Dictionary<string, object>> GetDBAgentsAllFields();

        bool PushMessage(string idAgents, string body, int messageVia);

        List<MessageQueueItem> GetAllMessageQueueItem(int filterMonthLimit = 2);

        bool EnhanceListing(string idListing, string ipAddress, ActionParams parameters);

        List<PrintOrder> GetPrintOrders();

        List<KeyValuePair<int, string>> GetPropertyWebsiteThemes();

        DripMarketingWorkflow GetDripMarketingWorkflowById(int idDripMarketingWorkflow);

        AgentBlog GetAgentBlog(int id);

        bool AppendAgentBlogLog(string idAgent, string websiteUrl, string username, string password);

        bool ForwardLead(int idLead, string email);
       
        List<RsvpEvent> GetRsvpEvents();
        bool AcknowledgeRsvpEvent(int idRsvpEvent);
        RsvpEvent GetRsvpEventById(int idRsvpEvent);
        LogMPSEmail GetMPSEmailById(int idEmail);
        List<QuickSearchResult> GetQuickSearchResult(string term);
        bool DeleteListingNote(int idNote);
        List<Theme> GetThemes(string section);

        List<ProjectTask> GetProjectTasks(string idTaskType, string idListing = null, int? status = null, bool? excludeClosedTasks = false);

        List<ProjectTask> GetPMPTasks(string idListing = null, int? status = null, bool? excludeClosedTasks = false);
        int AddPMPRequestTask(int packageId, int assignee, string idListing, string address, string notes, string extraOptions, string selectedImages, string customUrl, int colistingAgent, int brochurePrice);
        int CreateALaCarteRequest(string idListing, string address, int assignee, string services);
        List<int> AddProjectTasks(List<ProjectTask> Tasks);
        List<KeyValuePair<int, string>> GetAllAssistants();
        List<PMPExtraOption> GetPackageExtraOptions();
        List<PMPackage> GetPMPackages();
        bool DeleteLeadRecordAssociation(int idLead);
        bool GetListingHasPackageRequest(string idListing);
        string GetTaskPropertyWebsiteDomain(int idTask);

    }

    
}