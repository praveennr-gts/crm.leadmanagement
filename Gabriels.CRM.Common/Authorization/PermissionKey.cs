using Newtonsoft.Json;

namespace Gabriels.CRM.Common.Authorization
{
    public class PermissionKey
    {
        [JsonProperty]
        public const string ViewCalendar = "view-calendar";
        [JsonProperty]
        public const string AddEditEvent = "add-edit-event";
        [JsonProperty]
        public const string ViewLead = "view-lead";
        [JsonProperty]
        public const string AddEditLead = "add-edit-lead";
        [JsonProperty]
        public const string DeleteLead = "delete-lead";
        [JsonProperty]
        public const string ReassignLead = "reassign-lead";
        [JsonProperty]
        public const string RouteLead = "route-lead";
        [JsonProperty]
        public const string ViewMyPortfolioUsers = "view-myportfolio-users";
        [JsonProperty]
        public const string ViewAllLeads = "view-all-leads";
        [JsonProperty]
        public const string ViewMylisting = "view-mylisting";
        [JsonProperty]
        public const string ViewMlsListing = "view-mls-listing";
        [JsonProperty]
        public const string ViewExpiredListing = "view-expired-listing";
        [JsonProperty]
        public const string ViewPocketListing = "view-pocket-listing";
        [JsonProperty]
        public const string AddEditPocketListing = "add-edit-pocket-listing";
        [JsonProperty]
        public const string AddListingEnhancement = "add-listing-enhancement";
        [JsonProperty]
        public const string ScheduleShowings = "schedule-showings";
        [JsonProperty]
        public const string ViewWorkflows = "view-workflows";
        [JsonProperty]
        public const string AddEditWorkflow = "add-edit-workflow";
        [JsonProperty]
        public const string DeleteWorkflow = "delete-workflow";
        [JsonProperty]
        public const string ViewListingAlert = "view-listing-alert";
        [JsonProperty]
        public const string AddEditListingAlert = "add-edit-listing-alert";
        [JsonProperty]
        public const string ArchiveCampaign = "archive-campaign";
        [JsonProperty]
        public const string ViewMassEmailDetails = "view-mass-email-details";
        [JsonProperty]
        public const string ViewTemplate = "view-template";
        [JsonProperty]
        public const string AddEditTemplates = "add-edit-templates";
        [JsonProperty]
        public const string DeleteTemplate = "delete-template";
        [JsonProperty]
        public const string ViewXcelerateLibraryTemplate = "view-xcelerate-library-template";
        [JsonProperty]
        public const string EditXcelerateLibraryTemplate = "edit-xcelerate-library-template";
        [JsonProperty]
        public const string SendEmail = "send-email";
        [JsonProperty]
        public const string ViewDownloadAgentListingImages = "view-download-agent-listing-images";
        [JsonProperty]
        public const string ViewDownloadAgentHeadshot = "view-download-agent-headshot";
        [JsonProperty]
        public const string AddChangeAgentHeadshot = "add-change-agent-headshot";
        [JsonProperty]
        public const string ViewAgentMarketingImages = "view-agent-marketing-images";
        [JsonProperty]
        public const string ViewChartsImages = "view-charts-images";
        [JsonProperty]
        public const string ViewContact = "view-contact";
        [JsonProperty]
        public const string AddEditContact = "add-edit-contact";
        [JsonProperty]
        public const string DownloadContact = "download-contact";
        [JsonProperty]
        public const string UploadContact = "upload-contact";
        [JsonProperty]
        public const string CreateTags = "create-tags";
        [JsonProperty]
        public const string CreateGroupsTeams = "create-groups-teams";
        [JsonProperty]
        public const string ConvertToLead = "convert-to-lead";
        [JsonProperty]
        public const string ViewDeal = "view-deal";
        [JsonProperty]
        public const string AddEditDeal = "add-edit-deal";
        [JsonProperty]
        public const string DeleteDeal = "delete-deal";
        [JsonProperty]
        public const string EditCommission = "edit-commission";
        [JsonProperty]
        public const string UploadDocuments = "upload-documents";
        [JsonProperty]
        public const string ViewDownloadDocuments = "view-download-documents";
        [JsonProperty]
        public const string DeleteDocuments = "delete-documents";
        [JsonProperty]
        public const string ViewReports = "view-reports";
        [JsonProperty]
        public const string ViewReportsAllAgents = "view-reports-all-agents";
        [JsonProperty]
        public const string ViewReportsAllDesigners = "view-reports-all-designers";
        [JsonProperty]
        public const string AddEditServiceProvider = "add-edit-service-provider";
        [JsonProperty]
        public const string ViewServiceProvider = "view-service-provider";
        [JsonProperty]
        public const string DeleteServiceProvider = "delete-service-provider";
        [JsonProperty]
        public const string AddReview = "add-review";
        [JsonProperty]
        public const string AddEditTeams = "add-edit-teams";
        [JsonProperty]
        public const string DeleteTeam = "delete-team";
        [JsonProperty]
        public const string ManageUsers = "manage-users";
        [JsonProperty]
        public const string LoginAsUser = "login-as-user";
        [JsonProperty]
        public const string ViewWidgets = "view-widgets";
        [JsonProperty]
        public const string EditWidgets = "edit-widgets";
        [JsonProperty]
        public const string ViewRsvpEvents = "view-rsvp-events";
        [JsonProperty]
        public const string AddEditRsvpEvent = "add-edit-rsvp-event";
        [JsonProperty]
        public const string ViewAodTask = "view-aod-task";
        [JsonProperty]
        public const string ViewAqTask = "view-aq-task";
        [JsonProperty]
        public const string ViewPmpTask = "view-pmp-task";
        [JsonProperty]
        public const string ViewAeTask = "view-ae-task";
        [JsonProperty]
        public const string PmpMkApproval = "pmp-mk-approval";
        [JsonProperty]
        public const string PmpPostcardDesigner = "pmp-postcard-designer";
        [JsonProperty]
        public const string AqTaskAdmin = "aq-task-admin";
        [JsonProperty]
        public const string AqApproval = "aq-approval";
        [JsonProperty]
        public const string AodTaskAdmin = "aod-task-admin";
        [JsonProperty]
        public const string PmpTaskAdmin = "pmp-task-admin";
        [JsonProperty]
        public const string AeTaskAdmin = "ae-task-admin";
        [JsonProperty]
        public const string ViewDashboard = "view-dashboard";
        [JsonProperty]
        public const string ViewOfflineListing = "view-offline-listing";
        [JsonProperty]
        public const string ViewAgentBranding = "view-agent-branding";
        [JsonProperty]
        public const string ViewCompanyTemplate = "view-company-template";
        [JsonProperty]
        public const string ViewListingMarketing = "view-listing-marketing";
        [JsonProperty]
        public const string ViewBranding = "view-branding";
        [JsonProperty]
        public const string ViewTeams = "view-teams";
        [JsonProperty]
        public const string ViewIncomingSpreadsheet = "view-incoming-spreadsheet";
        [JsonProperty]
        public const string ViewOutgoingSpreadsheet = "view-outgoing-spreadsheet";
        [JsonProperty]
        public const string ViewSoldListings = "view-sold-listings";
        [JsonProperty]
        public const string ViewLinks = "view-links";
        [JsonProperty]
        public const string ViewDbOfflineListing = "view-db-offline-listing";
        [JsonProperty]
        public const string ViewCompanyImages = "view-company-images";
        [JsonProperty]
        public const string ViewPrintOrder = "view-print-order";
        [JsonProperty]
        public const string ViewCustomer = "view-customer";
        [JsonProperty]
        public const string ViewVendor = "view-vendor";
        [JsonProperty]
        public const string ViewCompanyListing = "view-company-listing";
        [JsonProperty]
        public const string DeleteContact = "delete-contact";
        [JsonProperty]
        public const string ExchangeSync = "exchange-sync";
        [JsonProperty]
        public const string GoogleSync = "google-sync";
        [JsonProperty]
        public const string ScheduleShowingsForExternalListings = "schedule-showings-for-external-listings";
        [JsonProperty]
        public const string AddEditContactGroup = "add-edit-contact-group";
        [JsonProperty]
        public const string FloorDuty = "floor-duty";
        [JsonProperty]
        public const string RemoveTags = "remove-tags";
        [JsonProperty]
        public const string DeleteEmailListingTemplate = "delete-email-listing-template";
        [JsonProperty]
        public const string DeletePrintListingTemplate = "delete-print-listing-template";
        [JsonProperty]
        public const string PropertyWebsite = "property-website";
        [JsonProperty]
        public const string ViewPropertyWebsite = "view-property-website";
        [JsonProperty]
        public const string ViewListings = "view-listings";
        [JsonProperty]
        public const string DownloadLead = "download-lead";
        [JsonProperty]
        public const string AddEditProject = "add-edit-project";
        [JsonProperty]
        public const string PropertyDomain = "property-domain";
        [JsonProperty]
        public const string PrintListing = "print-listing";
        [JsonProperty]
        public const string AddEditAvailability = "add-edit-availability";
        [JsonProperty]
        public const string CreateTaskBehalfUser = "create-task-behalf-user";
        [JsonProperty]
        public const string ViewPrivateContactGroups = "view-private-contact-groups";
        [JsonProperty]
        public const string ClearCache = "clear-cache";
        [JsonProperty]
        public const string AddLeadRecordAssociation = "add-lead-record-association";
        [JsonProperty]
        public const string ViewMarketPulseData = "view-marketpulse";
    }
}
