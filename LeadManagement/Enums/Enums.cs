namespace Gabriels.CRM.LeadManagement
{
    public enum CampaignType
    {
        ListingSearch = 10, 
        DripMarketing = 50,
        ListingDripWorkflow = 60,
        MassEmail = 1000
    }

    public enum SSOProvider
    {
        ToolkitCMA=10, XpressDocs = 20, ListHub=30, DotLoop=40,  OLR = 50, CloudCMA = 60, Default =0
 
    }

    public enum ValidationStatus
    {   Unread = 0,
        Opened = 1,
        Unsubscribed = -1,
        Clicked = 10
    }

    public enum EventStatus
    {
        Deleted = -10,
        Scheduled = 10,
        Completed = 100
    }

    public enum EmailTemplateType
    {
        Listings = 10,
        Customized = 20
    }

    public enum EntryType
    {
        Listing,
        Search
    }

    public enum UserType
    {
        Broker = 1, 
        Agent = 2
    }

    public enum PageAction
    {
        Undefined,
        //auth
        Login,
        Logout,
        Signup,
        ForgotPassword,

        Unsubscribe,


        GetAccounts,

        ViewAll,
        ViewAllGroups,
        Detail,
        ViewAllPortfolioUsers,



        DeleteLead,
        DeleteContact,
        DeleteContactGroup,
        DeleteEvent,

        UpdateProfile,
        UpdateContact,
        UpdateTemplate,
        Update,
        UpdateCampaignStatus,
        UpdateEvent,
        ConvertPortfolioUserToLead,

        GetSearchFilters,
        GetSuggest,
        GetThemes,
        ReassignLead,
        AddLeadActivity,
        AddLeadCampaign,
        AddContactGroup,
        AddContact,
        AddTemplate,
        AddServiceProvider,


        MoveContactGroup,
        CreateLead,

        RegisterPushNotification,
        UnRegisterPushNotification,

        //stats
        GetLeadStatusCount,
        GetLeadStatus,
        GetLeadType,
        GetLeadCount,
        GetLeadMessage,
        GetCampaignEmails,
        GetChildContacts,
        //calendar
        AddEvent,
        RequestLeadUpdate,
        Email,
        GetLeadRouting,
        UpdateLeadRouting,
        AcknowledgeLeadRouting,
        UpdateLeadCampaign,
        PreviewEmailTemplate,
        GetEmailRecipientsCount,
        FilteredAgentsToCSV,
        
        GetWizardContext,
        MarkAsCompleted,
        ViewScheduled,

        GetInstructions,
        UpdateInstructions,
        GetShowings,
        UpdateShowing,
        AddShowing,
        DeleteShowing,
        ImportLead,
        ViewAllNotifications,
        GetTags,
        GetUtilityServiceContext,
        GetProtectedFiles,
        GetFiles,
        DeleteTemplate,
        RunReport,
        GetLaunchAllStatus,
        GetLaunchStatusById,
        UpdateLaunchStatus,
        DeleteFile,
        AddDeal,
        UpdateDeal,
        GetMassEmailStats,
        CreateOpenHouseLead,
        GetActivityType,
        GetActivityCount,
        DeleteDeal,
        GetAgentActivitySummary,
        GetShowingAgents,
        GetCustomerInfo,
        UpdateCustomerInfo,
        GetBrokerAgents,
        ConvertContactToLead,
        AddEventTemplateAssociation,
        GetEventTemplateAssociations,
        AddDripMarketingCampaign,
        GetWorkflows,
        CreateFolder,
        UpdateFile,
        UpdateProtectedFile,
        AddPocketListing,
        PocketListingDetail,
        UpdatePocketListing,
        ToCSV,
        GetTeams,
        GetCustomerDocumentTypes,
        DeleteProtectedFile,
        GetWidgetsConfigurations,
        GetWidgetData,
        GetListingByMLSId,
        GetEmailTemplateGroups,
        MoveEmailTemplateGroup,
        GetAgentContactInfo,
        GetPropertyWebsite,
        UpdatePropertyWebsiteSettings,
        CreatePropertyWebsite,
        DeleteServiceProvider,

        PreviewGeneratedTemplate,
        GenerateTemplate,
        ViewAllCategories,
        UpdateServiceProvider,
        ViewAllReviews,
        ReviewServiceProvider,
        GetLeadRoutingList,
        CreateTeam,
        UpdateTeam,

        GetTeamAgentsByTeamId,
        GetDealStatus,
        ProcessPdfBrochure,
        SharePdfBrochure,
        EmailPdfBrochure,
        GetPredefinedTagValues,
        GetLeadFlag,
        GetAllActivityType,
        GetTagCount,
        ViewMyListings,

        XcelerateConnect,
        UpdateLeadStatus,
        GenerateIdWebsite,
        ConfigureAdminSetup,
        CompleteBetaSiteSetup,
        XcelerateConnectSendLink,

        AllowSiteSetup,
        CompleteBetaSiteCMSSetup,
        SendTestEmail,
       
       
        AddLeadListingAssociation,
       
        StartLeadRouting,
        SaveCustomerAccountHealthSurvey,
        RequestFloorDuty,
        GetFloorDutySchedule,
        GetAgentsOnDuty,
        GetCampaignEmailById,
        CheckDomainNames,
        GetlistingImpressionsReportData,
        GetListingRawDataById,
        GetFollowUps,
        AddRecurringEvent,
        UpdateRecurringEvent,
        ViewAllRecurringEvents,
        DeleteRecurringEvent,
        GetRecurringEventById,
        GetMassEmailReciepientGroups,
        ConvertToImageAndUpload,
        UpdateWidget,
        
        GetListingCalendarEvents,
        GetListingExpense,
        AddListingExpense,
        DeleteListingExpense,
        LeadLookup,
        GetRecommendedListings,
        ViewAllUsers,
        GetAEProjectUsers,
        GetAllAssistants,
        GetPermissionGroupsLookup,
        UpdateAppUser,
        GetTempAuthenticationToken,
        ViewCompanyListings,
        PreviewListingAlertResults,
        GetAllShowings,
        GetAgentsAllFields,
        RegisterUser,
        PushMessage,
        ViewAllMessages,

        DeletePocketListing,
        GetEmailTemplateListingSection,
        UpdateDripMarketingCampaign,
       
        AppendRecordLookup,
        GetReferralAgents,
        
        AddListingNote,
        GetListingNotes,
        UpdateListingNote,
        AddListingDocument,
        UpdateListingDocument,
        DeleteListingDocument,
        ProcessPrintBrochurePayment,
        CalculatePrintOrderAmount,
        EnhanceListing,
        GetUserAdminSSOLoginToken,
        UpdatePrintOrderStatus,
        UpdateDripEmailStatus,
        DeleteTeam,
        GetCampaignSocialCounts,
        
        CreateDripMarketingWorkflow,
        UpdateDripMarketingWorkflow,
        CreateDripMarketingWorkflowTask,
        GetWorkflowTasks,
        RemoveWorkflowTask,
        RemoveWorkflow,
        GetWorkflowById,
        UpdateDripMarketingWorkflowTask,
        AddDripMarketingCampaignRecipients,
        DeleteContacts,
        GetCustomerPaymentProfiles,
        CreatePropertyDomain,
        ViewSoldListings,
        CreateAgentBlog,
        GetAgentBlog,
        SendSSOLoginData,
        ForwardLead,
        GetLeadStatusTypeAndFlag,
        GetStaticConfigurations,
        ViewAllRsvpEvents,
        UpdateRsvpEvent,
        AcknowledgeRsvpEvent,
        GetRsvpEventRecipientsById,
        CreateRsvpEvent,
        ViewRsvpEventDetail,
        DeleteRsvpEvent,
        GetFileTag,
        RequestListingSupport,
        AEConfiguration,
        AppendAEProjectLog,
        RunReportAction,
        GetLeadEmailContext,
        RequestTestimonial,
        GetTestimonial,
        ResendTestimonial,
        TagContacts,
        RemoveContactsTag,
        GetStaticPage,
        GetCMSWebsiteRedirect,
        DeleteListingNote,
        GetMPSEmailById,
        GetQuickSearchResults,
        GetQueueDripEmailPending,
        UpdateQueueDripEmail,
        AddProjectTask,
        DeleteProjectTask,
        AddProjectSubmission,
        UpdateProjectTask,
        UpdateProjectSubmission,
        RequestMarketingPackage,
        GetProjectStatus,
        GetProjectSubtasks,
        SubmitForm,
        DeleteLeads,
        SubmitMarketingRequest,
        CompleteProjectTask,
        PushCustomFormSubmission,
        GetJWToken,
        SubmitListingDocumentForReview,
        UpdateListingDocumentPrintApprovalStatus,
        GetOffices,
        GetListingMarketingRequest,
        GetSmsTemplates,
        PushLeadSMSMessage,
        GetLeadDeals,
        GetAODTaskStatus,
        AddAODTask,
        GetAODTaskType,
        GetAvailableAssistants,
        ViewAllEvents,
        AddAssistantAvailability,
        GetAODCalendar,
        GetLeadReferralInfo,
        GetAETaskType,
        AddAEProjectTask,        
        TransitionTask,
        CompleteAEProject,
        GetAssistantAvailabilityCalendarAdminView,
        DeleteAssistantAvailability,
        UpdateAssistantAvailability,
        AddProjectTasks,
		GetContacts,
        GetTransitions,
        Reassign,
        CompleteAODTask,
        RejectAODTask,
        ConnectToMyMarketingMattersPrintPortal,
        TempStorePdfBrochure,
        CreatePMPackageRequest,
		GetContactListingAgentInfo,
		DeleteLeadRecordAssociation,
        GetListingsByIds,
		PMPGetDesigners,
        PMPGetAvailabilityStatuses,
        PMPGetServices,
        GetPackageExtraOptions,
        GetPMPackages,
        CreateALaCarteRequest,
        AcceptRequestPM,
		RejectRequestPM,
        GetListingHasPackageRequest,
        ReassignPM,
		PMPGetDesignerAvailabilityStatus,
		PMPSetDesignerAvailabilityStatus,
        ClosePM, 
        CancelPM,
        AddProjectSubmissionPM,        
        GetTaskPropertyWebsiteDomain,
        CompleteWithTimePM,
        GetPackageUploadPdfs,
        ImportToListingDocumentsPM,
        GetLeadReferrals,
        DeleteLeadReferral,
        AddLeadReferralInfo,
        GetLeadReferral_Sources_Agents_Statuses_Categories,
        AddLeadReferralSources,
        UpdateListingSearchCampaign,
        DeleteListingSearchCampaign
    }

    public enum ListingFilterType
    {
        CompanyListings, AgentListings, AgentSoldListings, All
    }



}