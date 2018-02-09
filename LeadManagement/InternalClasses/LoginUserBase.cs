using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using System.Security.Cryptography;
using System.Text;
using LeadManagement.InternalClasses;

namespace Gabriels.CRM.LeadManagement
{

    public class LoginUserBase : ILoginUser
    {
        #region Fields And Properties

        protected Dictionary<string, string> _EneRecord { get; set; }

        public bool Exists()
        {
            return _EneRecord.Count > 0;
        }

        private List<AgentInfo> _Agents { get; set; }
        private List<OfficeInfo> _Offices { get; set; }
        
        private List<AgentInfo> _BrokerAgents { get; set; }

        private List<Team> _Teams { get; set; }

        private Configuration _Configuration = new Configuration();
        
        public Configuration Configuration
        {
            get { return _Configuration; }
        }

        private bool _googleSyncEnabled = false;

        private string _propertyWebsiteURL = "";
        public string PropertyWebsiteURL
        {
            get { return _propertyWebsiteURL; }
        }

        public bool GoogleSyncEnabled
        {
            get { return _googleSyncEnabled; }
            set { _googleSyncEnabled = value; }
        }

        public List<AgentInfo> Agents
        {
            get { return _Agents ?? (_Agents = GetAgents()); }
        }

        public List<OfficeInfo> Offices
        {
            get { return _Offices ?? (_Offices = GetOffices()); }
        }
        public List<AgentInfo> BrokerAgents
        {
            get { return _BrokerAgents ?? (_BrokerAgents = GetBrokerAgents()); }
        }


        private Website _Website;

        public Website Website
        {
            get { return _Website; }
        }
        private string _AppUserName { get; set; }
        public string AppUserName {
            get {
                return _AppUserName;
            }
        }
       
       
        private string _FirstName { get; set; }
        public string FirstName
        {
            get
            {
                return _FirstName;
            }
        }
        private string _LastName { get; set; }
        public string LastName
        {
            get
            {
                return _LastName;
            }
        }

        private string _Token { get; set; }

        public string Token
        {
            get { return _Token; }
        }

        private int _IdPermissionGroup { get; set; }
        public int IdPermissionGroup
        {
            get { return _IdPermissionGroup; }
        }

        private string _RestrictedViews { get; set; }

        public List<string> RestrictedViews
        {
            get { return String.IsNullOrEmpty(_RestrictedViews) ? new List<string>() : _RestrictedViews.Split(',').ToList(); }
        }

        public string IdUser { get; set; }
        public  string Name
        {
            get { return !_EneRecord.ContainsKey("Agent1Name") ? "" : Convert.ToString(_EneRecord["Agent1Name"]); }
        }

        public  string Phone
        {
            get { return !_EneRecord.ContainsKey("AgentPhonePrimary") ? "" : Convert.ToString(_EneRecord["AgentPhonePrimary"]); }
        }
        public  string OfficePhone
        {
            get { return !_EneRecord.ContainsKey("AgentPhoneOffice") ? "" : Convert.ToString(_EneRecord["AgentPhoneOffice"]); }
        }

        private int _idAppUser = -1;

        public int IdAppUser
        {
            get { return _idAppUser; }
        }
        private int _idAccount = -1;

        public int IdAccount
        {
            //get { return !_EneRecord.ContainsKey("IdAccount") ? -1 : Convert.ToInt32(_EneRecord["IdAccount"]); }
            get { return _idAccount; }
        }


      
        private int _idAccountGroup = -1;

        public int IdAccountGroup
        {
            //get { return !_EneRecord.ContainsKey("IdAccountGroup") ? -1 : Convert.ToInt32(_EneRecord["IdAccountGroup"]); }
            get { return _idAccountGroup; }
        }

        public string PhotoUrl
        {
            get
            {
                return !_EneRecord.ContainsKey("Agent1Photo")
                           ? "http://npgimages.gabriels.net/CRM/emails/profile.png"
                           : Convert.ToString(_EneRecord["Agent1Photo"]);
            }
        }

        
        public string AgentDecodeSpokenLanguages
        {
            get
            {
                return !_EneRecord.ContainsKey("AgentDecodeSpokenLanguages")
                           ? ""
                           : Convert.ToString(_EneRecord["AgentDecodeSpokenLanguages"]);
            }
        }
        private string _ProfileImageUrl { get; set; }

        public string ProfileImageUrl
        {
            get
            {
                return _ProfileImageUrl;
            }
            set { _ProfileImageUrl = value; }
        }

        private Dictionary<string, object> _renderContext = new Dictionary<string, object>();

        public List<AgentInfo> GetTeamAgentsByTeamId(int IdTeam)
        {
            return TeamController.GetTeamAgentsByTeamId(IdTeam);
        }

        public string DisplayTeams
        {
            get { return _Teams.Count > 0 ? String.Join(",", _Teams.Select(T => T.Name).ToArray()) : ""; }
        }

        public List<Team> Teams
        {
            get { return _Teams; }
        }

        public Dictionary<string, object> RenderContext
        {
            get { return _renderContext; }
        }

        private RecordType _RecordType = RecordType.Undefined;
        public RecordType RecordType
        {
            get { return _RecordType; }
        }

        public string Email { get; set; }
        public string FacebookUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedInUrl { get; set; }
        public string RealtorProfileUrl { get; set; }
        
        public string InstagramUrl { get; set; }
        public string ContactEmail { get; set; }
        public string ContactMobile { get; set; }
        public string ContactWebsite { get; set; }

        public string LoginUserEndecaId { get; set; }
        public string LeadRoutingEnabled { get; set; }
        public string HeaderLogo { get; set; }
        public string IdNotificationPreference { get; set; }

        
        #endregion

        #region Constructor

        protected LoginUserBase(int IdAppUser, 
                                string AppUsrName, 
                                string AppUsrFirstName,
                                string AppUsrLastName,
                                int IdAccountGroup,
                                string IdUser,
                                int IdAccount,
                                string UserEmail,
                                string Token,
                                int IdPermissionGroup,
                                string RestrictedViews,
                                string UserFacebookUrl,
                                string UserTwitterUrl,
                                string UserLinkedInUrl,
                                string UserRealtorProfileUrl,
                                string UserLeadRoutingEnabled,
                                Website Website,
                                RecordType RecordType,
                                string Configuration = null,
                                bool GoogleSyncEnabled = false,
                                string TemplateHeaderLogo = "",
                                string IdNotificationPreference = "1",
                                string UserContactEmail = null,
                                string UserContactMobile = null,
                                string UserContactWebsite = null,
                                string UserInstagramUrl = null)
        {
            _Website = Website;
            _idAccount = IdAccount;
            _idAccountGroup = IdAccountGroup;
            _idAppUser = IdAppUser;
            _EneRecord = new Dictionary<string, string>();
            _IdPermissionGroup = IdPermissionGroup;
            _RestrictedViews = RestrictedViews;
            _RecordType = RecordType;
            _AppUserName = AppUsrName;
            _FirstName = AppUsrFirstName;           
            _LastName = AppUsrLastName;
            
            switch (RecordType)
            {
                case RecordType.Virtual:
                    {
                        SqlParameter[] parameters = new SqlParameter[]
                                                        {
                                                            new SqlParameter("@IdAccount", IdAccount),
                                                            new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                        };

                        try
                        {
                            DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_GetVirtualAccount", parameters, "record");
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                _EneRecord.Add("BrokerName", ds.Tables[0].Rows[0]["BrokerName"].ToString());
                                _EneRecord.Add("Agent1Name", ds.Tables[0].Rows[0]["BrokerName"].ToString());
                                _EneRecord.Add("Agent1Phone2", ds.Tables[0].Rows[0]["Agent1Phone2"].ToString());
                                _EneRecord.Add("BrokerPhonePrimary", ds.Tables[0].Rows[0]["BrokerPhonePrimary"].ToString());
                                _EneRecord.Add("AddrCountry", ds.Tables[0].Rows[0]["AddrCountry"].ToString());
                                _EneRecord.Add("IdAccountGroup", ds.Tables[0].Rows[0]["IdAccountGroup"].ToString());
                                _EneRecord.Add("Agent1Photo", ds.Tables[0].Rows[0]["Agent1Photo"].ToString());                               
                                _ProfileImageUrl = ds.Tables[0].Rows[0]["ProfileImageUrl"].ToString();
                            }
                        }
                        catch (Exception ex)
                        {
                            //log the error
                        }

                        this.IdUser = String.Format("{0}-{1}", IdUser, "virtual");
                        break;
                    }
                case RecordType.Agent:
                case RecordType.Broker:    
                    {
                        if(RecordType==RecordType.Broker)
                        {
                            LoginUserEndecaId = String.Format("{0}-b-{1}", this.Website.IdWebsite, IdUser);
                            this.IdUser = String.Format("{0}-{1}", IdUser, "admin");
                        }else
                        {
                            this.IdUser = IdUser;
                        }

                        DataSet ds = DbHelperSQL.RunProcedure("usp_Utility_GetAgentByAuthenticationToken", new SqlParameter[]
                                                    {
                                                        new SqlParameter("@AuthenticationToken", Token)
                                                    }, "record");

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            DataRow row = ds.Tables[0].Rows[0];
                            _EneRecord.Add("Agent1Name", row["AgentName"].ToString());
                            _EneRecord.Add("Agent1Email", row["AgentEmail"].ToString());
                            _EneRecord.Add("Agent1Photo", row["AgentPhoto"].ToString());
                            _EneRecord.Add("AgentProfile", row["AgentProfile"].ToString());
                            _EneRecord.Add("AgentPhonePrimary", row["AgentPhonePrimary"].ToString());
                            _EneRecord.Add("AgentPhoneOffice", row["AgentPhoneOffice"].ToString());
                            _EneRecord.Add("AgentPhoneMobile", row["AgentPhoneMobile"].ToString());
                            _EneRecord.Add("RealtorProfileUrl", row["RealtorProfileUrl"].ToString());
                            _EneRecord.Add("AgentDecodeSpokenLanguages", (row.Table.Columns.Contains("AgentDecodeSpokenLanguages")? row["AgentDecodeSpokenLanguages"].ToString():""));
                            _ProfileImageUrl = row["ProfileImageUrl"].ToString();
                            
                        }

                        break;
                    }
               default:
                    break;
            }

            if (_EneRecord.Count > 0)
            {
                _Token = Token; 

            }else
            {
                //the issue with usp_Utility_GetAgentByAuthenticationToken or usp_CRM_GetVirtualAccount ...
                ExceptionLogger.LogException(
                   new CRMException(String.Format("LoginUserBase initialization no record returned for LoginUserEndecaId[{0}], WebsiteId [{1}], CRM UserId [{2}], Token [{3}] ", LoginUserEndecaId, this.Website.IdWebsite, IdUser, this.Token)));

            }

            Email = UserEmail;            
            FacebookUrl = UserFacebookUrl;
            TwitterUrl = UserTwitterUrl;
            LinkedInUrl = UserLinkedInUrl;
            RealtorProfileUrl = UserRealtorProfileUrl;
            ContactEmail = UserContactEmail;
            ContactMobile = UserContactMobile;
            ContactWebsite = UserContactWebsite;
            InstagramUrl = UserInstagramUrl;
            this.IdNotificationPreference = IdNotificationPreference;
            _Configuration = new Configuration(Configuration, Website, IdAccountGroup, IdAccount);
            
            HeaderLogo = TemplateHeaderLogo;
            _googleSyncEnabled = GoogleSyncEnabled;
            _renderContext = GetRenderContext();
            _Teams = GetAgentTeams();
            _propertyWebsiteURL = GetPropertyWebsiteURL();
          


        }

        #endregion

        #region Virtual Members - Must be overriden in inherited class
        public virtual UserType UserType { get; set; }

        public  virtual QueueDripEmailPending GetQueueDripEmailPending(int id) {
            throw new NotImplementedException();
        }
        protected virtual List<AgentInfo> GetAgents()
        {
            throw new NotImplementedException();
        }
        public virtual List<AgentInfo> GetActiveAgents()
        {
            throw new NotImplementedException();
        }

        public  virtual bool RemoveContactsTag(string Tag)
        {
            throw new NotImplementedException();            
        }

        protected virtual List<AgentInfo> GetBrokerAgents()
        {
            throw new NotImplementedException();
        }
        public virtual AgentBlog GetAgentBlog(int Id)
        {
            throw new NotImplementedException();
        }

        public bool AppendAgentBlogLog(string IdAgent, string WebsiteUrl, string Username, string Password)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@AgentBlogUrl", WebsiteUrl),
                                                new SqlParameter("@Username", Username),
                                                new SqlParameter("@Password", Password)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_AppendAgentBlogLog", parameters, out rowsAffected);
                return (rowsAffected > 0);
               
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM AppendAgentBlogLog  {0},{1},{2},{3} Error ", IdAgent, WebsiteUrl, Username, Password), ex));

            }
            return false;
        }

        //, 
        //                                                                                                    


        List<ListingAgent> ILoginUser.GetContactListingAgentInfo(string ListingIdAgents, int IdAccountListing = 0)
        {
            List<ListingAgent> agents = new List<ListingAgent>();
            List<ListingAgent> contactListingAgents = new List<ListingAgent>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccountListing)
                                            };
            try
            {
                DataSet agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
                if (agentslist != null)
                {
                    agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new ListingAgent(record, false));
                }

                List<string> arrIds = ListingIdAgents.Contains("^") ? ListingIdAgents.Split('^').ToList() : new List<string>{ListingIdAgents};
                arrIds = arrIds.Select(A => A.Split(new string[] { "-a-" }, StringSplitOptions.None)[1]).ToList();
                foreach (string id in arrIds)
                {
                    var info = agents.FirstOrDefault(C => (C.AgentId.ToString() == id));
                    if (info != null)
                    {
                        contactListingAgents.Add(info);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetDBAgents  {0} - {1} Error ", IdAccount, ListingIdAgents), ex));

            }
            return contactListingAgents;
        }
        List<ListingAgent>  ILoginUser.GetContactListingAgentInfo(string[] ListingsIdAgents)
        {
            List<ListingAgent> agents = new List<ListingAgent>();
            List<ListingAgent> contactListingAgents = new List<ListingAgent>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", String.Join(",", ListingsIdAgents))
                                            };
            try
            {
                DataSet agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
                if (agentslist != null)
                {
                    agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new ListingAgent(record, false));
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetDBAgents  {0} - {1} Error ", IdAccount, String.Join(",", ListingsIdAgents)), ex));

            }
            return agents;
        }


        public virtual List<AgentInfo> GetRegisteredAgents()
        {
            throw new NotImplementedException();
        }
        public virtual Lead GetLead(int IdLead)
        {
            throw new NotImplementedException();
        }
        //public virtual ProcessActionResult GetLeads(int Mode = 1, string IdLeads = null, string IdAgent=null)
        //{
        //    throw new NotImplementedException();
        //}
        public virtual List<Lead> GetLeads(int Mode = 1, string IdLeads = null, string IdAgent = null)
        {
            throw new NotImplementedException();
        }
        public virtual FilteredTableSearchResult GetContacts(string IdContacts = null, string IdAgent = null, int? IdContactGroup = null, string Tag = null, int RecordsFrom = 0, int? RecordsTo = null, string SearchTerm = null, string OrderBy = "name", bool OrderAscending = true)
        {
            throw new NotImplementedException();
        }
        public virtual List<MyPortfolioUser> GetPortfolioUsers()
        {
            throw new NotSupportedException();
        }
        public virtual Notification GetLeadRoutingList()
        {
            throw new NotImplementedException();
        }

        public virtual string GetAgentCMSWebsiteUrl()
        {
            throw new NotImplementedException();
            
        }

        #endregion

        #region HelperMethods

        private Dictionary<string, object>  GetRenderContext()
        {
            Dictionary<string, object> renderContext = new Dictionary<string, object>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@AuthenticationToken", this.Token)
                                           };

            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_Utility_GetAgentByAuthenticationToken", parameters, "record");


                if (result != null && result.Tables.Count > 0)
                {
                    renderContext = (result.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>().ToDictionary<DataColumn, string, object>(Column => Column.ColumnName, Column => result.Tables[0].Rows[0][Column.ColumnName]));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Get render context for logged in user {0} [athentication token {1}] Error ", IdUser, this.Token), ex));

            }
            return renderContext;


        }
        private string GetPropertyWebsiteURL()
        {
            string url = "";

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccountGroup", this.IdAccountGroup),
                                                new SqlParameter("@IdAccount", this.IdAccount)
                                           };

            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_Configuration_PropertyWebsite", parameters, "record");


                if (result != null && result.Tables[0] != null)
                {
                    url = Convert.ToString(result.Tables[0].Rows[0]["GeneratePropertyWebsiteAPI"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetPropertyWebsiteURL for logged in user {0} Error ", IdUser), ex));

            }
            return url;
        }
        #endregion

        #region Methods
        /*public FormConfig GetFormConfiguration(int IdFormType) {

            return FormController.GetFormConfiguration(IdFormType, this.IdAccount, this.IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
        }*/
        public string GetTaskPropertyWebsiteDomain(int IdTask)
        {
            return ProjectTaskController.GetTaskPropertyWebsiteDomain(IdTask, IdAppUser);
        }
        public KeyValuePair<string, string> PunchoutToPortalAndGetRedirectUrl(string useragent, string artworkUrl, string returnUrl, string idDocument, string supplierPartID, string buerSessionId)
        {
            return MyMarketingMattersController.PunchoutToPortalAndGetRedirectUrl(useragent, artworkUrl, returnUrl, idDocument, supplierPartID, buerSessionId,
                                                                                                            this.Email,
                                                                                                            this.FirstName,
                                                                                                            this.LastName,
                                                                                                            this.IdAppUser,
                                                                                                            this.IdAccount,
                                                                                                            this.IdAccountGroup,
                                                                                                            (this.UserType == UserType.Agent ? "Agent" : "Admin"));
        }

        public List<KeyValuePair<int, string>> GetAllAssistants() {
            return ProjectTaskController.GetAllAssistants(this.IdAppUser);
        }
        public List<SmsTemplate> GetSmsTemplates() {
            //add later procedure call pass idaccount... 
            return new List<SmsTemplate>();
        }
        public MarketingRequest GetListingMarketingRequest(string IdListing)
        {
            return ListingController.GetListingMarketingRequest(IdListing);
        }
        public List<FormConfig> GetFormConfigurations() {
            return FormController.GetFormConfigurations(this.IdAccount, this.IdAccountGroup);
        }
        public bool DeleteRsvpEvent(int IdRsvpEvent)
        {
            return CalendarController.DeleteRsvpEvent(IdRsvpEvent);
        }
        public bool DeleteListingNote(int IdNote)
        {
            return ListingController.DeleteListingNote(IdNote, Token);
        }
        public List<QuickSearchResult> GetQuickSearchResult(string Term)
        {
            return ContactController.GetQuickSearchResult(Token, Term);
        }
        public string GetPageContent(int idPage)
        {
            /*SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdPage", Id),
                                                new SqlParameter("@AuthenticationToken", Token)
                                           };
            AgentBlog ab = new AgentBlog(-1);
            try
            {
                DataSet pagecontent = DbHelperSQL.RunProcedure("PROCEDURE", parameters, "content");
                if (pagecontent != null && pagecontent.Tables.Count > 0 && pagecontent.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToString(pagecontent.Tables[0].Rows[0]["PageContent"]);
                }
                else
                {
                    return "";
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetPageContent  {0} Error ", idPage), ex));

            }*/
            return "<h1>Marketing Guide</h1>";
        }
        public bool TagContacts(string IdContacts, string Tag)
        {
            return ContactController.TagContacts(this.Token, IdContacts, Tag);
        }

        public Dictionary<string, object> GetContactContext(string IdContact)
        {
            return ContactController.GetContactContext(this.UserType == UserType.Agent ? IdUser : null, IdAccount, IdAccountGroup, IdContact);
        }

        //TODO: AE_Project_Notes ..REMOVE IT 

        public List<int> AddProjectTasks(List<ProjectTask> tasks) {
            return ProjectTaskController.AddProjectTasks(tasks, this.IdAppUser, this.Website.IdWebsite);
        }
        public int AddPMPRequestTask(int PackageId, int Assignee, string IdListing, string Address, string Notes, string ExtraOptions, string SelectedImages, string CustomUrl, int ColistingAgent, int BrochurePrice)
        {
            return ProjectTaskController.PMP_AddPackageRequest(IdListing, Address, Notes, this.IdAppUser, PackageId, Assignee, ExtraOptions, SelectedImages, CustomUrl, BrochurePrice, ColistingAgent);
        }
        public bool GetListingHasPackageRequest(string IdListing) {
            return ProjectTaskController.PMP_GetListingHasPackageRequest(IdListing, this.IdAppUser);
        }
        public int CreateALaCarteRequest(string IdListing, string Address,  int Assignee, string Services)
        {
            return ProjectTaskController.PMP_CreateALaCarteRequest(IdListing, Address, this.IdAppUser, Assignee, Services);
        }
        
        public List<PMPExtraOption> GetPackageExtraOptions() {
            return ProjectTaskController.PMP_ExtraOptions(IdAppUser);
        }

        public List<PMPackage> GetPMPackages() {
            return ProjectTaskController.PMP_GetPackages(IdAppUser);
        }

        public ProjectTask GetProjectTaskDetail(int IdTask) {
            return ProjectTaskController.GetProjectTaskDetail(IdTask, this.IdAppUser);
        }

        public List<ProjectSubmission> GetProjectSubmissions(int IdTask) {
            return ProjectTaskController.GetProjectSubmissions(IdTask, this.IdAppUser);
        }

        public List<TaskTransition> GetTaskTransitions(int IdTask, string View = "full") {
            return ProjectTaskController.GetTaskTransitions (IdTask, this.IdAppUser, View);
        }
        public List<KeyValuePair<int, string>> GetProjectStatus(string IdTaskType = null) {
            return ProjectTaskController.GetProjectStatus(this.IdAppUser, IdTaskType);
        }
        public List<KeyValuePair<int, string>> GetPMPProjectStatus()
        {
            return ProjectTaskController.PMP_GetProjectStatus(this.IdAppUser);
        }
        public List<AEProject> GetAEProjectConfig() {

            List<AEProject> config = new List<AEProject>();
            SqlParameter[] parameters = new SqlParameter[]{};
            try
            {
                DataSet configurationData = DbHelperSQL.RunProcedure("usp_Configuration_KuperSIR_AEProject", parameters, "agents");
                if (configurationData != null && configurationData.Tables.Count >0 && configurationData.Tables[0].Rows.Count>0)
                {
                    config.AddRange(from DataRow record in configurationData.Tables[0].Rows select new AEProject(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("usp_Configuration_KuperSIR_AEProject  {0} Error ", ex));

            }
            return config;          
        }

        public List<AETaskType> GetAETaskType()
        {
            //should we move it to AETaskController?
            List<AETaskType> types = new List<AETaskType>();
            SqlParameter[] parameters = new SqlParameter[] { };
            try
            {
                DataSet configurationData = DbHelperSQL.RunProcedure("usp_Configuration_KuperSIR_AEProject", parameters, "aetasktype");
                if (configurationData != null && configurationData.Tables.Count > 0 && configurationData.Tables[0].Rows.Count > 0)
                {
                    types.AddRange(from DataRow record in configurationData.Tables[0].Rows select new AETaskType(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("usp_Configuration_KuperSIR_AEProject  {0} Error ", ex));

            }
            return types;
        }

        public bool TransitionTask(int IdTask, int IdTransition, int? IdAssistant = null) {
            return ProjectTaskController.TransitionTask(this.IdAppUser, IdTask, IdTransition, IdAssistant);
        }

        public bool ForwardLead(int IdLead, string Email)
        {
           return LeadController.ForwardLead(IdLead, Email, this.Token);
        }

        public List<RsvpEvent> GetRsvpEvents()
        {
            return CalendarController.GetRsvpEvents(IdAppUser, this.IdAccountGroup, this.IdAccount, this.UserType==UserType.Agent?IdUser:null);
        }
        public  bool AcknowledgeRsvpEvent(int IdRsvpEvent)
        {
            return CalendarController.AcknowledgeRsvpEvent(IdAppUser, IdAccountGroup, IdAccount, UserType == UserType.Agent?IdUser:null, IdRsvpEvent);
        }

        public RsvpEvent GetRsvpEventById(int IdRsvpEvent)
        {
            return CalendarController.GetRsvpEventById(IdRsvpEvent, this.Token);
        }


        protected AgentBlog GetAgentBlogById(int Id)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", Id)
                                            };
            AgentBlog ab = new AgentBlog(-1);
            try
            {
                DataSet agentBlog = DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_GetAgentBlogByIdAppUser", parameters, "blog");
                if (agentBlog != null && agentBlog.Tables.Count > 0 && agentBlog.Tables[0].Rows.Count > 0)
                {
                    ab =  new AgentBlog(agentBlog.Tables[0].Rows[0]);
                }else
                {
                     ab = new AgentBlog(-10);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetAgentBlog  {0} Error ", Id), ex));

            }
            return ab;
        }

        public virtual LeadRouting GetLeadRouting()
        {
            LeadRouting lRouting = LeadController.GetLeadRouting(IdAccount, IdAccountGroup);
            return lRouting;
        }
        public List<FloorDuty> GetFloorDutySchedule(string StartDate = null, string EndDate = null)
        {
            return LeadController.GetFloorDutySchedule(IdAccount, IdAccountGroup, StartDate, EndDate);
        }
        public List<Team> GetAgentTeams()
        {
            return TeamController.GetAgentTeams(IdAccountGroup, IdAccount, UserType == UserType.Agent ? IdUser : null);
        }
        public List<KeyValuePair<int, string>> GetLeadRoutingType()
        {
            return LeadController.GetLeadRoutingType(IdAccountGroup, IdAccount);
        }
        public List<ServiceProvider> GetServiceProviders(int? IdServiceProviderCategory = null)
        {
            return ServiceProviderController.GetServiceProviders(IdAccount, IdAccountGroup, IdServiceProviderCategory);
        }
        public List<ServiceProviderReview> GetServiceProviderReviews(int IdServiceProvider)
        {
            return ServiceProviderController.GetServiceProviderReviews(IdServiceProvider);
        }
        public List<KeyValuePair<int, string>> GetServiceProviderCategories()
         {
             return ServiceProviderController.GetServiceProviderCategories(IdAccount, IdAccountGroup);
         }
        protected string GetCMSWebsiteUrl() {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@AuthenticationToken", this.Token) };
            try
            {
                DataSet website = DbHelperSQL.RunProcedure("usp_CRM_Kuper_GetAgentWebsite", parameters, "agentwebsite");
                if (website != null && website.Tables.Count > 0 && website.Tables[0].Rows.Count > 0)
                {
                    string websiteURL = Convert.ToString(website.Tables[0].Rows[0]["WebsiteURL"]);
                    string _secretKey = "ILkaserHLzposyhelAAsTLSDTtreiSZxMUyr";
                    string _urlFormat = "{0}/authenticate?idagent={1}-a-{2}&time={3}&passcode={4}";
                    string timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
                    string s = String.Format("{0}-a-{1}|{2}|{3}", this.Website.IdWebsite, IdUser, timestamp, _secretKey);

                    MD5 md5Hasher = MD5.Create();
                    // Convert the input string to a byte array and compute the hash.
                    byte[] hashBytes = md5Hasher.ComputeHash(Encoding.Default.GetBytes(s));
                    // Create a new Stringbuilder to collect the bytes
                    // and create a string.
                    StringBuilder sBuilder = new StringBuilder();
                    // Loop through each byte of the hashed data 
                    // and format each one as a hexadecimal string.
                    foreach (byte b in hashBytes)
                    {
                        sBuilder.Append(b.ToString("x2"));
                    }
                    // Return the hexadecimal string.
                    string hash = sBuilder.ToString();
                    return String.Format(_urlFormat, websiteURL, this.Website.IdWebsite, IdUser, timestamp, hash);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetAgentCMSWebsiteUrl  {0} Error ", Token), ex));

            }
            return null;
        }
        protected QueueDripEmailPending GetQueueDripEmail(int Id)
        {
            
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdCampaign", Id)
                                           };

            try
            {
                DataSet dripEmail = DbHelperSQL.RunProcedure("usp_CRM_GetQueueDripEmailPending", parameters, "DripEmail");
                if (dripEmail != null && dripEmail.Tables.Count > 0 && dripEmail.Tables[0].Rows.Count > 0)
                {
                    return new QueueDripEmailPending(dripEmail.Tables[0].Rows[0]);
    }

}
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving GetQueueDrip IdDripEmail {0} Error ", Id.ToString()), ex));
            }
            return null;
            }
        protected List<OfficeInfo> GetOffices()
        {
            
            List<OfficeInfo> offices = new List<OfficeInfo>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdWebsite", this.Website.IdWebsite)
                                            };
            try
            {
                DataSet officeslist = DbHelperSQL.RunProcedure("usp_CRM_GetClientOffice", parameters, "offices");
                if (officeslist != null)
                {
                    offices.AddRange(from DataRow record in officeslist.Tables[0].Rows select new OfficeInfo(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetOffices  {0} Error ", this.Website.IdWebsite), ex));

            }
            
            return offices;

        }
        protected List<AgentInfo> GetDBAgents(string IdAgent = null, bool SetToken = false, int mode = 10)
        {
            ExceptionLogger.LogException(new CRMException("start getting agents "));
            List<AgentInfo> agents = new List<AgentInfo>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@Mode", mode)
                                            };
            try
            {
                DataSet agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
                if (agentslist != null)
                {
                    agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new AgentInfo(record, SetToken));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetDBAgents  {0} Error ", IdAccount), ex));

            }
            ExceptionLogger.LogException(new CRMException("end getting agents "));
            return agents;

        }
        public List<Dictionary<string, object>> GetDBAgentsAllFields()
        {
            List<Dictionary<string, object>> agents = new List<Dictionary<string, object>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", this.UserType==UserType.Broker ? null : this.IdUser),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
                if (agentslist != null)
                {
                    DataTable dt = agentslist.Tables[0];
                    List<string> columns = dt.Columns.Cast<DataColumn>()
                                  .Select(X => X.ColumnName)
                                  .ToList();

                    agents.AddRange(from DataRow record in dt.Rows select columns.ToDictionary(C => C, C => record[C]));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetDBAgentsAllFields  {0} Error ", IdAccount), ex));

            }
            return agents;

        }
        public bool PushLeadSMSMessage(int IdLead, string Body, string ToPhoneNumber)
        {
            //should we check the office and insert IdAgents coma- separated ? or should we add logic in utility?
            bool status = MessageCenterController.PushLeadSMSMessageQueue(this.IdAccountGroup, this.IdAccount, ToPhoneNumber, Body, IdLead, this.IdAppUser);
            return status;

        }
        public bool PushMessage(string IdAgents, string Body, int MessageVia)
        {
            //should we check the office and insert IdAgents coma- separated ? or should we add logic in utility?

            if (MessageVia == 30)
            {
                bool status = MessageCenterController.PushMessageQueue(this.Token, IdAgents, Body, 10);
                status = MessageCenterController.PushMessageQueue(this.Token, IdAgents, Body, 20);
                return status;
            }
            else
            {
                return MessageCenterController.PushMessageQueue(this.Token, IdAgents, Body, MessageVia);
            }
            
        }

        public List<MessageQueueItem> GetAllMessageQueueItem(int FilterMonthLimit = 2)
        {
            return MessageCenterController.GetAllMessageQueueItem(IdAccount, IdAccountGroup, FilterMonthLimit);
        }

        public bool EnhanceListing(string IdListing, string IpAddress,  ActionParams Parameters)
        {
            return ListingController.EnhanceListing(IpAddress,IdAccountGroup,IdAccount,IdListing, Parameters);
        }

        public List<TypeMultimedia> GetListingMultimedia(string IdListing)
        {
            return ListingController.GetListingMultimedia(IdListing, this.Website.IdWebsite);
        }

        public List<KeyValuePair<string, string>> GetReferralAgents()
        {
            List<KeyValuePair<string, string>> agents = new List<KeyValuePair<string, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                               
                                            };
            try
            {
                DataSet agentslist = DbHelperSQL.RunProcedure("usp_Custom_Mauritius_GetReferralAgentList", parameters, "referralAgents");
                if (agentslist != null)
                {
                    agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new KeyValuePair<string, string>(Convert.ToString(record["Name"]), Convert.ToString(record["IdContact"])));
                }

               
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("CRM GetReferralAgents  {0} Error ", ex));

            }
            return agents;
        }

        public List<ListingDocument> GetListingDocuments(string Idlisting)
        {
            return ListingDocumentController.GetListingDocuments(Idlisting);
        }

        public List<PrintOrder> GetPrintOrders()
        {
            return PrintController.GetPrintOrders(IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
        }

        public List<KeyValuePair<int, string>> GetPropertyWebsiteThemes()
        {
            List<KeyValuePair<int, string>> themes = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdWebsite", this.Website.IdWebsite)
                                           };
            try
            {
                DataSet dsThemes = DbHelperSQL.RunProcedure("usp_Listing_GetPropertyWebsiteTheme", parameters, "themes");
                if (dsThemes != null  && dsThemes.Tables.Count > 0 && dsThemes.Tables[0].Rows.Count > 0)
                {

                    themes.AddRange(from DataRow record in dsThemes.Tables[0].Rows
                                    select new KeyValuePair<int, string>(Convert.ToInt32(record["IdPropertyWebsiteTheme"]),
                                                              Convert.ToString(record["ThemeName"].ToString())));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetPropertyWebsiteThemes  Error IdWebsit {0} ", this.Website.IdWebsite), ex));

            }

            return themes;
        }

        public DripMarketingWorkflow GetDripMarketingWorkflowById(int IDDripMarketingWorkflow)
        {
            return CampaignController.GetDripMarketingWorkflowById(IDDripMarketingWorkflow, this.Token);
        }


        #region "Not used"
        //protected List<AgentInfo> GetAgentsByBrokerEndecaId(string BrokerEndecaId)
        //{

        //    List<AgentInfo> agents = new List<AgentInfo>();
        //    if (this.Exists())
        //    {
        //        List<string> eneProperties = new List<string>
        //                                         {
        //                                             //"AdvertiserListingURL", -- Not available on 172.20.55.38:10980
        //                                             "AdvertiserName",
        //                                             "Agent1Email",
        //                                             "Agent1Email2",
        //                                             "Agent1Name",
        //                                             "Agent1Phone1",
        //                                             "Agent1Phone2",
        //                                             "Agent1Photo",
        //                                             "AgentActiveListingsCount",
        //                                             "IdAccount",
        //                                             "IdAccountGroup",
        //                                             "IdAgentForeignKey",
        //                                             "IdBroker",
        //                                             "IdClient",
        //                                             "IdListing"
        //                                         };

        //        //TODO:ClientId
        //        IEnumerable<Dictionary<string, string>> eneResult =
        //            Configuration.GetBool("enableSingleAccount") ?
        //            EndecaUtility.GetWebsiteAgents(this.Website.IdWebsite, eneProperties) :
        //            EndecaUtility.GetBrokerAgents(Website.IdWebsite, BrokerEndecaId, eneProperties);

        //        foreach (Dictionary<string, string> record in eneResult)
        //        {
        //            try
        //            {
        //                string idAgent = Convert.ToString(record["IdListing"]);
        //                if (!String.IsNullOrEmpty(idAgent))
        //                {
        //                    string[] parts = idAgent.Split('-');
        //                    idAgent = (parts.Length > 3) ? String.Format("{0}-{1}", parts[2], parts[3]) : idAgent;
        //                }
        //                string emailkey = "Agent1Email";
        //                if (!record.ContainsKey(emailkey))
        //                {
        //                    emailkey = "Agent1Email2";
        //                }
        //                //agents.Add(new KeyValuePair<string, string>(idAgent, Convert.ToString(record["Agent1Name"])));
        //                agents.Add(new AgentInfo
        //                {
        //                    AgentName = Convert.ToString(record["Agent1Name"]),
        //                    Email = Convert.ToString(record[emailkey]),
        //                    AgentId = idAgent
        //                });
        //            }
        //            catch (Exception ex)
        //            {
        //                ExceptionLogger.LogException(new CRMException("GetAgents " + LeadManagementHelper.Serialize(record), ex));
        //            }

        //        }
        //        agents = agents.OrderBy(A => A.AgentName).ToList();
        //    }
        //    return agents;

        //}
        #endregion

        public Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters()
        {
            Dictionary<string, List<KeyValuePair<string, string>>> filters =
                EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);
            
            return filters;
        }
        public List<KeyValuePair<string, string>> GetConfigurationServiceUrls()
        {
            List<KeyValuePair<string, string>> urls = new List<KeyValuePair<string, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                           };
            try
            {
                DataSet serviceurls = DbHelperSQL.RunProcedure("usp_Configuration_ServiceUrl", parameters, "ServiceUrls");
                if (serviceurls != null)
                {
                    DataRow record = serviceurls.Tables[0].Rows[0];
                    urls.Add(new KeyValuePair<string, string>("FileServiceUrl",
                                                              record["FileServiceUrl"].ToString()));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetConfigurationServiceUrls  Error {0} {1} ", IdAccount, IdAccountGroup), ex));

            }

            return urls;
        }
        public Instructions GetInstructions(string IdListing)
        {
            return ListingController.GetInstructions(IdListing);
        }
        public int AddMassEmailCampaign(string CampaignName, int IdEmailTemplate, string PreviewEmailHTML = null, string PreviewEmailSubject = null)
        {
            return CampaignController.AddMassEmailCampaign(IdAppUser,IdAccount, IdAccountGroup, IdEmailTemplate, CampaignName, PreviewEmailHTML, PreviewEmailSubject, IdUser );
        }
        public List<WidgetConfig> GetWidgetsConfigurations(string Type = null)
        {
            return ReportController.GetWidgetsConfigurations(IdAccount, IdAccountGroup,
                                                             UserType == UserType.Broker ? null : IdUser, Type);
        }
        public List<KeyValuePair<string, int>> GetWidgetData(ActionParams Parameters)
        {
            return ReportController.GetWidgetData(Parameters, IdAppUser, IdAccount, IdAccountGroup, UserType == UserType.Broker?null:IdUser);
        }
        public List<KeyValuePair<string, int>> GetCustomerDocumentTypes()
        {
            List<KeyValuePair<string, int>> types = new List<KeyValuePair<string, int>>();
            SqlParameter[] parameters = new SqlParameter[]{};
            try
            {
                DataSet typeList = DbHelperSQL.RunProcedure("usp_GTS_GetCustomerDocumentType", parameters, "types");
                if (typeList != null)
                {
                    types.AddRange(from DataRow record in typeList.Tables[0].Rows select new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt16(record["IdDocumentType"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GTS Get Customer Document Type  {0} Error ", IdAccount), ex));

            }
            return types;
        }
        public PropertyWebsite GetPropertyWebsite(string IdListing)
        {
            return ListingController.GetPropertyWebsite(IdListing);
        }

       
        public int CreatePropertyWebsite(string IdListing, int? IdTemplate)
        {
            return ListingController.CreatePropertyWebsite(IdListing, IdTemplate);
        }
        public bool UpdatePropertyWebsite(int IdPropertyWebsite, int ProcessStatus, string ResponseLog = null, string WebsiteUrl = null, string DomainName = null, string UserName = null, string Password = null)
        {
            return ListingController.UpdatePropertyWebsite(IdPropertyWebsite, ProcessStatus, ResponseLog, WebsiteUrl, DomainName, UserName, Password);
        }

        //public bool UpdatePropertyWebsite(int IdPropertyWebsite, int ProcessStatus, string ResponseLog = null, string WebsiteUrl = null, string UserName = null, string Password = null)
        //{
        //    return ListingController.UpdatePropertyWebsite(IdPropertyWebsite, ProcessStatus, ResponseLog, WebsiteUrl, UserName, Password);
        //}

        public List<KeyValuePair<string, int>> GetDealStatus()
        {
           return  DealController.GetAllDealStatus(IdAccountGroup, IdAccount);
        }

        public List<KeyValuePair<string, string>> GetLeadFlag()
        {
            return LeadController.GetLeadFlag(IdAccountGroup, IdAccount);
        }

        public ListingImpressionsReportData GetListingImpressions(string IdListing, int Mode)
        {
            return ListingController.GetListingImpressions(this.IdAccountGroup, this.IdAccount, IdListing, Mode);
        }

        public List<KeyValuePair<string, int>> GetContactTags()
        {
            return ContactController.GetContactTags(IdAccount, IdAccountGroup, UserType == UserType.Broker?null:IdUser);
        }

        public List<CustomWidgetConfig> GetCustomWidgets()
        {
            //ask Brian - double check if not agent?
            return UserType == UserType.Agent ? null : CustomWidgetController.GetCustomWidgetConfigurations(IdAccount, IdAccountGroup);
        }

        public CustomWidgetConfig GetCustomWidgetByIdWidgetTemplate(int IdCustomWidget)
        {
            return CustomWidgetController.GetCustomWidgetByIdWidgetTemplate(IdCustomWidget, IdAccount, IdAccountGroup);
        }
        public CampaignReciepientGroups GetMassEmailReciepientGroups(int IdCampaign)
        {
            return CampaignController.GetMassEmailReciepientGroups(IdCampaign);
        }

        

        public SsoCredentials GetSSOLoginCredentials(SSOProvider SsoProvider)
        {
            if (SsoProvider == SSOProvider.CloudCMA)
                return new SsoCredentials(this.Email);

            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@AuthenticationToken", this.Token),
                                                            new SqlParameter("@IdSSOProvider", (int)SsoProvider)};
            try
            {
                DataSet loginData = DbHelperSQL.RunProcedure("usp_Utility_GetSSOMetaDataByAuthenticationToken", parameters, "ssologincredentials");
                if (loginData != null && loginData.Tables.Count > 0 && loginData.Tables[0].Rows.Count > 0)
                {
                    return new SsoCredentials(loginData.Tables[0].Rows[0], SsoProvider);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetToolkitCmaLoginCredentials  {0} Error ", Token), ex));

            }
            return new SsoCredentials();
        }

        public List<RecommendedListing> GetRecommendedListings(string RecommendedLeadToken)
        {
            return ListingController.GetRecommendedListings(RecommendedLeadToken, this.Website);
        }

        public List<AppUserInfo> GetAppUsers()
        {
            List<AppUserInfo> users = new List<AppUserInfo>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet userslist = DbHelperSQL.RunProcedure("usp_Admin_GetUsers", parameters, "agents");
                if (userslist != null)
                {
                    users.AddRange(from DataRow record in userslist.Tables[0].Rows select new AppUserInfo(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM usp_Admin_GetUsers  {0} Error ", IdAccount), ex));

            }
            return users;
        }

        public List<KeyValuePair<int, string>> GetPermissionGroupsLookup()
        {
            List<KeyValuePair<int, string>> groups = new List<KeyValuePair<int, string>>();
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                           {
                                              new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                           };
                DataSet grouplist = DbHelperSQL.RunProcedure("usp_Admin_GetUserPermissionGroups", parameters, "agents");
                if (grouplist != null)
                {
                    groups.AddRange(from DataRow record in grouplist.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdPermissionGroup"]), Convert.ToString(record["GroupName"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("CRM usp_Admin_GetUserPermissionGroups Error ", ex));

            }
            return groups;
        }

        public bool DeleteLeadRecordAssociation(int IdLeadRecordAssociation) {
            return LeadController.DeleteLeadRecordAssociation(IdLeadRecordAssociation, this.Token);
        }
        public string GetTempAuthenticationToken(int IdAppUser)
        {
           
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@AuthenticationToken", Token)
                                            };
            try
            {
                DataSet token = DbHelperSQL.RunProcedure("usp_Admin_GetTempAuthenticationToken", parameters, "token");
                if (token != null && token.Tables.Count > 0 && token.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToString(token.Tables[0].Rows[0]["TempAuthenticationToken"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetTempAuthenticationToken  {0} Error ", IdAppUser), ex));

            }
            return null;
        }

        public List<MassEmailCampaign> GetMassEmails()
        {
            return CampaignController.GetMassEmailCampaign(IdAccountGroup, IdAccount, this.UserType == UserType.Broker? null : this.IdUser);
        }
        public List<DripMarketingCampaign> GetDripMarketingCampaigns()
        {
            return CampaignController.GetDripMarketingCampaigns(IdAccountGroup, IdAccount, this.UserType == UserType.Broker? null : this.IdUser);
        }
        public List<CampaignStats> GetMassEmailUserStatusDetail(int IdCampaign)
        {
            return CampaignController.GetMassEmailUserStatusDetail(IdCampaign, Token);
        }
        public KeyValuePair<Int64, List<Listing>> GetOpenHouseListings()
        {
            return ListingController.GetOpenHouseListings(Website, IdAccount, IdAccountGroup);
        }
        public List<Contact> GetShowingAgents()
        {
            return ContactController.GetShowingAgents(IdAccount, IdAccountGroup);
        }
        public CustomerInfo GetCustomerInfo(int IdLead)
        {
            return LeadController.GetCustomerInfo(IdLead);
        }
        public LeadReferralInfo GetLeadReferralInfo(int IdReferall)
        {
            return LeadController.GetLeadReferralInfo(IdReferall, IdAppUser);
        }
        public bool DeleteLeadReferral(int IdReferall)
        {
            return LeadController.DeleteLeadReferral(IdReferall, IdAppUser);
        }        
        public FilteredTableSearchResult GetLeadReferrals(int ReferralType, DateTime? start = null, DateTime? end = null, string service = null,  int RecordsFrom = 0, int? RecordsTo = null, string SearchTerm = null, string OrderBy = "Date", bool OrderAscending = true)
        {
            return LeadController.GetLeadReferrals(ReferralType, IdAppUser, start, end, service, RecordsFrom, RecordsTo, SearchTerm, OrderBy, OrderAscending);
        }
        public List<Showing> GetAllShowings()
        {
            return ListingController.GetAllShowings(this.IdAccount, this.IdAccountGroup, (this.UserType==UserType.Agent)? IdUser:null);
        }
        public List<Showing> GetShowings(string IdListing)
        {
            return ListingController.GetShowings(IdListing);
        }
        public List<UploadedFile> GetFiles(int IdFileType, string Tag = null)
        {
            return FileController.GetFiles(IdFileType, Tag, this.IdAccount, this.IdAccountGroup, this.UserType == UserType.Agent  ? IdUser : null);
        }
        public List<String> GetFileTag(int IdFileType)
        {
            return FileController.GetFileTag(IdFileType, this.IdAccount, this.IdAccountGroup, this.UserType == UserType.Agent ? IdUser : null);
        }
        public List<ReportConfig> GetReports()
        {
            return ReportController.GetReports(this.Token);
        }
        public ReportConfig GetReportConfigById(int IdReport)
        {
            return ReportController.GetReportConfigById(IdReport);
        }
        public List<UploadedProtectedFile> GetProtectedFiles(string IdSource, int IdFileType)
        {
            return FileController.GetProtectedFiles(this.Token , IdSource, IdFileType);
        }
        //public List<CSVAgentInfo> GetFitleredAgents(string Filters)
        //{
        //    return ListingController.GetFitleredAgents(Website, Filters);
        //}
        public List<CalendarEvent> GetCalendarEvents(string IdListing = null)
        {
            return CalendarController.GetEvents(IdAppUser, IdAccountGroup, IdAccount, (UserType == UserType.Agent) ? IdUser : null, IdListing);
        }

        public List<RecurringEvent> GetRecurringEvents()
        {
            return CalendarController.GetRecurringEvents(IdAccountGroup, IdAccount, (UserType == UserType.Agent) ? IdUser : null);
        }
        public RecurringEvent GetRecurringEventById(int IdRecurringEvent)
        {
            return CalendarController.GetRecurringEventById(IdRecurringEvent, this.Token);
        }


        public List<FollowUpLead> GetFollowUpLeads()
        {
            return LeadController.GetFollowUpLeads(IdAccountGroup, IdAccount,
                                                   (UserType == UserType.Agent) ? IdUser : null);
        }

      
        public List<AODAssistantAvailability> AODAssistantAvailabilityCalendar() {
            return ProjectTaskController.AODAssistantAvailabilityCalendar(this.IdAppUser);
        }
        
        public List<AODAssistant> GetAvalableAssistants(List<AODTaskRequest> taskRequests) {
           
            return ProjectTaskController.GetAvailableAssistants(taskRequests,this.IdAppUser);
        }
        public List<AODTaskType> GetAODTaskType() {
            return ProjectTaskController.GetAODTaskType(this.Token);
        }

        public List<AppUserInfo> GetAEProjectUsers()
        {
            return ProjectTaskController.GetAEAppUsers(this.IdAccount, this.IdAccountGroup);
        }
        public List<AODAssistantAvailability> GetAssistantAvailabilityCalendarAdminView() {
            return ProjectTaskController.GetAssistantAvailabilityCalendarAdminView(this.IdAppUser);
        }

        public List<ProjectTask> GetProjectTasks(string IdTaskType = null, string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false) {
            return ProjectTaskController.GetProjectTasks(this.IdAppUser, IdTaskType, IdListing, Status, ExcludeClosedTasks);
        }

        public List<ProjectTask> GetPMPTasks(string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false)
        {
            return ProjectTaskController.GetPMPTasks(this.IdAppUser, IdListing, Status, ExcludeClosedTasks);
        }
        public List<PMPDesigner> PMPGetDesigners()
        {
            return ProjectTaskController.PMPGetDesigners(this.IdAppUser);
        }
		public int PMPGetDesignerAvailabilityStatus()
		{
			return ProjectTaskController.PMPGetDesignerAvailabilityStatus(this.IdAppUser);
		}
		public int PMPSetDesignerAvailabilityStatus(int IdAvailabilityStatus)
		{
			return ProjectTaskController.PMPSetDesignerAvailabilityStatus(this.IdAppUser, IdAvailabilityStatus);
		}
		public List<PMPService> PMPGetServices()
        {
            return ProjectTaskController.PMPGetServices(this.IdAppUser);
        }
        public List<PMPAvaialability> PMPGetAvailabilityStatuses()
        {
            return ProjectTaskController.PMPGetAvailabilityStatuses(this.IdAppUser);
        }

        public string DeleteProjectTask(int IdTask)
        {
            return ProjectTaskController.DeleteProjectTask(this.IdAppUser, IdTask);
        }
        

        public List<Template> GetTemplates(int IdType = 20)
        {
            return TemplateController.GetTemplates(this.IdAccount, this.IdAccountGroup, IdType, this.UserType == UserType.Agent? this.IdUser:null);
        }
        public List<KeyValuePair<string, int>> GetEmailTemplateGroups()
        {
            return TemplateController.GetEmailTemplateGroups(IdAccount, IdAccountGroup, this.UserType == UserType.Agent ? this.IdUser : null);
        }
        public Template GetTemplate(int ID)
        {
            return TemplateController.GetTemplate(ID, Token);
        }
        public KeyValuePair<Int64, List<Listing>> GetOfflineListings()
        {
            return ListingController.GetOfflineListings(this.Website, UsePriceLocal: Configuration.GetBool("enableLocalCurrency"));
        }

        public KeyValuePair<Int64, List<Listing>> GetFilteredListings(ActionParams Parameters, 
           ListingFilterType filterType = ListingFilterType.All, 
           Pipeline Pipeline = Pipeline.ActiveListings)
        {
            bool usePriceLocal = Configuration.GetBool("enableLocalCurrency");
            if (filterType == ListingFilterType.AgentListings)
            {
                return ListingController.GetFilteredListings(this.IdAccount, 
                    this.IdAccountGroup, 
                    this.Website, 
                    Parameters,
                    UserType == UserType.Agent ? IdUser : null, 
                    (UserType == UserType.Broker),
                    IncludeRecentSales: false,
                    UsePriceLocal: usePriceLocal, 
                    Pipeline: Pipeline);
            }
            if (filterType == ListingFilterType.AgentSoldListings)
            {
                return ListingController.GetFilteredListings(this.IdAccount,
                    this.IdAccountGroup,
                    this.Website,
                    Parameters,
                    UserType == UserType.Agent ? IdUser : null,
                    (UserType == UserType.Broker),
                    IncludeRecentSales: true,
                    UsePriceLocal: usePriceLocal,
                    Pipeline: Pipeline);
            }
            if (filterType == ListingFilterType.CompanyListings)
            {
                return ListingController.GetFilteredListings(this.IdAccount, this.IdAccountGroup, this.Website, Parameters, null, true, UsePriceLocal: usePriceLocal, Pipeline: Pipeline);
            }

            return ListingController.GetFilteredListings(this.IdAccount, this.IdAccountGroup, this.Website, Parameters, UsePriceLocal: usePriceLocal, Pipeline: Pipeline);
          
        }

        public KeyValuePair<Int64, List<Listing>> GetExpiredListings(ActionParams Parameters)
        {
            string addressDisplay = Parameters.GetString("addressDisplay");
            List<Listing> listings = new List<Listing>();
            if (String.IsNullOrEmpty(addressDisplay) && !this.Configuration.GetBool("enableExpiredListingsOnLoad"))
            {
                return new KeyValuePair<Int64, List<Listing>>( 0, listings );
            }
            string IdOffice = null;
            string IdAgent = null;
            int loadedDaysAgo = 7;
            if(Parameters.Exists("loadedDaysAgo") && Parameters.GetInt("loadedDaysAgo") >= 0)
            {
                loadedDaysAgo = Parameters.GetInt("loadedDaysAgo");
            }
            if (Parameters.Exists("showExclusive") && Parameters.GetBool("showExclusive"))
            {
              
                if (this.UserType == UserType.Agent) {
                    IdAgent = this.IdUser;
                    IdOffice = this.IdAccount.ToString();
                } else {
                    //broker or virtual
                    IdOffice = this.IdAccount == 0 ? String.Join(",", this.Offices.Select(O => O.IdAccount).ToArray()) : this.IdAccount.ToString();
                    IdAgent = null;
                }
                
            }            
           
            return ListingController.GetExpiredListings(this.Website, addressDisplay, IdOffice, IdAgent, loadedDaysAgo, UsePriceLocal: Configuration.GetBool("enableLocalCurrency"));            
        }
        public List<Listing> GetPocketListings()
        {
           return ListingController.GetPocketListings(IdAccountGroup, IdAccount);
        }
        
        public int ConvertPortfolioUserToLead(int IdUser)
        {
            return LeadController.ConvertPortfolioUserToLead(IdUser, Website, IdAccount, IdAccountGroup);
        }
        public List<KeyValuePair<string, int>> GetLatestLeadCount(int Mode, string IdAgent = null)
        {
            string id = (IdAgent ?? ((UserType == UserType.Agent) ? IdUser : null));
            return LeadController.GetLatestLeadCount(IdAccount, IdAccountGroup, Mode, id);
        }
        public List<KeyValuePair<string, int>> GetLatestActivityCount(int Mode, int IdActivityType, string IdAgent = null)
        {
            string id = (IdAgent ?? ((UserType == UserType.Agent) ? IdUser : null));
            return LeadController.GetLatestActivityCount(IdAccount, IdAccountGroup, Mode, IdActivityType, id);
        }
        public List<ActivitySummary> GetAgentActivitySummary(int TimeUnit, string IdTeam, int IdLeadStatus)
        {
            return LeadController.GetAgentActivitySummary(IdAccountGroup, IdAccount,(UserType==UserType.Broker)?null:IdUser, TimeUnit, IdTeam, IdLeadStatus);
        }
        public List<KeyValuePair<string, int>> GetLeadStatusCount(string IdAgent = null)
        {
            string id = (IdAgent ?? ((UserType == UserType.Agent) ? IdUser : null));
            return LeadController.GetLeadStatusCount(IdAccountGroup, IdAccount, id);
        }

        public List<KeyValuePair<string, int>> GetTagCount()
        {
            return ContactController.GetContactTagsCount(IdAccount, IdAccountGroup, UserType==UserType.Broker ? null:IdUser);
        }

        public List<KeyValuePair<string, int>> GetLeadStatus()
        {
            return LeadController.GetLeadStatus(IdAccountGroup, IdAccount);
        }
        public List<KeyValuePair<string, int>> GetLeadType()
        {
            return LeadController.GetLeadType(IdAccountGroup, IdAccount);
        }
        public List<KeyValuePair<string, int>> GetActivityType()
        {
            List<ActivityType> allActivities = LeadController.GetAllActivityType(IdAccountGroup, IdAccount, UserType == UserType.Broker ? null : IdUser);
            return
                allActivities.Where(A => A.AllowLogActivity).Select(
                    A => new KeyValuePair<string, int>(A.Description, A.Type)).ToList();
        }
        public List<ActivityType> GetAllActivityType(int? IdTeam = null)
        {
            return LeadController.GetAllActivityType(IdAccountGroup, IdAccount, UserType == UserType.Broker ? null : IdUser, IdTeam);

        }
        public List<KeyValuePair<string, int>> GetCustomerAllStatus()
        {
           return LeadController.GetCustomerAllStatus();
        }
        public List<GTSCustomerLaunchStatus> GetCustomerStatusById(int IdLead)
        {
            return LeadController.GetCustomerStatusById(IdLead);
        }
        public List<Deal> GetDeals()
        {
            return DealController.GetDeals(IdAccount, IdAccountGroup, (this.UserType == UserType.Agent ? IdUser : null), this.Website);
        }
       
        public Deal GetDeal(int IdDeal)
        {
            return DealController.GetDeal(IdDeal, this.Website, Token);
        }
        public ProcessActionResult GetLatestLeadMessage(int RecordCount)
        {
            return LeadController.GetLatestLeadMessage(IdAccountGroup, Website, IdAccount, RecordCount, (UserType == UserType.Agent) ? IdUser : null);

        }
        public Listing GetExpiredListing(string IdListing)
        {
            return ListingController.GetExpiredListing(IdListing, this._Website, UsePriceLocal: this.Configuration.GetBool("enableLocalCurrency"));

        }
        public Listing GetListing(string IdListing)
        {
            
                return ListingController.GetListing(IdListing, this._Website, UsePriceLocal:this.Configuration.GetBool("enableLocalCurrency"));
            
            
        }
        public Listing GetOfflineListing(string IdListing)
        {
            return ListingController.GetOfflineListing(IdListing, this._Website, UsePriceLocal: this.Configuration.GetBool("enableLocalCurrency"));
        }
        public Listing GetListingByIdMLS(string IdMLS, Pipeline PipelineInfo = Pipeline.ActiveListings)
        {
            return ListingController.GetListingByIdMLS(IdMLS, this._Website, PipelineInfo);
        }
        public Listing GetPocketListing(int IdListing)
        {
            
           return ListingController.GetPocketListing(IdListing, Token);
        }
        public List<Listing> GetListingsByIds(string Ids)
        {
            return ListingController.GetListingsByIds(Ids, this._Website);
        }

       

        public List<WorkflowTask> GetDripMarketingWorkflowTasks(int IdDripMarketingWorkflow)
        {
            return CampaignController.GetDripMarketingWorkflowTasks(IdDripMarketingWorkflow);
        }

        public List<ListingSearchCampaign> GetListingSearches()
        {
            return CampaignController.GetListingSearches(IdAccount, IdAccountGroup, (UserType == UserType.Agent) ? IdUser : null);
        }
        //public Campaign GetCampaign(int ID)
        //{
        //    Campaign campaign = CampaignController.GetCampaignById(ID, Token);
        //    return campaign; 
        //}
        public ListingSearchCampaign GetListingSearch(int ID)
        {
            ListingSearchCampaign lSearch = CampaignController.GetListingSearchById(ID, Token);
            return lSearch;
        }
        public List<DripMarketingWorkflow> GetDripMarketingWorkflows(int IdCampaignType = (int)CampaignType.DripMarketing)
        {
            return CampaignController.GetDripMarketingWorkflows(IdCampaignType, IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
        }
        public List<EventTemplateAssociation> GetEventTemplateAssociations()
        {
            return TemplateController.GetEventTemplateAssociations(IdAccount, IdAccountGroup);
        }
       public Contact GetContact(int IdContact)
        {
            return ContactController.GetContact(IdContact, Token, Configuration.GetBool("allowAgentAccessBrokerContacts") ? "Y" : "N");
        }
        public ServiceProvider GetServiceProvider(int IdServiceProvider)
        {
            return ServiceProviderController.GetServiceProvider(IdServiceProvider, Token);
        }
        public List<string> GetPredefinedTagValues()
        {
            return ContactController.GetPredefinedTagValues(this.IdAccount, this.IdAccountGroup);
        }
        public List<ContactGroup> GetContactGroups()
            {
                return ContactController.GetContactGroups(this.UserType, this.IdUser, this.IdAccount, this.IdAccountGroup);
            }
        public LogMPSEmail GetMPSEmailById(int IdEmail)
        {
            return LeadController.GetMPSEmailById(IdEmail);
        }
        public List<Theme> GetThemes(string Section)
        {
            return TemplateController.GetThemes(IdAccount, IdAccountGroup, Section);
        }
        #endregion

        #region ProcessAction
        public ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters)
        {
            try
            {
                bool status = false;
                string message = "";

                CampaignType type = CampaignType.ListingSearch;
                try
                {
                    type = (CampaignType)Parameters.GetInt("campaigntype");
                }
                catch (Exception ex)
                {
                    //let type be listingsearch
                }

                switch (Action)
                {


                    #region AppendAEProjectLog
                    case PageAction.AppendAEProjectLog:

                        bool appended = AEProjectController.AppendAEProjectLog(IdAppUser,Parameters.GetInt("IdAEProject"),
                                                                                Parameters.GetString("Description"),
                                                                                Parameters.GetInt("TimeSpent"),
                                                                                Parameters.GetString("InteractionVia"),
                                                                                Parameters.GetInt("ProjectValue"),
                                                                                Parameters.GetString("ProjectFiles"),
                                                                                Parameters.GetString("ProjectUrls"),
                                                                                Parameters.GetString("Category"),
                                                                                Parameters.GetString("IdAgents"),
                                                                                Parameters.GetString("IdListing"),
                                                                                Parameters.GetInt("Rating"),
                                                                                Parameters.GetString("Comments"),
                                                                                Parameters.Exists("IsCharged")?"Y":"N",
                                                                                Parameters.Exists("ShowOnListingReport") ? "Y" : "N");
                        return new ProcessActionResult
                        {
                            Status = appended,
                            Message = (appended) ? "AE Project Log Success" : "Error logging AE Project"
                        };
                    #endregion
                    #region Create RsvpEvent
                    case PageAction.CreateRsvpEvent :
                        int idRsvpEvent = CalendarController.AddRsvpEvent(IdAccountGroup,
                                                                                IdAccount,
                                                                                Parameters.GetString("Name"),
                                                                                Parameters.GetString("Description"),
                                                                                Parameters.GetString("startdate"),
                                                                                Parameters.GetString("enddate"),
                                                                                (Parameters.Exists("isallday")
                                                                                     ? (Parameters.GetString("isallday") ==
                                                                                        "Y"
                                                                                            ? 'Y'
                                                                                            : 'N')
                                                                                     : 'N'),
                                                                                !Parameters.Exists("ParticipantLimit")
                                                                                    ? 0
                                                                                    : Parameters.GetInt("ParticipantLimit"));
                            if (idRsvpEvent > 0)
                            {
                                status = true;
                            }

                            return new ProcessActionResult
                                       {
                                           Status = status,
                                           Message = (status) ? "New RSVP Event is added" : "Error creating RSVP Event",
                                           Data = new {idRsvpEvent = idRsvpEvent}
                                       };
                    #endregion
                    #region Update RsvpEvent
                        case PageAction.UpdateRsvpEvent:
                        status = CalendarController.UpdateRsvpEvent(
                                                                Parameters.GetInt("idRsvpEvent"),
                                                                Parameters.GetString("name"),
                                                                Parameters.GetString("description"),
                                                                Parameters.GetString("startdate"),
                                                                Parameters.GetString("enddate"),
                                                                (Parameters.Exists("isallday")
                                                                     ? (Parameters.GetString("isallday") == "Y"
                                                                            ? "Y"
                                                                            : "N")
                                                                     : null),
                                                               Parameters.GetInt("ParticipantLimit"), 
                                                               Parameters.GetString("Active"));

                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status) ? "Success updating RSVP event" : "Error updating RSVP event"
                                   };

                  
                    #endregion

                    #region Case CreateTeam
                    case PageAction.CreateTeam:
                        //int IdAccountGroup, int IdAccount, string Name, string Description, string IdAgentList
                        int idTeam = TeamController.CreateTeam(this.IdAccountGroup,
                                                              this.IdAccount,
                                                              Parameters.GetString("Name"),
                                                              Parameters.GetString("Description"),
                                                              Parameters.GetString("IdAgentList"), 
                                                              Parameters.GetString("IdAgentTeamLeaderList"));
                        if (idTeam == -1)
                        {
                            return new ProcessActionResult
                            {
                                Data = null,
                                Status = false
                            };

                        }
                        else
                        {
                            return new ProcessActionResult
                            {
                                Data = new { idTeam = idTeam },
                                Status = true
                            };
                        }
                        

                    #endregion  
                    #region Case UpdateTeam
                    case PageAction.UpdateTeam:
                        status = TeamController.UpdateAgentTeam(Parameters.GetInt("IdTeam"), 
                                                              Parameters.GetString("Name"),
                                                              Parameters.GetString("Description"),
                                                              Parameters.GetString("IdAgentList"),
                                                              Parameters.GetString("IdAgentTeamLeaderList"),
                                                              Parameters.GetString("Active"));
                        return new ProcessActionResult
                        {
                            Data = null,
                            Status = status,
                            Message = status?"Error Updating Team":"Success Updating Team"
                        };


                    #endregion 
                    #region Case DeleteTeam
                    case PageAction.DeleteTeam:
                        status = TeamController.DeleteTeam(Parameters.GetInt("IdTeam"));
                        return new ProcessActionResult
                        {
                            Data = null,
                            Status = status,
                            Message = status ? "Error Deleting Team" : "Success Deleting Team"
                        };


                    #endregion

                    #region Case AddServiceProvider
                    case PageAction.AddServiceProvider:
                        string strerror = "";
                        KeyValuePair<int, string> kvpStatus = ServiceProviderController.AddServiceProvider(Parameters.GetInt("IdServiceProviderCategory"),
                                                              this.IdAccount,
                                                              this.IdAccountGroup,
                                                              Parameters.GetString("Name"),
                                                              Parameters.GetString("Email"),
                                                              Parameters.GetString("Phone"),
                                                              Parameters.GetString("Company"),
                                                              Parameters.GetString("ExtraInfo"),
                                                              Parameters.GetString("Tag"));
                        if(kvpStatus.Key > -1)
                        {
                            status = true;
                            strerror = "";

                        }else
                        {
                            status = false;
                            strerror = kvpStatus.Value;
                        }
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = strerror
                                   };

                    #endregion
                    #region Case ReviewServiceProvider
                    case PageAction.ReviewServiceProvider:
                        status = ServiceProviderController.ReviewServiceProvider(
                            Parameters.GetInt("IdServiceProvider"), 
                            IdUser, 
                            Parameters.GetInt("Rating"),
                            Parameters.GetString("Comments"));
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = status?"":"Error Reviewing Service Provider"
                        };

                    #endregion
                    #region Case UpdateServiceProvider
                    case PageAction.UpdateServiceProvider:
                        status = ServiceProviderController.UpdateServiceProvider(this.IdAppUser,Parameters.GetInt("IdServiceProvider"),Parameters.GetInt("IdServiceProviderCategory"),
                                                              Parameters.GetString("Name"),
                                                              Parameters.GetString("Email"),
                                                              Parameters.GetString("Phone"),
                                                              Parameters.GetString("Company"),
                                                              Parameters.GetString("ExtraInfo"),
                                                              Parameters.GetString("Tag"));

                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Success Updating Service Provider" : "Error Updating Service Provider",
                                       Data = new { serviceProvider = (status) ? GetServiceProvider(Parameters.GetInt("IdServiceProvider")) : null }
                                   };

                    #endregion
                    #region Case DeleteServiceProvider
                    case PageAction.DeleteServiceProvider:
                        status = ServiceProviderController.DeleteServiceProvider(Parameters.GetInt("IdServiceProvider"));
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "Success Deleting Service Provider" : "Error Deleting Service Provider"                            
                        };

                    #endregion

                    #region Case AddPocketListing

                    case PageAction.AddPocketListing:
                        int idListing = ListingController.AddPocketListing(Parameters.GetString("listinginfo"),
                                                                           IdAccountGroup, IdAccount,
                                                                           UserType == UserType.Broker ? null : IdUser);
                        status = idListing != -1;
                       
                        return new ProcessActionResult
                        {
                            Status = status,
                            Data = idListing,
                            Message =
                                (status) ? "" : "Error Adding Pocket Listing"
                        };

                    #endregion
                    #region Case UpdatePocketListing

                    case PageAction.UpdatePocketListing:
                        status = ListingController.UpdatePocketListing(Parameters.GetInt("idlisting"), this.Token , Parameters.GetString("listinginfo"), Parameters.GetString("active"));;
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "" : "Error Updating Pocket Listing"
                        };

                    #endregion

                    #region Case UpdateCampaign - Name, Frequency, Status, Filters

                    case PageAction.UpdateLeadCampaign:
                        status = CampaignController.UpdateLeadCampaign(Parameters.GetInt("idcampaign"),
                                                                       Parameters.GetInt("idlead"),
                                                                       type,
                                                                       Parameters.GetString("name"),
                                                                       Convert.ToInt32(Parameters.GetString("frequency")));
                        //ListingSearchCampaign campaign = GetListingSearch(Parameters.GetInt("idcampaign");
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status)
                                               ? "Campaign  has been updated successfully"
                                               : "Error Updating Campaign "
                                   };

                    case PageAction.UpdateCampaignName:

                        status = CampaignController.UpdateCampaignName(Parameters.GetInt("pk"), type,
                                                                       Parameters.GetString("value"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status)
                                               ? "Campaign name has been updated successfully"
                                               : "Error Updating Campaign Name",
                                       Data = new {id = Parameters.GetInt("pk")}
                                   };
                    case PageAction.CreateDripMarketingWorkflow:
                        int iddripmarketingworkflow =
                            CampaignController.CreateDripMarketingWorkflow(Parameters.GetString("Name"),
                                                                           Parameters.GetString("Description"),
                                                                           Parameters.GetIntOrNull(
                                                                               "IdDripMarketingWorkflow"), IdAccount,
                                                                           IdAccountGroup,
                                                                           UserType == UserType.Agent ? IdUser : null,
                                                                           FixedDate:(Parameters.Exists("FixedDate")? Parameters.GetString("FixedDate") : "N"));
                        bool success = (iddripmarketingworkflow > 0);

                        return new ProcessActionResult { Status = success, Data = new { id = iddripmarketingworkflow }, Message = success ? "Success Creating Drip Workflow" : "Error Creating Drip Workflow" };
                    case PageAction.UpdateDripMarketingWorkflow:
                       bool updateDripWorkflowStatus = 
                            CampaignController.UpdateDripMarketingWorkflow(Parameters.GetInt("IdDripMarketingWorkflow"),
                                                                           Parameters.GetString("Name"),
                                                                           Parameters.GetString("Description"),                                                                           
                                                                           Token,
                                                                           Parameters.Exists("FixedDate")?(Parameters.GetString("FixedDate")=="Y"?'Y':'N'):'N');

                        return new ProcessActionResult { Status = updateDripWorkflowStatus, Message = updateDripWorkflowStatus ? "Success Updating Drip Workflow" : "Error Updating Drip Workflow" };
                    
                    case PageAction.CreateDripMarketingWorkflowTask:
                       int idDripMarketingWorkflowTask = CampaignController.CreateDripMarketingWorkflowTask(Token, 
                                                                           Parameters.GetInt("IdDripMarketingWorkflow"),
                                                                           Parameters.GetInt("TaskType"),
                                                                           Parameters.Exists("DelayUnit")?Parameters.GetInt("DelayUnit"):-1,
                                                                           Parameters.Exists("DelayValue") ? Parameters.GetInt("DelayValue") : -1,
                                                                           Parameters.GetString("ScheduledDate") ,
                                                                           Parameters.GetString("WorkflowTaskDescription"),
                                                                           Parameters.GetString("Email_Subject"),
                                                                           Parameters.GetString("Email_Body"),
                                                                           Parameters.GetString("CalendarEvent_Title"),
                                                                           Parameters.GetString("CalendarEvent_Description"));

                       return new ProcessActionResult { Status = (idDripMarketingWorkflowTask > 0), Data = new { id = idDripMarketingWorkflowTask }, Message = idDripMarketingWorkflowTask>0 ? "Success Creating Drip Workflow Task" : "Error Creating Drip Workflow Task" };
                    case PageAction.UpdateDripMarketingWorkflowTask:
                       bool statusUpdateTask =  CampaignController.UpdateDripMarketingWorkflowTask(Token,
                                                                           Parameters.GetInt("IdDripMarketingWorkflow"),
                                                                           Parameters.GetInt("IdDripMarketingWorkflowTask"),
                                                                           Parameters.GetInt("TaskType"),
                                                                           Parameters.Exists("DelayUnit") ? Parameters.GetInt("DelayUnit") : -1,
                                                                           Parameters.Exists("DelayValue") ? Parameters.GetInt("DelayValue") : -1,
                                                                           Parameters.GetString("ScheduledDate"),
                                                                           Parameters.GetString("WorkflowTaskDescription"),
                                                                           Parameters.GetString("Email_Subject"),
                                                                           Parameters.GetString("Email_Body"),
                                                                           Parameters.GetString("CalendarEvent_Title"),
                                                                           Parameters.GetString("CalendarEvent_Description"));

                       return new ProcessActionResult { Status = statusUpdateTask, Data = null, Message = statusUpdateTask ? "Success Updating Drip Workflow Task" : "Error Updating Drip Workflow Task" };
                
                    case PageAction.UpdateCampaignFrequency:
                        status = CampaignController.UpdateFrequency(Parameters.GetInt("pk"),
                                                                    Convert.ToInt32(Parameters.GetString("value")));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status)
                                               ? "Campaign frequency has been updated successfully"
                                               : "Error Updating Campaign Frequency"
                                   };

                    case PageAction.UpdateCampaignStatus:

                        status = CampaignController.UpdateCampaignStatus(Parameters.GetInt("idcampaign"), type,
                                                                         Parameters.GetBool("status"),
                                                                         Parameters.Exists("reset") && Parameters.GetBool("reset"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status)
                                               ? "Campaign status has been updated successfully"
                                               : "Error Updating Campaign Status"
                                   };
                        #endregion
                    #region UpdateCampaignFilters
                    case PageAction.UpdateCampaignFilters:

                        Dictionary<string, List<KeyValuePair<string, string>>> searchlookup =
                            EndecaUtility.GetWebsiteFilters(Website.IdWebsite,IdAccount, IdAccountGroup);
                        string searchPropertyTypes = "";
                        string searchLifeStyles = "";
                        string searchChannel = "";
                        string searchIdregion = "";
                        string openHouse = "";
                        string datasource = "";

                        string searchlotacreage = "";
                        string searchparking = "";

                        string searchIdRegionCounty = "";
                        string searchInterface = "";
                        string searchKeyword = "";
                        string searchAddress = "";

                        string searchPriceMax = String.IsNullOrEmpty(Parameters.GetString("pricemax"))
                                                    ? "999000000"
                                                    : Parameters.GetString("pricemax");
                        string searchPriceMin = String.IsNullOrEmpty(Parameters.GetString("pricemin"))
                                                    ? "0"
                                                    : Parameters.GetString("pricemin");
                        string searchBeds = String.IsNullOrEmpty(Parameters.GetString("beds"))
                                                ? ""
                                                : Parameters.GetString("beds");
                        string searchBaths = String.IsNullOrEmpty(Parameters.GetString("baths"))
                                                 ? ""
                                                 : Parameters.GetString("baths");
                        
                        if(!String.IsNullOrEmpty(Parameters.GetString("keyword")))
                        {
                            searchInterface = String.IsNullOrEmpty(Parameters.GetString("si"))
                                                  ? "address"
                                                  : Parameters.GetString("si");
                            if(searchInterface=="address")
                            {
                                searchAddress = Parameters.GetString("keyword");
                            }
                            else if (searchInterface == "keyword")
                            {
                                searchKeyword = Parameters.GetString("keyword");
                            }
                        }
                                                   
                        string searchFilters = String.IsNullOrEmpty(Parameters.GetString("filters"))
                                                   ? "{}"
                                                   : Parameters.GetString("filters");

                        if (!String.IsNullOrEmpty(Parameters.GetString("openhouse")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> openhouse = searchlookup["Open_House"];
                            var kvOpenHouse =
                                openhouse.FirstOrDefault(
                                    Kvp => Kvp.Value.Split('|')[0] == Parameters.GetString("openhouse"));
                            openHouse = (kvOpenHouse.Equals(default(KeyValuePair<string, string>)))
                                            ? ""
                                            : kvOpenHouse.Key;
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("datasourcetype")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> dstype = searchlookup["DataSourceType"];
                            var kvDsType =
                                dstype.FirstOrDefault(
                                    Kvp => Kvp.Value.Split('|')[0] == Parameters.GetString("datasourcetype"));
                            datasource = (kvDsType.Equals(default(KeyValuePair<string, string>))) ? "" : kvDsType.Key;
                        }

                        if (!String.IsNullOrEmpty(Parameters.GetString("lotacreage")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> dsLa = searchlookup["Lot_Acreage"];
                            var kvLotAcreage =
                                dsLa.FirstOrDefault(
                                    kvp => kvp.Value.Split('|')[0] == Parameters.GetString("lotacreage"));
                            searchlotacreage = (kvLotAcreage.Equals(default(KeyValuePair<string, string>))) ? "" : kvLotAcreage.Key;
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("parking")))
                        {
                            //lookup for selected values
                            string[] arrParking = Parameters.GetString("parking").Split(',');
                            List<KeyValuePair<string, string>> parkings = searchlookup["Parking"];
                            searchparking = string.Join(",",
                                                              parkings.Where(
                                                                  kvp => arrParking.Contains(kvp.Value.Split('|')[0])).
                                                                  Select(kvp => kvp.Key).Distinct().ToArray());
                        }

                        if (!String.IsNullOrEmpty(Parameters.GetString("propertytype")))
                        {
                            //lookup for selected values
                            string[] arrTypes = Parameters.GetString("propertytype").Split(',');
                            List<KeyValuePair<string, string>> proptypes = searchlookup["PropertyType"];
                            searchPropertyTypes = string.Join(",",
                                                              proptypes.Where(
                                                                  kvp => arrTypes.Contains(kvp.Value.Split('|')[0])).
                                                                  Select(kvp => kvp.Key).Distinct().ToArray());
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("lifestyle")))
                        {
                            //lookup for selected values
                            string[] arrStyles = Parameters.GetString("lifestyle").Split(',');
                            List<KeyValuePair<string, string>> lifestyles = searchlookup["LifeStyle"];
                            searchLifeStyles = string.Join(",",
                                                           lifestyles.Where(
                                                               Kvp => arrStyles.Contains(Kvp.Value.Split('|')[0])).
                                                               Select(Kvp => Kvp.Key).Distinct().ToArray());
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("channel")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> channels = searchlookup["Channel"];
                            var kvChannel =
                                channels.FirstOrDefault(
                                    Kvp => Kvp.Value.Split('|')[0] == Parameters.GetString("channel"));
                            searchChannel = (kvChannel.Equals(default(KeyValuePair<string, string>)))
                                                ? ""
                                                : kvChannel.Key;
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("location")))
                        {
                            string loc = Parameters.GetString("location");
                            if(loc.Contains(","))
                            {
                                string[] locations = Parameters.GetString("location").Split(',');
                                string[] locs = locations.Select(L => L.Split(':')[1]).ToArray();
                                searchIdregion = String.Join(",", locs);
                            }
                            else
                            {
                                string[] arr = loc.Split(':');
                                searchIdregion = (arr.Length > 1) ? loc.Split(':')[1] : loc;
                            }
                            
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("areas")))
                        {
                            string county = Parameters.GetString("areas");
                            if (county.Contains(","))
                            {
                                string[] counties = Parameters.GetString("areas").Split(',');
                                string[] c = counties.Select(L => L.Split(':')[1]).ToArray();
                                searchIdRegionCounty = String.Join(",", c);
                            }
                            else
                            {
                                searchIdRegionCounty = county.Split(':')[1];
                            }
                        }

                        List<string> searchregions = new List<string> {searchIdregion, searchIdRegionCounty};
                        searchIdregion = String.Join(",", searchregions.Where(S => !string.IsNullOrWhiteSpace(S)).Distinct().ToArray());
                        

                        status = CampaignController.UpdateFilters(Parameters.GetInt("idcampaign"), searchIdregion, searchAddress,
                                                                  searchKeyword, searchPropertyTypes, searchLifeStyles,
                                                                  searchChannel, openHouse, datasource,
                                                                  Convert.ToInt32(searchBeds),
                                                                  Convert.ToInt32(searchBaths), searchPriceMin,
                                                                  searchPriceMax, searchparking, searchlotacreage, searchFilters);

                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status)
                                               ? "Campaign filters have been updated successfully"
                                               : "Error Updating Campaign Filters"
                                   };

                        #endregion
                    #region Case AddLeadCampaign

                    case PageAction.AddLeadCampaign:
                        Dictionary<string, List<KeyValuePair<string, string>>> lookup =
                            EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);

                        string propertyTypes = "";
                        string oHouse = "";
                        string datasourcetype = "";
                        string parking = "";
                        string lotacreage = "";
                        string lifeStyles = "";
                        string channel = "";
                        string idregion = "";
                        string idregioncounty = "";
                        string sInterface = "";
                        string sKeyword = "";
                        string sAddress = "";
                        string priceMax = String.IsNullOrEmpty(Parameters.GetString("pricemax"))
                                              ? ""
                                              : Parameters.GetString("pricemax");
                        string priceMin = String.IsNullOrEmpty(Parameters.GetString("pricemin"))
                                              ? ""
                                              : Parameters.GetString("pricemin");
                        string beds = String.IsNullOrEmpty(Parameters.GetString("beds"))
                                          ? ""
                                          : Parameters.GetString("beds");
                        string baths = String.IsNullOrEmpty(Parameters.GetString("baths"))
                                           ? ""
                                           : Parameters.GetString("baths");
                        string keyword = String.IsNullOrEmpty(Parameters.GetString("keyword"))
                                             ? ""
                                             : Parameters.GetString("keyword");
                        if(!String.IsNullOrEmpty(keyword))
                        {
                            sInterface = String.IsNullOrEmpty(Parameters.GetString("si"))
                                                  ? "address"
                                                  : Parameters.GetString("si");
                            if(sInterface=="address")
                            {
                                sAddress = keyword;
                            }
                            else if (sInterface == "keyword")
                            {
                                sKeyword = keyword;
                            }
                        }
                        string serializedFilters = String.IsNullOrEmpty(Parameters.GetString("filters"))
                                                       ? "{}"
                                                       : Parameters.GetString("filters");


                        if (!String.IsNullOrEmpty(Parameters.GetString("openhouse")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> openhouse = lookup["Open_House"];
                            var kvOpenHouse =
                                openhouse.FirstOrDefault(
                                    Kvp => Kvp.Value.Split('|')[0] == Parameters.GetString("openhouse"));
                            oHouse = (kvOpenHouse.Equals(default(KeyValuePair<string, string>))) ? "" : kvOpenHouse.Key;
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("lotacreage")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> dsLa = lookup["Lot_Acreage"];
                            var kvLotAcreage =
                                dsLa.FirstOrDefault(
                                    kvp => kvp.Value.Split('|')[0] == Parameters.GetString("lotacreage"));
                            lotacreage = (kvLotAcreage.Equals(default(KeyValuePair<string, string>))) ? "" : kvLotAcreage.Key;
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("parking")))
                        {
                            string[] arrParking = Parameters.GetString("parking").Split(',');
                            List<KeyValuePair<string, string>> parkings = lookup["Parking"];
                            parking = string.Join(",",
                                                              parkings.Where(
                                                                  kvp => arrParking.Contains(kvp.Value.Split('|')[0])).
                                                                  Select(kvp => kvp.Key).Distinct().ToArray());
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("datasourcetype")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> dataSource = lookup["DataSourceType"];
                            var kvDataSource =
                                dataSource.FirstOrDefault(
                                    Kvp => Kvp.Value.Split('|')[0] == Parameters.GetString("datasourcetype"));
                            datasourcetype = (kvDataSource.Equals(default(KeyValuePair<string, string>)))
                                                 ? ""
                                                 : kvDataSource.Key;
                        }

                        if (!String.IsNullOrEmpty(Parameters.GetString("propertytype")))
                        {
                            //lookup for selected values
                            string[] arrTypes = Parameters.GetString("propertytype").Split(',');
                            List<KeyValuePair<string, string>> proptypes = lookup["PropertyType"];
                            propertyTypes = string.Join(",",
                                                        proptypes.Where(
                                                            Kvp => arrTypes.Contains(Kvp.Value.Split('|')[0])).Select(
                                                                Kvp => Kvp.Key).Distinct().ToArray());
                        }
                       
                        if (!String.IsNullOrEmpty(Parameters.GetString("lifestyle")))
                        {
                            //lookup for selected values
                            string[] arrStyles = Parameters.GetString("lifestyle").Split(',');
                            List<KeyValuePair<string, string>> lifestyles = lookup["LifeStyle"];
                            lifeStyles = string.Join(",",
                                                     lifestyles.Where(Kvp => arrStyles.Contains(Kvp.Value.Split('|')[0]))
                                                         .Select(Kvp => Kvp.Key).Distinct().ToArray());
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("channel")))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> channels = lookup["Channel"];
                            var kvChannel =
                                channels.FirstOrDefault(
                                    Kvp => Kvp.Value.Split('|')[0] == Parameters.GetString("channel"));
                            channel = (kvChannel.Equals(default(KeyValuePair<string, string>))) ? "" : kvChannel.Key;
                        }
                        
                        if (!String.IsNullOrEmpty(Parameters.GetString("location")))
                        {
                            //idregion = Parameters.GetString("location").Split(':')[1];

                            string loc = Parameters.GetString("location");
                            if (loc.Contains(","))
                            {
                                string[] locations = Parameters.GetString("location").Split(',');
                                string[] locs = locations.Select(L => L.Split(':')[1]).ToArray();
                                idregion = String.Join(",", locs);
                            }
                            else
                            {
                                idregion = loc.Split(':')[1];
                            }
                        }
                        if (!String.IsNullOrEmpty(Parameters.GetString("areas")))
                        {
                            string county = Parameters.GetString("areas");
                            if (county.Contains(","))
                            {
                                string[] counties = Parameters.GetString("areas").Split(',');
                                string[] c = counties.Select(L => L.Split(':')[1]).ToArray();
                                idregioncounty = String.Join(",", c);
                            }
                            else
                            {
                                idregioncounty = county.Split(':')[1];
                            }
                        }

                        List<string> regions = new List<string> {idregion, idregioncounty};
                        idregion = String.Join(",", regions.Where(S => !string.IsNullOrWhiteSpace(S)).Distinct().ToArray());
                        
                        int IdCampaign = CampaignController.AddLeadCompaign(IdAccount, IdAccountGroup,Parameters.GetInt("idlead"), IdUser,
                                                                    Parameters.GetString("name"),
                                                                    Parameters.GetInt("mode"), propertyTypes, lifeStyles,
                                                                    channel, oHouse, datasourcetype,
                                                                    idregion, priceMax, priceMin, beds, baths, sAddress,
                                                                    sKeyword,
                                                                    parking, lotacreage,
                                                                    serializedFilters);
                        status = (IdCampaign > 0);
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status) ? "" : "Error Adding Campaign",
                                           Data = new {IdCampaign = IdCampaign}
                                   };

                        #endregion

                    #region Case UpdateDripMarketingCampaign:
                    case PageAction.UpdateDripMarketingCampaign:
                        status = CampaignController.UpdateDripMarketingCampaign(
                            Parameters.GetInt("IdDripEmail"),
                            Parameters.GetString("Subject"),
                            Parameters.GetString("Body"),
                            Parameters.GetString("ProcessStatus"));
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "" : "Error Updating Campaign"
                        };

                    #endregion

                    #region Case AddDripMarketingCampaignRecipients

                    case PageAction.AddDripMarketingCampaignRecipients:
                        int dtype = (Parameters.Exists("type")
                                        ? Parameters.GetInt("type")
                                        : (int)CampaignType.DripMarketing);
                        string idleads = Parameters.GetString("idleads");
                        if (!String.IsNullOrEmpty(idleads))
                        {
                            string[] leads = idleads.Split(new char[]{','},StringSplitOptions.RemoveEmptyEntries);
                            foreach (string idlead in leads)
                            {
                                status = CampaignController.AddDripMarketingCampaign(IdAppUser, Convert.ToInt32(idlead),
                                                                                     Parameters.GetInt("dripmarketingworkflow"),
                                                                                     IdUser,
                                                                                     Parameters.GetString("StartDate"),
                                                                                     Parameters.GetString("IdListing"),
                                                                                     IdAccount,
                                                                                     IdAccountGroup,
                                                                                     (UserType == UserType.Broker) ? "" : IdUser,
                                                                                     dtype);
                            }

                            return new ProcessActionResult
                                       {
                                           Status = status,
                                           Message =
                                               (status) ? "" : "Error Adding Some of the selected recipients"
                                       };
                        } else
                        {
                            return new ProcessActionResult
                                       {
                                           Status = false,
                                           Message = "Error Adding Recipients"
                                       };
                        }
               
                        

                    #endregion
                    #region Case AddDripMarketingCampaign

                    case PageAction.AddDripMarketingCampaign:
                        int driptype = (Parameters.Exists("type")
                                        ? Parameters.GetInt("type")
                                        : (int) CampaignType.DripMarketing);
                        status = CampaignController.AddDripMarketingCampaign(IdAppUser, Parameters.GetInt("idlead"), 
                                                                             Parameters.GetInt("dripmarketingworkflow"), 
                                                                             IdUser,
                                                                             Parameters.GetString("StartDate"),
                                                                             Parameters.GetString("IdListing"),
                                                                             IdAccount, 
                                                                             IdAccountGroup,
                                                                            (UserType==UserType.Broker)?"":IdUser,
                                                                     driptype);
                        List<DripMarketingCampaign> dripMarketing = null;
                        if(status)
                        {
                            if (driptype == (int)CampaignType.DripMarketing)
                            {
                                dripMarketing = CampaignController.GetDripMarketingCampaignsByIdLead(Parameters.GetInt("idlead"), this.Token);
                            }
                            else if (driptype == (int)CampaignType.ListingDripWorkflow)
                            {
                                dripMarketing =
                                CampaignController.GetDripMarketingCampaignsByIdListing(
                                    Parameters.GetString("IdListing"), this.Token);
                            }
                        }
                        

                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "" : "Error Adding Campaign",
                            Data = new { DripCampaigns = (status) ? dripMarketing : null }
                        };

                    #endregion

                    #region Case UpdateProfile

                        case PageAction.UpdateProfile:
                        DataRow appUser = AuthenticationManager.UpdateAppUser(Email, Parameters.GetString("password"),
                                                                              Parameters.GetString("facebookurl"),
                                                                              Parameters.GetString("twitterurl"),
                                                                              Parameters.GetString("IdNotificationPreference"),
                                                                              Parameters.GetString("linkedinurl"),
                                                                              Parameters.GetString("RealtorProfileUrl"),
                                                                              leadRoutingEnabled: Parameters.GetString("LeadRoutingEnabled"),
                                                                              contactEmail: Parameters.GetString("ContactEmail"),
                                                                              contactMobile: Parameters.GetString("ContactMobile"),
                                                                              contactWebsite: Parameters.GetString("ContactWebsite"),
                                                                              instagramUrl: Parameters.GetString("InstagramUrl"),
                                                                              profileImageUrl: Parameters.GetString("ProfileImageUrl"));
                        if (appUser != null)
                        {
                            status = true;
                            FacebookUrl = Parameters.GetString("facebookurl");
                            TwitterUrl = Parameters.GetString("twitterurl");
                            LinkedInUrl = Parameters.GetString("linkedinurl");
                            RealtorProfileUrl = Parameters.GetString("RealtorProfileUrl");
                            IdNotificationPreference = Parameters.GetString("IdNotificationPreference");
                            ContactEmail = Parameters.GetString("ContactEmail");
                            ContactMobile = Parameters.GetString("ContactMobile");
                            ContactWebsite = Parameters.GetString("ContactWebsite");
                            InstagramUrl = Parameters.GetString("InstagramUrl");
                            LeadRoutingEnabled = Parameters.GetString("LeadRoutingEnabled");
                            _ProfileImageUrl = Convert.ToString(appUser["ProfileImageUrl"]);
                            _renderContext = GetRenderContext();
                        }
                        message = (status) ? "" : "Error Updating Profile";
                        return new ProcessActionResult() {Status = status, Message = message};

                        #endregion

                    #region Case CreateLead - No IdUser is passed for Broker
                        
                        case PageAction.CreateLead:
                        int idLead = LeadController.CreateLead(this.Token, IdAccount, IdAccountGroup, Parameters.GetString("name"),
                                                               Parameters.GetString("email"),
                                                               Parameters.GetString("phone"),
                                                               (UserType == UserType.Agent)
                                                                   ? IdUser
                                                                   : Parameters.GetString("idagent"),
                                                               Parameters.GetString("comments"),
                                                               Parameters.GetInt("leadstatus"),
                                                               Parameters.GetInt("leadtype"),
                                                               UserType==UserType.Agent? null:Parameters.GetString("leadflag"));
                        if (idLead > 0)
                        {
                            status = true;
                        }
                        message = (status) ? "" : "Error Creating Lead";
                        return new ProcessActionResult() {Status = status, Message = message, Data = GetLead(idLead)};

                        #endregion

                    #region Case CreateOpenHouse Lead

                    case PageAction.CreateOpenHouseLead:
                        {

                            int id = LeadController.CreateOpenHouseLead(Website,
                                                                        IdAccount,
                                                                        IdAccountGroup,
                                                                        Parameters.GetString("name"),
                                                                        Parameters.GetString("email"),
                                                                        Parameters.GetString("phone"),
                                                                        Parameters.GetString("idrecord"));

                            if (id > 0)
                            {
                                status = true;
                            }
                            message = (status) ? "" : "Error Creating Lead";
                            //TODO: maybe later we will need the lead object ; for now lets return id only
                            //return new ProcessActionResult() { Status = status, Message = message, Data = GetLead(id) };
                            return new ProcessActionResult() {Status = status, Message = message, Data = id};
                        }

                        #endregion
                    //TODO: Remove - the functionality of ImportLead will be moved to utility
                    #region ImportLead
                    
                    case PageAction.ImportLead:
                        int idImportedLead = LeadController.ImportLead(Parameters.GetString("name"),
                                                                       Parameters.GetString("location"),
                                                                       Parameters.GetString("office"),
                                                                       Parameters.GetString("url"));
                        if (idImportedLead > 0)
                        {
                            status = true;
                        }
                        message = (status) ? "" : "Error Creating Lead";
                        return new ProcessActionResult()
                                   {Status = status, Message = message, Data = GetLead(idImportedLead)};
                       
                         #endregion
                    //TODO: End
                    #region Case Update

                    case PageAction.Update:
                        status = LeadController.UpdateLead(this.Token, Parameters.GetInt("idlead"), Parameters.GetString("name"),
                                                           Parameters.GetString("email"), Parameters.GetString("phone"),
                                                           Parameters.GetString("comments"),
                                                           Parameters.GetInt("leadstatus"),
                                                           Parameters.GetInt("leadtype"),
                                                           UserType == UserType.Broker ? Parameters.GetString("LeadFlag") : null);
                        message = (status) ? "" : "Error Editing Lead";
                        return new ProcessActionResult { Status = status, Message = message, Data = new { lead = GetLead(Parameters.GetInt("idlead")) } };
                        
                        #endregion

                    #region UpdateLeadStatus (Converts GTSLead To Customer, Converts GTSLead to Lost)
                        case PageAction.UpdateLeadStatus:

                        status = LeadController.UpdateLeadStatus(this.Token, Parameters.GetInt("IdLead"),
                                                              Parameters.GetInt("leadstatus"),
                                                              Parameters.GetString("Reason"),
                                                              Parameters.GetString("Competitor"),
                                                              Parameters.GetString("Comments"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Success converting the lead", Data = null };

                        #endregion
                    #region Case ReassignLead - agent is not authorized

                    case PageAction.ReassignLead:
                        if (UserType == UserType.Agent && this.Teams.Count == 0 && !Configuration.GetBool("enableGTS"))
                            return new ProcessActionResult() {Status = false, Message = "ErrorAuthorizingAction"};

                        status = LeadController.ReassignAgentLead(this.IdAppUser, Parameters.GetInt("idlead"),
                                                                  Parameters.GetString("idagent"),                                                                  
                                                                  Parameters.GetString("comments"),
                                                                  String.IsNullOrEmpty(Parameters.GetString("ShouldNotifyAgentByEmail")) ? "Y" : Parameters.GetString("ShouldNotifyAgentByEmail"));
                        return new ProcessActionResult
                                   {Status = status, Message = "", Data = new {lead = GetLead(Parameters.GetInt("idlead"))}};

                        #endregion

                        #region Case AddLeadActivity

                        case PageAction.AddLeadActivity:
                        status = LeadController.AddLeadActivity(this.IdAppUser, Parameters.GetInt("idlead"),
                                                                Parameters.GetInt("activitytype"),
                                                                UserType == UserType.Agent? IdUser : null,
                                                                String.IsNullOrEmpty(Parameters.GetString("comments"))
                                                                    ? ""
                                                                    : Parameters.GetString("comments"),
                                                                Parameters.Exists("idcontact")
                                                                    ? Parameters.GetInt("IdContact")
                                                                    : -1,                                                               
                                                                    Parameters.GetString("idrecord"));

                        message = (!status) ? "Error Adding Lead Activity" : "";
                        return new ProcessActionResult() { Status = status, Message = message, Data = new { lead = GetLead(Parameters.GetInt("idlead")) } };

                        #endregion

                        #region Case Delete Lead

                    case PageAction.DeleteLead:
                        bool markAsSpam = String.IsNullOrEmpty(Parameters.GetString("markAsSpam")) ? false : Parameters.GetString("markAsSpam")=="Yes";
                        status = LeadController.DeleteLead(Parameters.GetInt("idlead") , Parameters.GetInt("idcontact"),markAsSpam );
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Lead has been deleted " + (markAsSpam?" and marked as spam":"")  : "Error deleting lead"
                                   };


                    #endregion

                    #region Case Delete Contacts

                    case PageAction.DeleteLeads:
                        string[] leadstodelete = Parameters.GetString("idleads").Contains(",") ?
                            Parameters.GetString("idleads").Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries) :
                            new string[] { Parameters.GetString("idleads") };
                        bool statusDeleteLeads = true;
                        foreach (string l in leadstodelete)
                        {
                            statusDeleteLeads = LeadController.DeleteLead(Convert.ToInt32(l), 0, false);
                        }
                        return new ProcessActionResult
                        {
                            Status = statusDeleteLeads,
                            Message = (statusDeleteLeads) ? "Leads have been deleted" : "Error deleting some leads"
                        };

                    #endregion
                    #region Case Add LeadReferrals

                    case PageAction.AddLeadReferralSources:
                        status = LeadController.AddLeadReferralSources(this.IdAppUser,                                                                    
                                                                    Parameters.GetString("Sources"));

                        message = status ? "" : "Error Adding Lead Referral Sources";
                        return new ProcessActionResult() { Status = status, Message = message };


                    #endregion
                    #region Case Add LeadReferrals

                    case PageAction.AddLeadReferralInfo:
                        status = LeadController.AddLeadReferralInfo(this.IdAppUser,
                                                                    Parameters.GetInt("IdLead"),
                                                                    Parameters.GetString("Date"),
                                                                    Parameters.GetString("ReferralSource"),
                                                                    Parameters.GetString("ReferralAgent"),
                                                                    Parameters.GetString("ReceivingBroker"),
                                                                    Parameters.GetString("BrokerContact"),
                                                                    Parameters.GetString("PhoneNo"),
                                                                    Parameters.GetString("ClientName"),
                                                                    Parameters.GetString("ClientPhoneNo"),
                                                                    Parameters.GetString("Service"),
                                                                    Parameters.GetString("Address"),
                                                                    Parameters.GetString("Category"),
                                                                    Parameters.GetDecimalOrNull("AgentFee"),
                                                                    Parameters.GetString("FollowUp"),
                                                                    Parameters.GetDecimalOrNull("ReferralDueOut"),
                                                                    Parameters.GetString("Notes"),
                                                                    Parameters.GetString("Status"),
                                                                    Parameters.GetDecimalOrNull("ContractPrice"),
                                                                    Parameters.GetString("ClosingDate"),                                                                    
                                                                    Parameters.GetDecimalOrNull("SalePrice"),
                                                                    Parameters.GetDecimalOrNull("ActionCommission"),
                                                                    Parameters.GetDecimalOrNull("ReferralReceived"),
                                                                    Parameters.GetDecimalOrNull("ReferralPaidOut"),
                                                                    Parameters.GetString("Property"),
                                                                    Parameters.GetDecimalOrNull("PaidToCartus"),
                                                                    Parameters.GetDecimalOrNull("PaidToAgent"),
                                                                    Parameters.GetString("CheckMailed"),
                                                                    Parameters.GetIntOrNull("ReferralType"),
                                                                    Parameters.GetString("IdAgent"),
                                                                    Parameters.GetIntOrNull("Registered"));                        

                        message = status ? "" : "Error Adding Lead Referral Info";                        
                        return new ProcessActionResult() { Status = status, Message = message};


                    #endregion
                    #region Case AddContactGroup

                    case PageAction.AddContactGroup:
                        int idContactGroup = ContactController.AddContactGroup(this.IdAccount, this.IdAccountGroup,
                                                                               Parameters.GetString("Name"),
                                                                               Parameters.GetString("Description"),
                                                                               Parameters.GetString("IsShared"),
                                                                               UserType == UserType.Agent
                                                                                   ? IdUser
                                                                                   : null);
                        status = (idContactGroup > -1);
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Data = new {IdContactGroup = idContactGroup},
                                       Message = (status) ? "New contact group has been created" : "Error creating group"
                                   };

                        #endregion

                        #region Case DeleteContactGroup

                    case PageAction.DeleteContactGroup:
                        if (Parameters.GetInt("IdContactGroup") == 0)
                        {
                            return new ProcessActionResult
                                       {Status = false, Message = "The Default Group cannot be removed"};
                        }
                        status = ContactController.DeleteContactGroup(Parameters.GetInt("IdContactGroup"), IdAccount,
                                                                      IdAccountGroup,
                                                                      UserType == UserType.Agent ? IdUser : null);
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status) ? "Success Deleting Contact Group" : "Error Deleting Contact Group"
                                   };

                        #endregion

                        #region Case AddContact

                    case PageAction.AddContact:
                        string errMessage = "";
                        bool autoConvertToLead = Parameters.Exists("LeadMode") && Parameters.GetBool("LeadMode"); 
                        KeyValuePair<int, string> kvpResult = ContactController.AddContact(Parameters.GetInt("IdContactGroup"),
                                                              this.IdAccount,
                                                              this.IdAccountGroup,
                                                              Parameters.GetString("Name"),
                                                              Parameters.GetString("Email"),
                                                              Parameters.GetString("Phone"),
                                                              Parameters.GetString("ExtraInfo"),
                                                              Parameters.GetString("Tag"),
                                                              (Parameters.Exists("IdParentContact")
                                                                   ? Parameters.GetInt("IdParentContact")
                                                                   : 0),
                                                              UserType == UserType.Agent ? IdUser : Parameters.GetString("idagent"),
                                                              Parameters.GetIntOrNull("LeadType"),
                                                              Parameters.GetIntOrNull("LeadStatus"),
                                                              UserType==UserType.Broker?Parameters.GetString("LeadFlag"):null,
                                                              autoConvertToLead,
                                                              Parameters.GetString("ContactFlag"));


                        if (kvpResult.Key < 0)
                        {
                            status = false;
                            errMessage = kvpResult.Value;
                        }
                        else
                        {                            
                            status = true;
                            errMessage = "";
                        }
                        ProcessActionResult actResult;
                        if(autoConvertToLead)
                        {
                            actResult =  new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = errMessage,
                                       Data = new { lead = LeadController.GetLead(kvpResult.Key, Token) } 
                                   };
                        }else {
                            actResult =  new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = errMessage,
                                       Data = new { contact = ContactController.GetContact(kvpResult.Key, Token) } 
                                   };
                           }
                        return actResult;
                        #endregion

                        #region Case MoveContactGroup

                    case PageAction.MoveContactGroup:
                        status = ContactController.MoveContactGroup(Parameters.GetString("IdContacts"),
                                                                    Parameters.GetString("IdContactGroup"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status) ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
                                   };

                        #endregion

                        #region Case UpdatedContact

                    case PageAction.UpdateContact:
                        status = ContactController.UpdateContact(this.Token, 
                                                                 Parameters.GetInt("IdContact"),
                                                                 Parameters.GetInt("IdContactGroup"),
                                                                 Parameters.GetString("Name"),
                                                                 Parameters.GetString("Email"),
                                                                 Parameters.GetString("Phone"),
                                                                 Parameters.GetString("ExtraInfo"),
                                                                 Parameters.GetString("IdAgent"),
                                                                 Parameters.GetIntOrNull("IdEmailPreference"),
                                                                 Parameters.GetString("Tag"),
                                                                 Parameters.GetString("Active"),
                                                                 Parameters.GetString("ContactFlag"));
                        bool leadMode = Parameters.Exists("LeadMode") && Parameters.GetBool("LeadMode");
                        bool includeLeadData = Parameters.GetInt("IdLead") > 0 && leadMode;
                        if(includeLeadData & status)
                        {
                            status = LeadController.UpdateLead(Token,
                                                      Parameters.GetInt("IdLead"),
                                                      Parameters.GetString("Name"),
                                                      Parameters.GetString("Email"),
                                                      Parameters.GetString("Phone"),
                                                      "",
                                                      Parameters.GetInt("LeadStatus"),
                                                      Parameters.GetInt("LeadType"),
                                                      UserType == UserType.Broker ? Parameters.GetString("LeadFlag"): null);
                        }
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Success Updating Contact" : "Error Updating Contact",
                                       Data = new { contact = (status) ? GetContact(Parameters.GetInt("IdContact")) : null,
                                                    lead = (includeLeadData && status)? GetLead(Parameters.GetInt("IdLead")):null}
                                   };

                        #endregion

                        #region Case Delete Contact

                    case PageAction.DeleteContact:
                        status = ContactController.DeleteContact(Parameters.GetInt("idcontact"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Contact has been deleted" : "Error deleting contact"
                                   };

                        #endregion
                    #region Case Delete Contacts

                    case PageAction.DeleteContacts:
                        string[] contacts = Parameters.GetString("idcontacts").Contains(",") ? 
                            Parameters.GetString("idcontacts").Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries) :
                            new string[] { Parameters.GetString("idcontacts")};
                        bool statusDeleteContacts = true;
                        foreach(string c in contacts)
                        {
                            statusDeleteContacts = ContactController.DeleteContact(Convert.ToInt32(c));
                        }
                        return new ProcessActionResult
                        {
                            Status = statusDeleteContacts,
                            Message = (statusDeleteContacts) ? "Contacts have been deleted" : "Error deleting some contacts"
                        };

                    #endregion

                        #region Case Add RecurringEvent

                    case PageAction.AddRecurringEvent:
                        Int32 idRecurringEvent = CalendarController.CreateCalendarRecurringEvent(
                                                                            IdAppUser,
                                                                            IdAccountGroup,
                                                                            IdAccount,
                                                                            Parameters.GetString("title"),
                                                                            Parameters.GetString("description"),
                                                                            (Parameters.Exists("isprivate")
                                                                                 ? (Parameters.GetString("isPrivate") ==
                                                                                    "Y"
                                                                                        ? 'Y'
                                                                                        : 'N')
                                                                                 : 'Y'),
                                                                            (Parameters.Exists("isallday")
                                                                            ? (Parameters.GetString("isallday") ==
                                                                            "Y"
                                                                                ? 'Y'
                                                                                : 'N')
                                                                            : 'N'),
                                                                            (Parameters.Exists("isrepeating")
                                                                            ? (Parameters.GetString("isrepeating") ==
                                                                            "Y"
                                                                                ? 'Y'
                                                                                : 'N')
                                                                            : 'N'),
                                                                            Parameters.GetString("repeattype"),
                                                                            Parameters.GetString("repeatdays"),
                                                                            Parameters.GetString("startdate"),
                                                                            Parameters.GetString("enddate"),
                                                                            Parameters.GetString("starttime"),
                                                                            Parameters.GetString("endtime"),
                                                                            (!Parameters.Exists("ideventtype")
                                                                                ? 10
                                                                                : Parameters.GetInt("ideventtype")),
                                                                            !Parameters.Exists("idlead")
                                                                                ? -1
                                                                                : Parameters.GetInt("idlead"),
                                                                            UserType == UserType.Agent ? IdUser : null);
                        if (idRecurringEvent > 0)
                        {
                            status = true;
                        }

                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "New recurring event is added" : "Error recurring calendar event",
                            Data = new { IdRecurringEvent = idRecurringEvent }
                        };

                    #endregion

                        #region Case Add Calendar Event

                        case PageAction.AddEvent:
                            Int32 idCalendarEvent = CalendarController.AddEvent(IdAppUser, IdAccountGroup,
                                                                                IdAccount,
                                                                                Parameters.GetString("eventtitle"),
                                                                                Parameters.GetString("description"),
                                                                                (Parameters.Exists("isprivate")
                                                                                     ? (Parameters.GetString("isPrivate") ==
                                                                                        "Y"
                                                                                            ? 'Y'
                                                                                            : 'N')
                                                                                     : 'Y'),
                                                                                Parameters.GetString("startdate"),
                                                                                Parameters.GetString("enddate"),
                                                                                (Parameters.Exists("isallday")
                                                                                     ? (Parameters.GetString("isallday") ==
                                                                                        "Y"
                                                                                            ? 'Y'
                                                                                            : 'N')
                                                                                     : 'N'),
                                                                                !Parameters.Exists("ideventtype")
                                                                                    ? 10
                                                                                    : Parameters.GetInt("ideventtype"),
                                                                                !Parameters.Exists("idlead")
                                                                                    ? 0
                                                                                    : Parameters.GetInt("idlead"),
                                                                                 UserType == UserType.Agent ? IdUser : null,
                                                                                 Parameters.GetString("idlisting"));
                            if (idCalendarEvent > 0)
                            {
                                status = true;
                            }

                            return new ProcessActionResult
                                       {
                                           Status = status,
                                           Message = (status) ? "New calendar event is added" : "Error creating calendar event",
                                           Data = new {IdCalendarEvent = idCalendarEvent}
                                       };

                        #endregion

                        #region Case Update Calendar Event

                    case PageAction.UpdateEvent:
                        status = CalendarController.UpdateEvent(this.Token,
                                                                Parameters.GetInt("idevent"),
                                                                Parameters.GetString("title"),
                                                                Parameters.GetString("description"),
                                                                (Parameters.Exists("isprivate")
                                                                     ? (Parameters.GetString("isPrivate") == "Y"
                                                                            ? "Y"
                                                                            : "N")
                                                                     : null),
                                                                Parameters.GetString("startdate"),
                                                                Parameters.GetString("enddate"),
                                                                (Parameters.Exists("isallday")
                                                                     ? (Parameters.GetString("isallday") == "Y"
                                                                            ? "Y"
                                                                            : "N")
                                                                     : null),
                                                                Parameters.GetString("ideventtype"),
                                                                Parameters.GetString("idlead"));

                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status) ? "Success updating calendar event" : "Error updating calendar event"
                                   };

                        #endregion

                        #region Case Update RecurringEvent

                    case PageAction.UpdateRecurringEvent:
                        status = CalendarController.UpdateRecurringEvent(
                                                                this.Token,
                                                                Parameters.GetInt("idrecurringevent"),
                                                                Parameters.GetString("title"),
                                                                Parameters.GetString("description"),
                                                                (Parameters.Exists("isprivate")
                                                                ? (Parameters.GetString("isPrivate") == "Y"
                                                                    ? 'Y'
                                                                    : 'N')
                                                                : 'Y'),
                                                                (Parameters.Exists("isallday")
                                                                ? (Parameters.GetString("isallday") == "Y"
                                                                    ? 'Y'
                                                                    : 'N')
                                                                : 'N'),
                                                                (Parameters.Exists("isrepeating")
                                                                ? (Parameters.GetString("isrepeating") == "Y"
                                                                    ? 'Y'
                                                                    : 'N')
                                                                : 'N'),
                                                                Parameters.GetString("repeattype"),
                                                                Parameters.GetString("repeatdays"),
                                                                (Parameters.Exists("forceupdate")
                                                                ? (Parameters.GetString("forceupdate") == "Y"
                                                                    ? 'Y'
                                                                    : 'N')
                                                                : 'N'),
                                                                Parameters.GetString("startdate"),
                                                                Parameters.GetString("enddate"),
                                                                Parameters.GetString("starttime"),
                                                                Parameters.GetString("endtime"),
                                                                !Parameters.Exists("ideventtype")
                                                                    ? 10
                                                                    : Parameters.GetInt("ideventtype"),
                                                                Parameters.GetString("idlead"));

                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "Success updating calendar event" : "Error updating calendar event"
                        };

                    #endregion

                        #region Case Delete Calendar Event

                    case PageAction.DeleteEvent:
                        status = CalendarController.UpdateEventStatus(this.Token, Parameters.GetInt("idevent"), EventStatus.Deleted);
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status) ? "Success deleting calendar event" : "Error deleting calendar event"
                                   };

                        #endregion
                    #region Case Delete Recurring Event

                    case PageAction.DeleteRecurringEvent:
                        status = CalendarController.DeleteRecurringEvent(this.Token, 
                                                                            Parameters.GetInt("idrecurringevent"), 
                                                                            (Parameters.Exists("forceupdate")
                                                                            ? (Parameters.GetString("forceupdate") ==
                                                                            "Y"
                                                                                ? 'Y'
                                                                                : 'N')
                                                                            : 'N'));
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "Success deleting recurring event" : "Error deleting recurring event"
                        };

                    #endregion
                        #region Case MarkAsCompleted Calendar Event

                    case PageAction.MarkAsCompleted:
                        status = CalendarController.UpdateEventStatus(this.Token, Parameters.GetInt("idevent"),
                                                                      EventStatus.Completed);
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status)
                                               ? "Success completing calendar event"
                                               : "Error completing calendar event"
                                   };

                        #endregion

                    #region Case MoveEmailTemplateGroup

                    case PageAction.MoveEmailTemplateGroup:
                        status = TemplateController.MoveEmailTemplateGroup(Parameters.GetString("IdEmailTemplates"),
                                                                    Parameters.GetInt("IdEmailTemplateGroup"));
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
                        };

                    #endregion
                        #region Case AddTemplate

                    case PageAction.AddTemplate:

                        int idEmailTemlate = TemplateController.AddTemplate(this.IdAccount,
                                                                            this.IdAccountGroup,
                                                                            UserType==UserType.Agent?IdUser:"", 
                                                                            Parameters.GetString("Name"),
                                                                            (Parameters.Exists("IdEmailTemplateGroup")
                                                                                 ? Parameters.GetInt("IdEmailTemplateGroup")
                                                                                 : 0), //default by default :)
                                                                            (Parameters.Exists("DefaultCC")
                                                                                 ? Parameters.GetString("DefaultCC")
                                                                                 : null),
                                                                            (Parameters.Exists("DefaultBCC")
                                                                                 ? Parameters.GetString("DefaultBCC")
                                                                                 : null),
                                                                            (Parameters.Exists("IsShared")
                                                                            ? Parameters.GetString("IsShared")
                                                                            : null),
                                                                            (Parameters.Exists("UseTemplateStudio")
                                                                            ? Parameters.GetString("UseTemplateStudio")
                                                                            : "N"),
                                                                            Parameters.GetString("Subject"),
                                                                            Parameters.GetString("Body"),
                                                                            (Parameters.Exists("IdEmailTemplateType")&&
                                                                            Parameters.GetInt("IdEmailTemplateType") > 0
                                                                            ? Parameters.GetInt("IdEmailTemplateType")
                                                                            : 20),
                                                                            Parameters.GetString("IdListing"));
                        return new ProcessActionResult
                                   {
                                       Status = (idEmailTemlate > 0),
                                       Message = (status) ? "New template has been created" : "Error creating template",
                                       Data = new {IdEmailTemplate = idEmailTemlate}
                                   };

                        #endregion

                        #region Case UpdateTemplate

                    case PageAction.UpdateTemplate:
                        string defaultFrom = null;
                        
                        if (Parameters.Exists("DefaultFromName"))
                        {
                            if (Parameters.GetString("DefaultFromName")!=null)
                            {
                               
                               defaultFrom = Parameters.GetString("DefaultFromName"); 
                                
                            }
                            
                        }
                                                   
                      status = TemplateController.UpdateTemplate(this.Token, Parameters.GetInt("IdEmailTemplate"),
                                                                   (Parameters.Exists("Name")
                                                                        ? Parameters.GetString("Name")
                                                                        : null),
                                                                    Parameters.GetIntOrNull("IdEmailTemplateGroup"),
                                                                    (Parameters.Exists("DefaultCC")
                                                                        ? Parameters.GetString("DefaultCC")
                                                                        : null),
                                                                   (Parameters.Exists("DefaultBCC")
                                                                        ? Parameters.GetString("DefaultBCC")
                                                                        : null),
                                                                    defaultFrom,
                                                                   (Parameters.Exists("IsShared")
                                                                   ? Parameters.GetString("IsShared")
                                                                   : null),
                                                                   (Parameters.Exists("Subject")
                                                                        ? Parameters.GetString("Subject")
                                                                        : null),
                                                                   (Parameters.Exists("Body")
                                                                        ? Parameters.GetString("Body")
                                                                        : null));

                        Template template = null;
                        if(status)
                        {
                            template = GetTemplate(Parameters.GetInt("IdEmailTemplate"));
                        }
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Success updating template" : "Error updating template",
                                       Data = new {template=template}
                                   };

                        #endregion

                        #region Case DeleteTemplate

                    case PageAction.DeleteTemplate:

                        status = TemplateController.DeleteTemplate(Parameters.GetInt("IdEmailTemplate"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Template has been deleted" : "Error deleting Template"
                                   };

                        #endregion

                        #region UpdateLeadRouting

                    case PageAction.UpdateLeadRouting:
                        if (this.UserType == UserType.Broker)
                        {
                            List<string> listIds = new List<string>(Parameters.GetString("RoutingAgentList").Split(','));
                            if (listIds.Count > 0)
                            {
                                status = LeadController.UpdateLeadRouting(this.IdAccountGroup, this.IdAccount,
                                                                          (Parameters.Exists("Active") &&
                                                                           Parameters.GetBool("Active")),
                                                                          Parameters.GetInt("RoutingMode"),
                                                                          String.Join(",", listIds), DateTime.Now);
                            }
                        }
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Success updating lead routing" : "Error updating lead routing"
                                   };

                        #endregion

                    
                    #region RequestFloorDuty

                    case PageAction.RequestFloorDuty:
                        if (this.UserType == UserType.Agent)
                        {
                           status = LeadController.UpdateLeadRouting(this.IdAccountGroup, this.IdAccount, true, 2, this.IdUser, DateTime.Now, this.Token);                           
                        }
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "Success requesting floor duty" : "Error requesting floor duty"
                        };

                    #endregion

                        #region Case AcknowledgeLeadRouting

                    case PageAction.AcknowledgeLeadRouting:
                        {
                            if (UserType == UserType.Agent)
                            {
                                int idlead = NotificationController.AcknowledgeLeadRouting(
                                    Parameters.GetString("verificationcode"));
                                status = idlead > -1 ? true : false;
                                message = (status) ? "" : "Error Acknowledging LeadRouting";
                                return new ProcessActionResult()
                                           {Status = status, Message = message, Data = new {IdLead = idlead}};
                            }
                            return new ProcessActionResult();
                        }

                        #endregion

                        #region Case UpdateInstructions

                    case PageAction.UpdateInstructions:
                        status = ListingController.UpdateInstructions(Parameters.GetString("idlisting"),
                                                                      Parameters.GetString("ifActive") == "No"
                                                                          ? 'N'
                                                                          : 'Y',
                                                                      Parameters.GetString("ifVacant") == "No"
                                                                          ? 'N'
                                                                          : 'Y',
                                                                      Parameters.GetInt("showingInstruct"),
                                                                      Parameters.GetInt("entryInstruct"),
                                                                      Parameters.GetString("instructDetails"),
                                                                      Parameters.GetString("Note"));

                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status)
                                               ? "Success updating showing instructions"
                                               : "Error updating showing instructions"
                                   };
                        break;

                        #endregion

                        #region Case UpdateShowings

                        case PageAction.UpdateShowing:
                        int idContct = Parameters.GetInt("agentName");
                        string errMsg = "";
                        if (idContct == -1)
                        {
                            //create a new contact first and pass the id of a new contact 
                            KeyValuePair<int, string> kvpIdErrorMessage = ContactController.AddContact(0, IdAccount, IdAccountGroup,
                                                                    Parameters.GetString("Name"),
                                                                    Parameters.GetString("Email"),
                                                                    Parameters.GetString("Phone"),
                                                                    Parameters.GetString("extrainfo"), "Showing Agent") ;
                            idContct = kvpIdErrorMessage.Key;
                            errMsg = kvpIdErrorMessage.Value;


                        }
                        if (idContct > -1)
                        {
                            status = ListingController.UpdateShowing(Parameters.GetInt("IdShowing"),
                                                                     Parameters.GetString("startDate"),
                                                                     Parameters.GetString("endDate"),
                                                                     idContct,
                                                                     Parameters.GetInt("status"),
                                                                     Parameters.GetString("note"),
                                                                     Parameters.GetString("Buyer"));
                        }
                        else
                            status = false;

                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Success updating showing " : "Error updating showing"
                                   };

                        break;

                        #endregion

                        #region DeleteShowing

                        case PageAction.DeleteShowing:
                        status = ListingController.DeleteShowing(Parameters.GetInt("idshowing"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Showing has been deleted" : "Error deleting showing"
                                   };

                        #endregion

                        #region AppendRecordLookup
                        case PageAction.AppendRecordLookup:
                        string idlisting = Parameters.GetString("idlisting");
                        
                        status = ListingController.AppendRecordLookup(Parameters.GetString("idlisting"),
                                                                                     Parameters.GetString("thumbnail"),
                                                                                     Parameters.GetString("channel"),
                                                                                     Parameters.GetString("title"));
                            return new ProcessActionResult
                            {
                                Status = status,
                                Message = (status) ? "Success" : "Error"
                            };

                    #endregion
                    #region RequestMarketPackage
                    case PageAction.RequestMarketingPackage:                       

                        status = ListingController.CreateListingMarketingRequest(Parameters.GetString("IdListing"),                                                                                     
                                                                                     Parameters.GetString("MarketingRequestData"),
                                                                                     this.IdAppUser,
                                                                                     Parameters.GetInt("Designer"),
                                                                                     Parameters.GetString("Comments"));
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "Success" : "Error"
                        };

                    #endregion

                    #region AddShowing

                    case PageAction.AddShowing:
                        int idContact = Parameters.GetInt("agentName");
                        if (idContact == -1)
                        {
                            //create a new contact first and pass the id of a new contact 
                            idContact = ContactController.AddShowingAgent(IdAccount, IdAccountGroup,
                                                                     Parameters.GetString("Name"),
                                                                     Parameters.GetString("Email"),
                                                                     Parameters.GetString("Phone"),
                                                                     Parameters.GetString("extrainfo"));

                        }
                        if (idContact > -1)
                        {
                            status = ListingController.AddShowing(Parameters.GetString("idlisting"),
                                                                  Parameters.GetString("startDate"),
                                                                  Parameters.GetString("endDate"),
                                                                  idContact,
                                                                  Parameters.GetInt("status"),
                                                                  Parameters.GetString("note"),
                                                                  Parameters.GetString("IdListingAgent"),
                                                                  Parameters.GetString("Buyer"));
                        }
                        else
                            status = false;
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Success adding showing" : "Error adding showing"
                                   };

                    #endregion

                    #region  RunReportAction
                    case PageAction.RunReportAction:
                        bool statusActionReport = ReportController.RunReportAction(Parameters.GetString("action"), Parameters.GetString("id"));

                        return new ProcessActionResult { Data = null,  Status = statusActionReport };
                    #endregion
                    #region RunReport
                    case PageAction.RunReport:
                        case PageAction.ToCSV:
                        ReportConfig config = ReportController.GetReportConfigById(Parameters.GetInt("IdReport"));
                        if (config.IdReport > 0)
                        {
                            string procedure = config.StoredProcedureName;
                            List<SqlParameter> sqlParams = new List<SqlParameter>();
                            string[] prm =
                                config.StoredProcedureParams.Where(
                                    S => ( S != "" || S != "IdAccount" || S != "IdAccountGroup" || S != "IdUser")).
                                    ToArray();
                            if(prm.Length > 0)
                            {
                                sqlParams.AddRange(from param in prm
                                                   select new SqlParameter(param, Parameters.GetObjectOrNull(param)));
                            }
                            
                            sqlParams.Add(new SqlParameter("IdAccount", this.IdAccount));
                            sqlParams.Add(new SqlParameter("IdAccountGroup", this.IdAccountGroup));
                            sqlParams.Add(new SqlParameter("IdUser", this.IdAppUser));
                            

                            ReportData rd = ReportController.RunReport(Website.IdWebsite, procedure, sqlParams);
                            if (rd.DataRows.Count > 0)
                            {
                                return new ProcessActionResult {Data = new {reportData=rd}, Message = "", Status = true};
                            }
                        }
                        return new ProcessActionResult {Data = null, Message = "No report", Status = false};

                        #endregion

                        #region UpdateLaunchStatus

                    case PageAction.UpdateLaunchStatus:
                        status = LeadController.UpdateLaunchStatus(Parameters.GetInt("IdLead"),
                                                                   Parameters.GetInt("IdLaunchStatus"),
                                                                   Parameters.GetString("date"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message =
                                           (status) ? "Success updating launch status" : "Error updating lunch status"
                                   };

                        #endregion

                        #region Case DeleteFile

                    case PageAction.DeleteFile:
                        status = FileController.DeleteFile(Parameters.GetInt("IdFile"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Document has been deleted" : "Error deleting document"
                                   };

                        #endregion

                        #region Case UpdateFile

                    case PageAction.UpdateFile:
                        status = FileController.UpdateFile(Parameters.GetInt("IdFile"),Parameters.GetInt("IdParentFile"), Parameters.GetString("FileName") , Parameters.GetString("IdAgent"),Token, Parameters.GetString("Tag") );
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "" : "Error Updating document"
                        };
                    case PageAction.UpdateProtectedFile:
                        status = FileController.UpdateProtectedFile(Parameters.GetInt("IdFile"), Parameters.GetInt("IdDocumentType"));
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "" : "Error Updating document"
                        };
                    #endregion
                    #region Case DeleteProtectedFile

                    case PageAction.DeleteProtectedFile:
                        status = FileController.DeleteProtectedFile(Parameters.GetInt("idfile") );
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "" : "Error Deleting document"
                        };

                    #endregion
                    #region Case DeletePocketListing

                    case PageAction.DeletePocketListing:
                        status = ListingController.DeletePocketListing(Parameters.GetInt("idlisting"),Token);
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "" : "Error Deleting Listing"
                        };

                    #endregion
                        
                        #region Case CreateFolder

                    case PageAction.CreateFolder:
                        int idFile = FileController.CreateFolder(Parameters.GetInt("IdFileType"), Token, Parameters.GetString("FileName"), Parameters.GetInt("IdParentFile"));
                        if (idFile > -1)
                        {
                            status = true;
                        }
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = (status) ? "Document has been deleted" : "Error deleting document",
                            Data = new { idFile = idFile}
                        };

                    #endregion

                        #region Case AddDeal

                    case PageAction.AddDeal:
                        status = DealController.AddDeal(IdAccount, IdAccountGroup,
                                                        Parameters.GetInt("IdLead"),
                                                        Parameters.GetString("IdListing"),
                                                        Parameters.GetIntOrNull("IdDealStatus"),
                                                        Parameters.GetString("DisplayAddress"),
                                                        Parameters.GetDouble("ListingPrice"),
                                                        Parameters.GetString("MLSID"),
                                                        Parameters.GetDouble("ContractPrice"),
                                                        Parameters.GetString("ClosingDate"),
                                                        Parameters.GetInt("IdDealSide"),
                                                        Parameters.GetInt("IdAgentBuy"),
                                                        Parameters.GetString("IdAgentList"),
                                                        IdUser,
                                                        Parameters.GetIntOrNull("IdDealType")

                            );
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Deal has been created" : "Error creating deal"
                                   };

                        #endregion
                      
#region Case UpdatePrintOrderStatus

                    case PageAction.UpdatePrintOrderStatus:
                        status = PrintController.UpdatePrintOrderStatus(Parameters.GetInt("IdPrintOrder"));
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Print order was resent" : "Error resending print order"
                                   };

                        #endregion
                        #region Case UpdateDeal

                    case PageAction.UpdateDeal:
                        status = DealController.UpdateDeal(Parameters.GetInt("IdDeal"),
                                                           Parameters.GetIntOrNull("IdLead"),                                                           
                                                           Parameters.GetIntOrNull("IdDealStatus"),                                                           
                                                           Parameters.GetDoubleOrNull("ListingPrice"),                                                          
                                                           Parameters.GetDoubleOrNull("ContractPrice"),
                                                           Parameters.GetString("ClosingDate"),
                                                           Parameters.GetString("DealSide"),
                                                           Parameters.GetString("IdAgentBuy"),
                                                           Parameters.GetString("IdAgentList"),
                                                           Parameters.GetDoubleOrNull("CommissionBuy"),
                                                           Parameters.GetDoubleOrNull("CommissionList"),
                                                           Parameters.GetIntOrNull("IdDealType"),
                                                           Parameters.GetString("PaidDate")
                            );
                        return new ProcessActionResult
                                   {
                                       Status = status,
                                       Message = (status) ? "Deal has been updated" : "Error updating deal"
                                   };

                        #endregion

                        #region Case DeleteDeal

                    case PageAction.DeleteDeal:
                        status = DealController.DeleteDeal(Parameters.GetInt("IdDeal"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error deleting deal", Data = null };
                        #endregion


                    #region Case RemoveWorkflowTask
                    case PageAction.RemoveWorkflowTask:
                        status = CampaignController.RemoveWorkflowTask(this.Token,Parameters.GetInt("idTask"),Parameters.GetInt("idWorkflow"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error removing task", Data = null };
                    #endregion
                    #region Case UpdateQueueDripEmail
                    case PageAction.UpdateQueueDripEmail:
                        status = CampaignController.UpdateQueueDripEmail(Parameters.GetInt("IdDripEmail"), Parameters.GetString("Subject"), Parameters.GetString("Body"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error updating pending drip email", Data = null };
                    #endregion
                    #region Case RemoveWorkflow
                    case PageAction.RemoveWorkflow:
                        status = CampaignController.RemoveWorkflow(this.Token, Parameters.GetInt("idWorkflow"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error removing workflow", Data = null };
                    #endregion

                        #region SaveCustomerInfo
                    case PageAction.UpdateCustomerInfo:

                        status = LeadController.UpdateCustomerInfo(Parameters.GetInt("IdLead"), 
                            Parameters.GetString("IdAgentSales"),
                            Parameters.GetString("IdAgentCsm"), 
                            Parameters.GetInt("IdContractTerm"),
                            Parameters.GetInt("IdWebsite"),
                            Parameters.GetInt("ImplementationCycle"),
                            Parameters.GetInt("ImplementationType"),
                            Parameters.GetIntOrNull("Monthly_AdvanceAgentWebsite"),
                            Parameters.GetIntOrNull("Powering_Affinity"),
                            Parameters.GetIntOrNull("Powering_Xcelerate"),
                            Parameters.GetIntOrNull("Implementation_Affinity"),
                            Parameters.GetIntOrNull("Implementation_Xcelerate"),
                            Parameters.GetIntOrNull("CustomerTier"),
                            Parameters.GetString("BetaSiteUrl"),
                            Parameters.GetString("ProductionLaunchUrl"),
                            Parameters.GetString("EstimatedLaunchDate"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error saving customer info", Data = null };
                    #endregion

                   

                    #region ConvertContactToLead
                    case PageAction.ConvertContactToLead:

                        KeyValuePair<int, string> convertResult = ContactController.ConvertContactToLead(this.Token, Parameters.GetInt("IdContact"));
                        status = convertResult.Key > -1;
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : convertResult.Value, Data = new { idLead = convertResult.Key } };
                       
                    #endregion
                   

                        #region AddEventTemplateAssociation
                        case PageAction.AddEventTemplateAssociation:
                        List<EventTemplateAssociation> eventTypeAssociations =(List<EventTemplateAssociation>) Parameters.GetJSONParsed("associations", typeof(List<EventTemplateAssociation>));
                        bool allstatus = true;
                        foreach (EventTemplateAssociation eAss in eventTypeAssociations)
                        {

                            if (!TemplateController.AddEventTemplateAssociation(IdAccountGroup, IdAccount, eAss.IdEventType, eAss.IdEmailTemplate))
                                allstatus = false;
                        }
                        status = allstatus;    
                        
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error adding event template association", Data = null };
                       
                    #endregion
                        #region XcelerateConnect
                        case PageAction.XcelerateConnect:

                        status = LeadController.XcelerateConnect(Parameters.GetInt("IdLead"),
                                                              Parameters.GetString("IdListings"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error connecting listings", Data=null };

                    #endregion
                        #region SubmitSurveyData
                        case PageAction.SaveCustomerAccountHealthSurvey:

                        status = LeadController.SaveCustomerAccountHealthSurvey(Parameters.GetInt("IdLead"),
                                                                 IdUser,
                                                                 Parameters.GetInt("RatingOverall"),
                                                                 Parameters.GetString("CommentsOverall"),
                                                                 Parameters.GetInt("RatingAffinity"),
                                                                 Parameters.GetString("CommentsAffinity"),
                                                                 Parameters.GetInt("RatingXcelerate"),
                                                                 Parameters.GetString("CommentsXcelerate"),
                                                                 Parameters.GetInt("RatingCustomerService"),
                                                                 Parameters.GetString("CommentsCustomerService")
                                                                 );
                        
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error Saving Customer Account Health Survey", Data = null };

                        #endregion
                        
                        #region AddLeadListingAssociation
                        case PageAction.AddLeadListingAssociation:
                        status = LeadController.AddLeadListingAssociation(Parameters.GetInt("IdLead"), 
                            Parameters.GetString("message"),
                            Parameters.GetString("IdListing"),
                            Parameters.GetString("title"),
                            Parameters.GetString("PropertyThumbnail"),
                            Parameters.GetString("Channel")

                            );
                        return new ProcessActionResult { Status = status, Message = (status) ? "Success adding lead listing association": "" , Data = null };

                        #endregion

                        //UpdateWidget
                        #region UpdateWidget
                        case PageAction.UpdateWidget:
                        status = CustomWidgetController.UpdateCustomWidgetbyId(Parameters.GetInt("IdCustomWidget"),
                            Parameters.GetString("WidgetConfiguration"));
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Success updating widget configuration", Data = null };

                        #endregion

                        #region UpdateAppUser
                        case PageAction.UpdateAppUser:
                        {

                            string password = Parameters.GetString("password") == null ? null : Parameters.GetString("password").Trim();                           
                            string hashedPwd = password == null ? null : AuthenticationManager.GenerateMD5Hash(password);
                            bool sendNotification = Parameters.Exists("ShouldNotifyAgentByEmail") ? (Parameters.GetString("ShouldNotifyAgentByEmail") == "Y"): false;
                            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAppUser", Parameters.GetInt("IdAppUser")),
                                            new SqlParameter("@Password", hashedPwd),
                                            new SqlParameter("@IdPermissionGroup",  Parameters.Exists("IdPermissionGroup") ? Parameters.GetIntOrNull("IdPermissionGroup"):null),
                                            new SqlParameter("@Active",  Parameters.GetBool("Active")==true ? "Y" : "N")
                                        };
                            try
                            {
                                DataSet aUser = DbHelperSQL.RunProcedure("usp_Admin_UpdateUser", parameters, "AppUser");
                                if (aUser.Tables.Count > 0)
                                {
                                    DataRowCollection rows = aUser.Tables[0].Rows;
                                    //the id is unique identifier we should have one contact
                                    if (rows.Count > 0)
                                    {
                                        DataRow record = rows[0];
                                        if (sendNotification)
                                        {
                                            List<string> nameparts = new List<string> { record["FirstName"].ToString(), record["LastName"].ToString() };
                                            nameparts.RemoveAll(N => String.IsNullOrEmpty(N));
                                            string agentName = String.Join(" ", nameparts.ToArray());
                                            AuthenticationManager.SendUserConfirmationEmail(Convert.ToInt32(record["IdAppUser"]), agentName, record["Email"].ToString(), password, false, record["TemplateHeaderLogo"].ToString());
                                        }
                                        //this will reset the agents and broker agents and update the permissions as well as active /inactive properties

                                        _Agents = null;
                                        _BrokerAgents = null;
                                                                         
                                        return new ProcessActionResult { Status = true, Message = "Success updating appuser", Data = new {appUser = new AppUserInfo(record)} };
                                        
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("usp_Admin_UpdateUser {0}", IdUser), ex));
                            }
                            return new ProcessActionResult { Status = false, Message = "Error", Data = null };
                        }
                        
                        #endregion

                        #region Case Update Listing Document 

                        case PageAction.UpdateListingDocument:
                        status = ListingDocumentController.UpdateListingDocument(
                                                                Parameters.GetInt("IdDocument"),
                                                                this.Token,
                                                                Parameters.GetString("IdDocumentTemplate"),
                                                                Parameters.GetInt("IdDocumentType"),
                                                                Parameters.GetString("DocumentName"),
                                                                Parameters.GetString("DocumentContent"),
                                                                Parameters.GetString("DocumentMetaData"));

                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "Success updating listing document" : "Error updating listing document"
                        };

                        #endregion

                        #region Case Add Listing Document 
                        case PageAction.AddListingDocument:
                        int idlistingdocument = ListingDocumentController.AddListingDocument(
                                                                Parameters.GetString("IdListing"),
                                                                this.IdAppUser,
                                                                Parameters.GetString("IdDocumentTemplate"),
                                                                Parameters.GetInt("IdDocumentType"),
                                                                Parameters.GetString("DocumentName"),
                                                                Parameters.GetString("DocumentContent"),
                                                                Parameters.GetString("DocumentMetaData"));


                        if (idlistingdocument > 0)
                            {
                                status = true;
                            }

                            return new ProcessActionResult
                                       {
                                           Status = status,
                                           Message = (status) ? "New listing document is added" : "Error adding new listing document",
                                           Data = new { IdDocument = idlistingdocument }
                                       };
                   
                        #endregion

                        #region Case Delete Listing Document

                        case PageAction.DeleteListingDocument:
                        status = ListingDocumentController.DeleteListingDocument(Parameters.GetInt("IdDocument"), this.Token );
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                (status) ? "Success deleting listing document" : "Error deleting listing document"
                        };

                    #endregion


                    #region Case UpdateProjectTask

                    case PageAction.UpdateProjectTask:
                        {
                            status = ProjectTaskController.UpdateProjectTask(Parameters.GetInt("IdTask"),
                                                                            Parameters.GetString("IdAgent"), 
                                                                            Parameters.GetString("IdListing"),
                                                                            Parameters.GetString("Title"),                                                                           
                                                                            Parameters.GetString("Description"),
                                                                            Parameters.GetInt("Status"),
                                                                            Parameters.GetString("DueDate"),
                                                                            this.IdAppUser,
                                                                            Parameters.GetString("Watchers"),
                                                                            Parameters.GetIntOrNull("Assignee") > 0 ? Parameters.GetIntOrNull("Assignee") : null
                                                                            );

                            message = (!status) ? "Error Updating Project Task" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion

                    #region Case AddProjectTask 
                    
                    case PageAction.AddAEProjectTask:
                        {

                            int IdTask = ProjectTaskController.AddAEProjectTask(Parameters.GetString("IdAgent"), 
                                                                        Parameters.GetString("IdListing"),
                                                                        Parameters.GetString("Address"),
                                                                        this.Website.IdWebsite,
                                                                        Parameters.GetString("Title"),                                                                        
                                                                        Parameters.GetString("Description"),
                                                                        Parameters.GetString("Notes"),
                                                                        Parameters.GetString("DueDate"),
                                                                        Parameters.GetString("StartDate"),
                                                                        this.IdAppUser,
                                                                        Parameters.GetInt("IdType"),
                                                                        Parameters.GetIntOrNull("IdTaskType"),
                                                                        Parameters.Exists("Reporter") && Parameters.GetIntOrNull("Reporter") > 0 ? Parameters.GetIntOrNull("Reporter") : null,
                                                                        Parameters.Exists("Assignee") && Parameters.GetIntOrNull("Assignee") > 0 ? Parameters.GetIntOrNull("Assignee") : null,
                                                                        Parameters.Exists("IdParentTask") && Parameters.GetIntOrNull("IdParentTask") > 0 ? Parameters.GetIntOrNull("IdParentTask") : null
                                                                        );

                            message = (IdTask < 0) ? "Error Adding AE Project Task" : "";
                            return new ProcessActionResult() { Status = (IdTask > 0), Message = message, Data = new { IdTask = IdTask } };
                        };
                    case PageAction.AddProjectTask:
                        {
                           
                            int IdTask = ProjectTaskController.AddProjectTask(Parameters.GetString("IdListing"),
                                                                        Parameters.GetString("Address"),
                                                                        this.Website.IdWebsite,
                                                                        Parameters.GetString("Title"),
                                                                        Parameters.GetString("Description"),
                                                                        Parameters.GetString("Notes"),
                                                                        Parameters.GetString("DueDate"),
                                                                        Parameters.GetString("StartDate"),
                                                                        this.IdAppUser,                                                                        
                                                                        Parameters.GetInt("IdType"),
                                                                        Parameters.GetInt("IdTaskType"),
                                                                        Parameters.Exists("Reporter") && Parameters.GetIntOrNull("Reporter") > 0 ? Parameters.GetIntOrNull("Reporter") : null,
                                                                        Parameters.Exists("Assignee") && Parameters.GetIntOrNull("Assignee") > 0  ? Parameters.GetIntOrNull("Assignee") : null,
                                                                        Parameters.Exists("IdParentTask") && Parameters.GetIntOrNull("IdParentTask") > 0  ? Parameters.GetIntOrNull("IdParentTask") : null
                                                                        );

                            message = (IdTask < 0) ? "Error Adding Project Task" : "";
                            return new ProcessActionResult() { Status = (IdTask>0), Message = message, Data = new {IdTask = IdTask } }; 
                        };
                    #endregion

                    #region Case AddProjectSubmission

                    case PageAction.AddProjectSubmission:
                        {
                            status = ProjectTaskController.AddProjectSubmission(Parameters.GetInt("IdTask"),                                                                             
                                                                            Parameters.GetString("Comments"),
                                                                            Parameters.GetString("AttachmentUrl"),
                                                                            Parameters.GetString("AttachmentName"), this.IdAppUser) > 0;

                            message = (!status) ? "Error Adding Project Submission" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion
                    #region Case AddProjectSubmission

                    case PageAction.AddProjectSubmissionPM:
                        {
                            status = ProjectTaskController.AddProjectSubmissionPM(Parameters.GetInt("IdTask"),
                                                                            this.IdAppUser, Parameters.GetInt("IdTransition"),
                                                                            Parameters.GetString("Comments"),
                                                                            Parameters.GetString("AttachmentUrl"),
                                                                            Parameters.GetString("AttachmentName"),
                                                                            Parameters.GetInt("TimeSpent"),
                                                                            Parameters.GetIntOrNull("IsFinal")) > 0;

                            message = (!status) ? "Error Adding Project Submission" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion
                    #region Case ImportToListingDocumentsPM

                    case PageAction.ImportToListingDocumentsPM:
                        {
                            status = ProjectTaskController.ImportToListingDocumentsPM(Parameters.GetInt("IdTask"),
                                                                            Parameters.GetInt("IdTransition"),
                                                                            this.IdAppUser) > 0;

                            message = (!status) ? "Error Importing to Listing Documents" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion
                    #region Case AddProjectSubmission

                    case PageAction.CompleteWithTimePM:
                        {
                            status = ProjectTaskController.CompleteWithTimePM(Parameters.GetInt("IdTask"),
                                                                            Parameters.GetInt("IdTransition"),
                                                                            Parameters.GetString("Comments"),                                                                            
                                                                            Parameters.GetInt("TimeSpent"),
                                                                             this.IdAppUser);

                            message = (!status) ? "Error Completing Project" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                        #endregion
                        

                    #region Case UpdateProjectSubmission

                    case PageAction.UpdateProjectSubmission:
                        {
                            status = ProjectTaskController.UpdateProjectSubmission(Parameters.GetInt("IdSubmission"), Parameters.GetString("Comments"),this.IdAppUser);
                            message = (!status) ? "Error Adding Project Submission" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion
                    
                    #region Case CompleteAEProject

                    case PageAction.CompleteAEProject:
                        {
                            //{"IdTask":"110","IdTransition":10,"InteractionVia":"","TimeSpent":"60","ProjectValue":"700","IsCharged":"Y","ShowOnListingReport":"Y","comments":"adding comments for complete task test","rating":"4","AttachmentUrl":"https://s3.amazonaws.com/gtsmedia/[98eccc11-feb1-49f0-bae6-3d41aa2a34cb]Koala.jpg","AttachmentName":"Koala.jpg"}

                            status = ProjectTaskController.CompleteAEProject(Parameters.GetInt("IdTask"),
                                Parameters.GetInt("IdTransition"),
                                Parameters.GetString("Comments"),
                                Parameters.GetInt("TimeSpent"),
                                Parameters.GetInt("ProjectValue"),
                                Parameters.GetString("InteractionVia"),
                                Parameters.Exists("IsCharged")&& Parameters.GetString("IsCharged") == "Y" ? 1:0,
                                Parameters.Exists("ShowOnListingReport") && Parameters.GetString("ShowOnListingReport") == "Y" ? 1 : 0,
                                Parameters.GetInt("Rating"),
                                Parameters.GetString("AttachmentUrl"),
                                Parameters.GetString("AttachmentName"),
                                this.IdAppUser);

                            message = (!status) ? "Error Completing AE Project Task" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion

                    #region Case CompleteAODTask

                    case PageAction.CompleteAODTask:
                        {
                            
                            status = ProjectTaskController.CompleteAODTask(Parameters.GetInt("IdTask"),
                                Parameters.GetInt("IdTransition"),
                                Parameters.GetString("Comments"),
                                Parameters.GetInt("TimeSpent"),                      
                                this.IdAppUser);

                            message = (!status) ? "Error Completing AOD Task" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion

                    #region Case RejectAODTask

                    case PageAction.RejectAODTask:
                        {
                            status = ProjectTaskController.RejectAODTask(Parameters.GetInt("IdTask"),this.IdAppUser);
                            message = (!status) ? "Error Rejecting AODTask" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion

                    #region Case AcceptRequestPM

                    case PageAction.AcceptRequestPM:
                        {
                            status = ProjectTaskController.AcceptRequestPM(Parameters.GetInt("IdTask"), this.IdAppUser, Parameters.GetInt("IdTransition"));
                            message = (!status) ? "Error Accepting PM Request" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };

					#endregion

					#region Case RejectRequestPM

					case PageAction.RejectRequestPM:
						{
							status = ProjectTaskController.RejectRequestPM(Parameters.GetInt("IdTask"), this.IdAppUser);
							message = (!status) ? "Error Rejecting PM Request" : "";
							return new ProcessActionResult() { Status = status, Message = message, Data = null };
						};

                    #endregion

                    #region Case CancelPM

                    case PageAction.CancelPM:
                        {
                            status = ProjectTaskController.CancelRequestPM(Parameters.GetInt("IdTask"), this.IdAppUser, Parameters.GetInt("IdTransition"));
                            message = (!status) ? "Error Canceling PM Request" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };

                    #endregion
                    #region Case ClosePM

                    case PageAction.ClosePM:
                        {
                            status = ProjectTaskController.CloseRequestPM(Parameters.GetInt("IdTask"), this.IdAppUser, Parameters.GetInt("IdTransition"));
                            message = (!status) ? "Error Closing PM Request" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };

                    #endregion
                    #region Case Reassign

                    case PageAction.Reassign:
                        {
                           
                            status = ProjectTaskController.ReAssignTask(Parameters.GetInt("IdTask"), Parameters.GetInt("Assignee"), this.IdAppUser);

                            message = (!status) ? "Reassign Error" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion

                    #region Case ReassignPM

                    case PageAction.ReassignPM:
                        {

                            status = ProjectTaskController.ReAssignTaskPM(Parameters.GetInt("IdTask"), this.IdAppUser, Parameters.GetInt("Assignee"));

                            message = (!status) ? "Reassign Error" : "";
                            return new ProcessActionResult() { Status = status, Message = message, Data = null };
                        };
                    #endregion


                    #region Case PushCustomFormSubmission

                    case PageAction.PushCustomFormSubmission:
                    {
                        status = FormController.PushCustomFormSubmission(Parameters.GetInt("IdCustomForm"), Parameters.GetString("SubmissionData"), this.Token);
                        message = (!status) ? "Error Processing Custom Form " : "";
                        return new ProcessActionResult() { Status = status, Message = message, Data = null };
                    };

                    #endregion

                    #region AddAssistantAvailability
                    case PageAction.AddAssistantAvailability:
                        {
                            status = ProjectTaskController.AddAssistantAvailability(Token,
                                                           Parameters.GetInt("IsRepeating"),
                                                           Parameters.GetInt("RepeatType"),
                                                           Parameters.GetString("StartDate"),
                                                           Parameters.GetString("EndDate"),
                                                           Parameters.Exists("IdAvailabilityType") ? Parameters.GetInt("IdAvailabilityType") :0);
                           
                            return new ProcessActionResult
                            {
                                Status = status,
                                Message = (status) ? "Availability has been set" : "Error setting availability"
                            };
                        }

                    #endregion                    
                    


                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ProcessAction [{0}] - Parameters [{1}]", Enum.GetName(typeof(PageAction), Action), LeadManagementHelper.Serialize(Parameters)), ex));
                return new ProcessActionResult() { Status = false, Message = "ErrorProcessingAction" };
            }
            return new ProcessActionResult() { Status = false, Message = "ErrorProcessingAction" };
        }
        #endregion
       
    }

}