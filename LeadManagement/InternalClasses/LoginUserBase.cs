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
using LeadManagement.Utilities;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
	public class LoginUserBase: ApplicationUser, ILoginUser
	{
		#region Fields And Properties

		public bool Exists { get; protected set; }

		private List<AgentInfo> _agents;
		public List<AgentInfo> Agents
		{
			get { return _agents ?? (_agents = GetAgents()); }
		}

		private List<OfficeInfo> _offices;
		public List<OfficeInfo> Offices
		{
			get { return _offices ?? (_offices = GetOffices()); }
		}

		private List<AgentInfo> _brokerAgents;
		public List<AgentInfo> BrokerAgents
		{
			get { return _brokerAgents ?? (_brokerAgents = GetBrokerAgents()); }
		}

		public List<Team> Teams { get; }
		public string PropertyWebsiteURL { get; }
		public Website Website { get; }
		public int IdPermissionGroup { get; }
		public string IdUser { get; set; }
		public string Name { get; protected set; }
		public  string Phone { get; protected set; }
		public  string OfficePhone { get; protected set; }
		public string PhotoUrl { get; protected set; }
		public string AgentDecodeSpokenLanguages { get; protected set; }
		public string ProfileImageUrl { get; set; }

		public Dictionary<string, object> RenderContext { get; private set; }

		#endregion

		#region Constructor

		protected LoginUserBase(int idAppUser, string appUserName, string firstName, string lastName, int idAccountGroup, string idUser, int idAccount, string userEmail, string token,
			int idPermissionGroup, string restrictedViews, string userFacebookUrl, string userTwitterUrl, string userLinkedInUrl, string userRealtorProfileUrl,
			Website website, RecordType recordType, string configuration = null, bool googleSyncEnabled = false, string templateHeaderLogo = "", string idNotificationPreference = "1",
			string userContactEmail = null, string userContactMobile = null, string userContactWebsite = null, string userInstagramUrl = null)
		{
			IdUser = idUser;
			IdAccount = idAccount;
			IdAccountGroup = idAccountGroup;
			IdAppUser = idAppUser;
			AppUserName = appUserName;
			FirstName = firstName;
			LastName = lastName;
			RecordType = recordType;
			Token = token;
			Email = userEmail;

			ContactEmail = userContactEmail;
			ContactMobile = userContactMobile;
			ContactWebsite = userContactWebsite;

			Website = website;
			IdPermissionGroup = idPermissionGroup;
			RestrictedViews = string.IsNullOrEmpty(restrictedViews) ? new List<string>() : restrictedViews.Split(',').ToList();

			FacebookUrl = userFacebookUrl;
			TwitterUrl = userTwitterUrl;
			LinkedInUrl = userLinkedInUrl;
			RealtorProfileUrl = userRealtorProfileUrl;
			InstagramUrl = userInstagramUrl;
			IdNotificationPreference = idNotificationPreference;
			Configuration = new Configuration(configuration, website, idAccountGroup, idAccount);

			HeaderLogo = templateHeaderLogo;
			GoogleSyncEnabled = googleSyncEnabled;
			RenderContext = GetRenderContext();
			Teams = GetAgentTeams();
			PropertyWebsiteURL = GetPropertyWebsiteUrl();
            IdUser = idUser;
			switch (recordType)
			{
				case RecordType.Virtual:
					{
						IDataParameter[] parameters = { new SqlParameter("@IdAccount", idAccount), new SqlParameter("@IdAccountGroup", idAccountGroup) };

						try
						{
							var ds = DbHelperSQL.RunProcedure("usp_CRM_GetVirtualAccount", parameters, "record");
							if (ds.Tables[0].Rows.Count > 0)
							{
								ProfileImageUrl = ds.Tables[0].Rows[0]["ProfileImageUrl"].ToString();
							}
						}
						catch (Exception)
						{
							//log the error
						}

						IdUser = string.Format("{0}-{1}", idUser, "virtual");
						break;
					}
			}
		}

		#endregion

		#region Virtual Members - Must be overridden in inherited class

		public virtual UserType UserType { get; set; }

		public  virtual QueueDripEmailPending GetQueueDripEmailPending(int id) {
			throw new NotImplementedException();
		}
		protected virtual List<AgentInfo> GetAgents()
		{
			throw new NotImplementedException();
		}

		public  virtual bool RemoveContactsTag(string tag)
		{
			throw new NotImplementedException();			
		}

		protected virtual List<AgentInfo> GetBrokerAgents()
		{
			throw new NotImplementedException();
		}
		public virtual AgentBlog GetAgentBlog(int id)
		{
			throw new NotImplementedException();
		}

		public bool AppendAgentBlogLog(string idAgent, string websiteUrl, string username, string password)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", idAgent),
				new SqlParameter("@AgentBlogUrl", websiteUrl),
				new SqlParameter("@Username", username),
				new SqlParameter("@Password", password)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_AppendAgentBlogLog", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("CRM AppendAgentBlogLog {0},{1},{2},{3} Error ", idAgent, websiteUrl, username, password), ex));

			}

			return false;
		}

		List<ListingAgent> ILoginUser.GetContactListingAgentInfo(string listingIdAgents, int idAccountListing)
		{
			var agents = new List<ListingAgent>();
			var contactListingAgents = new List<ListingAgent>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", idAccountListing)
			};

			try
			{
				var agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
				if (agentslist != null)
				{
					agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new ListingAgent(record));
				}

				var arrIds = listingIdAgents.Contains("^")
					? listingIdAgents.Split('^').ToList()
					: new List<string> {listingIdAgents};
				arrIds = arrIds.Select(a => a.Split(new[] {"-a-"}, StringSplitOptions.None)[1]).ToList();

				foreach (var id in arrIds)
				{
					var info = agents.FirstOrDefault(c => c.AgentId.ToString() == id);
					if (info != null)
					{
						contactListingAgents.Add(info);
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetDBAgents {0} - {1} Error ", IdAccount, listingIdAgents), ex));
			}

			return contactListingAgents;
		}

		List<ListingAgent> ILoginUser.GetContactListingAgentInfo(string[] listingsIdAgents)
		{
			var agents = new List<ListingAgent>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", string.Join(",", listingsIdAgents))
			};

			try
			{
				var agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
				if (agentslist != null)
				{
					agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new ListingAgent(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("CRM GetDBAgents {0} - {1} Error ", IdAccount, string.Join(",", listingsIdAgents)), ex));

			}

			return agents;
		}

		public virtual List<AgentInfo> GetRegisteredAgents()
		{
			throw new NotImplementedException();
		}

		public virtual Lead GetLead(int idLead)
		{
			throw new NotImplementedException();
		}

		public virtual List<Lead> GetLeads(int mode = 1, string idLeads = null, string idAgent = null)
		{
			throw new NotImplementedException();
		}

		public virtual FilteredTableSearchResult GetContacts(string idContacts = null, string idAgent = null, int? idContactGroup = null, string tag = null, int recordsFrom = 0, int? recordsTo = null, string searchTerm = null, string orderBy = "name", bool orderAscending = true)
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

		private Dictionary<string, object> GetRenderContext()
		{
			var renderContext = new Dictionary<string, object>();
			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", Token)
			};

			try
			{
				var result = DbHelperSQL.RunProcedure("usp_Utility_GetAgentByAuthenticationToken", parameters, "record");


				if (result != null && result.Tables.Count > 0)
				{
					renderContext =
						result.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>()
							.ToDictionary(column => column.ColumnName, column => result.Tables[0].Rows[0][column.ColumnName]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM Get render context for logged in user {0} [authentication token {1}] Error ", IdUser, Token), ex));
			}

			return renderContext;
		}

		private string GetPropertyWebsiteUrl()
		{
			var url = "";

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var result = DbHelperSQL.RunProcedure("usp_Configuration_PropertyWebsite", parameters, "record");

				if (result != null && result.Tables[0] != null)
				{
					url = Convert.ToString(result.Tables[0].Rows[0]["GeneratePropertyWebsiteAPI"]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetPropertyWebsiteURL for logged in user {0} Error ", IdUser), ex));
			}

			return url;
		}

		#endregion

		#region Methods

		public List<AgentInfo> GetTeamAgentsByTeamId(int idTeam)
		{
			return TeamController.GetTeamAgentsByTeamId(idTeam);
		}

		public string GetTaskPropertyWebsiteDomain(int idTask)
		{
			return ProjectTaskController.GetTaskPropertyWebsiteDomain(idTask, IdAppUser);
		}

		public KeyValuePair<string, string> PunchoutToPortalAndGetRedirectUrl(string userAgent, string artworkUrl,
			string returnUrl, string idDocument, string supplierPartId, string buerSessionId)
		{
			return MyMarketingMattersController.PunchoutToPortalAndGetRedirectUrl(userAgent, artworkUrl, returnUrl, idDocument,
				supplierPartId, buerSessionId,
				Email,
				FirstName,
				LastName,
				IdAppUser,
				IdAccount,
				IdAccountGroup,
				UserType == UserType.Agent ? "Agent" : "Admin");
		}

		public List<KeyValuePair<int, string>> GetAllAssistants() 
		{
			return ProjectTaskController.GetAllAssistants(IdAppUser);
		}

		public List<FormConfig> GetFormConfigurations()
		{
			return FormController.GetFormConfigurations(IdAccount, IdAccountGroup);
		}

		public bool DeleteListingNote(int idNote)
		{
			return ListingController.DeleteListingNote(idNote, Token);
		}

		public List<QuickSearchResult> GetQuickSearchResult(string term)
		{
			return ContactController.GetQuickSearchResult(Token, term);
		}

		public bool TagContacts(string idContacts, string tag)
		{
			return ContactController.TagContacts(Token, idContacts, tag);
		}

		public Dictionary<string, object> GetContactContext(string idContact)
		{
			return ContactController.GetContactContext(UserType == UserType.Agent ? IdUser : null, IdAccount, IdAccountGroup, idContact);
		}

		//TODO: AE_Project_Notes ..REMOVE IT 
		public List<int> AddProjectTasks(List<ProjectTask> tasks) 
		{
			return ProjectTaskController.AddProjectTasks(tasks, IdAppUser, Website.IdWebsite);
		}

		public int AddPMPRequestTask(int packageId, int assignee, string idListing, string address, string notes,
			string extraOptions, string selectedImages, string customUrl, int colistingAgent, int brochurePrice)
		{
			return ProjectTaskController.PMP_AddPackageRequest(idListing, address, notes, IdAppUser, packageId, assignee,
				extraOptions, selectedImages, customUrl, brochurePrice, colistingAgent);
		}

		public bool GetListingHasPackageRequest(string idListing)
		{
			return ProjectTaskController.PMP_GetListingHasPackageRequest(idListing, IdAppUser);
		}

		public int CreateALaCarteRequest(string idListing, string address,  int assignee, string services)
		{
			return ProjectTaskController.PMP_CreateALaCarteRequest(idListing, address, IdAppUser, assignee, services);
		}
		
		public List<PMPExtraOption> GetPackageExtraOptions()
		{
			return ProjectTaskController.PMP_ExtraOptions(IdAppUser);
		}

		public List<PMPackage> GetPMPackages()
		{
			return ProjectTaskController.PMP_GetPackages(IdAppUser);
		}

		public ProjectTask GetProjectTaskDetail(int idTask)
		{
			return ProjectTaskController.GetProjectTaskDetail(idTask, IdAppUser);
		}

		public List<ProjectSubmission> GetProjectSubmissions(int idTask)
		{
			return ProjectTaskController.GetProjectSubmissions(idTask, IdAppUser);
		}

		public List<TaskTransition> GetTaskTransitions(int idTask, string view = "full") 
		{
			return ProjectTaskController.GetTaskTransitions (idTask, IdAppUser, view);
		}
		
		public List<KeyValuePair<int, string>> GetProjectStatus(string idTaskType = null) 
		{
			return ProjectTaskController.GetProjectStatus(IdAppUser, idTaskType);
		}
		
		public List<KeyValuePair<int, string>> GetPMPProjectStatus()
		{
			return ProjectTaskController.PMP_GetProjectStatus(IdAppUser);
		}

		public bool TransitionTask(int idTask, int idTransition, int? idAssistant = null)
		{
			return ProjectTaskController.TransitionTask(IdAppUser, idTask, idTransition, idAssistant);
		}

		public bool ForwardLead(int idLead, string email)
		{
		   return LeadController.ForwardLead(idLead, email, Token);
		}

		public List<RsvpEvent> GetRsvpEvents()
		{
			return CalendarController.GetRsvpEvents(IdAppUser, IdAccountGroup, IdAccount, UserType==UserType.Agent?IdUser:null);
		}

		public bool AcknowledgeRsvpEvent(int idRsvpEvent)
		{
			return CalendarController.AcknowledgeRsvpEvent(IdAppUser, IdAccountGroup, IdAccount,
				UserType == UserType.Agent ? IdUser : null, idRsvpEvent);
		}

		public RsvpEvent GetRsvpEventById(int idRsvpEvent)
		{
			return CalendarController.GetRsvpEventById(idRsvpEvent, Token);
		}

		// TODO: review if this is actually used anywhere
		protected AgentBlog GetAgentBlogById(int id)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAppUser", id)
			};

			var ab = new AgentBlog(-1);
			try
			{
				var agentBlog = DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_GetAgentBlogByIdAppUser", parameters, "blog");
				if (agentBlog != null && agentBlog.Tables.Count > 0 && agentBlog.Tables[0].Rows.Count > 0)
				{
					ab = new AgentBlog(agentBlog.Tables[0].Rows[0]);
				}
				else
				{
					ab = new AgentBlog(-10);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetAgentBlog {0} Error", id), ex));
			}

			return ab;
		}

		public virtual LeadRouting GetLeadRouting()
		{
			return LeadController.GetLeadRouting(IdAccount, IdAccountGroup);
		}

		public List<FloorDuty> GetFloorDutySchedule(string startDate = null, string endDate = null)
		{
			return LeadController.GetFloorDutySchedule(IdAccount, IdAccountGroup, startDate, endDate);
		}

		public List<Team> GetAgentTeams()
		{
			return TeamController.GetAgentTeams(IdAccountGroup, IdAccount, UserType == UserType.Agent ? IdUser : null);
		}

		public List<KeyValuePair<int, string>> GetLeadRoutingType()
		{
			return LeadController.GetLeadRoutingType(IdAccountGroup, IdAccount);
		}

		public List<ServiceProvider> GetServiceProviders(int? idServiceProviderCategory = null)
		{
			return ServiceProviderController.GetServiceProviders(IdAccount, IdAccountGroup, idServiceProviderCategory);
		}

		public List<KeyValuePair<int, string>> GetServiceProviderCategories()
		{
			return ServiceProviderController.GetServiceProviderCategories(IdAccount, IdAccountGroup);
		}

		protected string GetCmsWebsiteUrl()
		{
			IDataParameter[] parameters = {new SqlParameter("@AuthenticationToken", Token)};

			try
			{
				var website = DbHelperSQL.RunProcedure("usp_CRM_Kuper_GetAgentWebsite", parameters, "agentwebsite");
				if (website != null && website.Tables.Count > 0 && website.Tables[0].Rows.Count > 0)
				{
					var websiteUrl = Convert.ToString(website.Tables[0].Rows[0]["WebsiteURL"]);
					var secretKey = "ILkaserHLzposyhelAAsTLSDTtreiSZxMUyr";
					var urlFormat = "{0}/authenticate?idagent={1}-a-{2}&time={3}&passcode={4}";
					var timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
					var s = string.Format("{0}-a-{1}|{2}|{3}", Website.IdWebsite, IdUser, timestamp, secretKey);

					var md5Hasher = MD5.Create();
					// Convert the input string to a byte array and compute the hash.
					var hashBytes = md5Hasher.ComputeHash(Encoding.Default.GetBytes(s));
					// Create a new StringBuilder to collect the bytes
					// and create a string.
					var sBuilder = new StringBuilder();
					// Loop through each byte of the hashed data 
					// and format each one as a hexadecimal string.
					foreach (var b in hashBytes)
					{
						sBuilder.Append(b.ToString("x2"));
					}

					// Return the hexadecimal string.
					var hash = sBuilder.ToString();
					return string.Format(urlFormat, websiteUrl, Website.IdWebsite, IdUser, timestamp, hash);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("GetAgentCMSWebsiteUrl {0} Error", Token), ex));
			}

			return null;
		}

		protected QueueDripEmailPending GetQueueDripEmail(int id)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdCampaign", id)
			};

			try
			{
				var dripEmail = DbHelperSQL.RunProcedure("usp_CRM_GetQueueDripEmailPending", parameters, "DripEmail");
				if (dripEmail != null && dripEmail.Tables.Count > 0 && dripEmail.Tables[0].Rows.Count > 0)
				{
					return new QueueDripEmailPending(dripEmail.Tables[0].Rows[0]);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("Retrieving GetQueueDrip IdDripEmail {0} Error", id), ex));
			}
			return null;
		}

		protected List<OfficeInfo> GetOffices()
		{
			var offices = new List<OfficeInfo>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdWebsite", Website.IdWebsite)
			};

			try
			{
				var officeslist = DbHelperSQL.RunProcedure("usp_CRM_GetClientOffice", parameters, "offices");
				if (officeslist != null)
				{
					offices.AddRange(from DataRow record in officeslist.Tables[0].Rows select new OfficeInfo(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetOffices {0} Error", Website.IdWebsite), ex));
			}

			return offices;
		}

		protected List<AgentInfo> GetDbAgents(string idAgent = null, bool setToken = false, int mode = 10)
		{
			var agents = new List<AgentInfo>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", idAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@Mode", mode)
			};

			try
			{
				var agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
				if (agentslist != null)
				{
					agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new AgentInfo(record, setToken));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetDBAgents {0} Error", IdAccount), ex));
			}
			
			return agents;
		}

		public List<Dictionary<string, object>> GetDBAgentsAllFields()
		{
			var agents = new List<Dictionary<string, object>>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", UserType == UserType.Broker ? null : IdUser),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
				if (agentslist != null)
				{
					var dt = agentslist.Tables[0];
					var columns = dt.Columns.Cast<DataColumn>()
						.Select(x => x.ColumnName)
						.ToList();

					agents.AddRange(from DataRow record in dt.Rows select columns.ToDictionary(c => c, c => record[c]));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetDBAgentsAllFields {0} Error", IdAccount), ex));

			}

			return agents;
		}

		public bool PushLeadSMSMessage(int idLead, string body, string toPhoneNumber)
		{
			// should we check the office and insert IdAgents comma - separated ? or should we add logic in utility?
			return MessageCenterController.PushLeadSMSMessageQueue(IdAccountGroup, IdAccount, toPhoneNumber, body, idLead, IdAppUser);
		}

		public bool PushMessage(string idAgents, string body, int messageVia)
		{
			// should we check the office and insert IdAgents comma - separated ? or should we add logic in utility?
			if (messageVia == 30)
			{
				return MessageCenterController.PushMessageQueue(Token, idAgents, body) && MessageCenterController.PushMessageQueue(Token, idAgents, body, 20);
			}

			return MessageCenterController.PushMessageQueue(Token, idAgents, body, messageVia);
		}

		public List<MessageQueueItem> GetAllMessageQueueItem(int filterMonthLimit = 2)
		{
			return MessageCenterController.GetAllMessageQueueItem(IdAccount, IdAccountGroup, filterMonthLimit);
		}

		public bool EnhanceListing(string idListing, string ipAddress, ActionParams parameters)
		{
			return ListingController.EnhanceListing(ipAddress, IdAccountGroup, IdAccount, idListing, parameters);
		}

		public List<PrintOrder> GetPrintOrders()
		{
			return PrintController.GetPrintOrders(IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
		}

		public List<KeyValuePair<int, string>> GetPropertyWebsiteThemes()
		{
			var themes = new List<KeyValuePair<int, string>>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdWebsite", Website.IdWebsite)
			};
			try
			{
				var dsThemes = DbHelperSQL.RunProcedure("usp_Listing_GetPropertyWebsiteTheme", parameters, "themes");
				if (dsThemes != null && dsThemes.Tables.Count > 0 && dsThemes.Tables[0].Rows.Count > 0)
				{
					themes.AddRange(from DataRow record in dsThemes.Tables[0].Rows
						select new KeyValuePair<int, string>(Convert.ToInt32(record["IdPropertyWebsiteTheme"]),
							Convert.ToString(record["ThemeName"].ToString())));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("LeadController GetPropertyWebsiteThemes Error IdWebsite {0}", Website.IdWebsite), ex));
			}

			return themes;
		}

		public DripMarketingWorkflow GetDripMarketingWorkflowById(int idDripMarketingWorkflow)
		{
			return CampaignController.GetDripMarketingWorkflowById(idDripMarketingWorkflow, Token);
		}

		public Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters()
		{
			return EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);
		}

		public int AddMassEmailCampaign(string campaignName, int idEmailTemplate, string previewEmailHtml = null, string previewEmailSubject = null)
		{
			return CampaignController.AddMassEmailCampaign(IdAppUser, IdAccount, IdAccountGroup, idEmailTemplate, campaignName, previewEmailHtml, previewEmailSubject, IdUser);
		}

		public List<WidgetConfig> GetWidgetsConfigurations(string type = null)
		{
			return ReportController.GetWidgetsConfigurations(IdAccount, IdAccountGroup, UserType == UserType.Broker ? null : IdUser, type);
		}

		public List<KeyValuePair<string, int>> GetWidgetData(ActionParams parameters)
		{
			return ReportController.GetWidgetData(parameters, IdAppUser, IdAccount, IdAccountGroup, UserType == UserType.Broker?null:IdUser);
		}

		public List<KeyValuePair<string, int>> GetCustomerDocumentTypes()
		{
			var types = new List<KeyValuePair<string, int>>();

			try
			{
				var typeList = DbHelperSQL.RunProcedure("usp_GTS_GetCustomerDocumentType", new IDataParameter[] { }, "types");
				if (typeList != null)
				{
					types.AddRange(from DataRow record in typeList.Tables[0].Rows select new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt16(record["IdDocumentType"])));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("GTS Get Customer Document Type {0} Error", IdAccount), ex));

			}
			return types;
		}
	   
		public List<KeyValuePair<string, int>> GetDealStatus()
		{
		   return  DealController.GetAllDealStatus(IdAccountGroup, IdAccount);
		}

		public ListingImpressionsReportData GetListingImpressions(string idListing, int mode)
		{
			return ListingController.GetListingImpressions(IdAccountGroup, IdAccount, idListing, mode);
		}

		public List<KeyValuePair<string, int>> GetContactTags(string IdAgent = null)
		{
			return ContactController.GetContactTags(IdAccount, IdAccountGroup, UserType == UserType.Broker ? IdAgent : IdUser);
		}

		public List<CustomWidgetConfig> GetCustomWidgets()
		{
			return UserType == UserType.Agent ? null : CustomWidgetController.GetCustomWidgetConfigurations(IdAccount, IdAccountGroup);
		}

		public CustomWidgetConfig GetCustomWidgetByIdWidgetTemplate(int idCustomWidget)
		{
			return CustomWidgetController.GetCustomWidgetByIdWidgetTemplate(idCustomWidget, IdAccount, IdAccountGroup);
		}

		public SsoCredentials GetSSOLoginCredentials(SSOProvider ssoProvider)
		{
			if (ssoProvider == SSOProvider.CloudCMA)
				return new SsoCredentials(Email);

			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", Token),
				new SqlParameter("@IdSSOProvider", (int) ssoProvider)
			};

			try
			{
				var loginData = DbHelperSQL.RunProcedure("usp_Utility_GetSSOMetaDataByAuthenticationToken", parameters, "ssologincredentials");
				if (loginData != null && loginData.Tables.Count > 0 && loginData.Tables[0].Rows.Count > 0)
				{
					return new SsoCredentials(loginData.Tables[0].Rows[0], ssoProvider);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("usp_Utility_GetSSOMetaDataByAuthenticationToken {0} Error", Token), ex));

			}

			return new SsoCredentials();
		}

		public List<RecommendedListing> GetRecommendedListings(string recommendedLeadToken)
		{
			return ListingController.GetRecommendedListings(recommendedLeadToken, Website);
		}

		public List<AppUserInfo> GetAppUsers()
		{
			var users = new List<AppUserInfo>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var userslist = DbHelperSQL.RunProcedure("usp_Admin_GetUsers", parameters, "agents");
				if (userslist != null)
				{
					users.AddRange(from DataRow record in userslist.Tables[0].Rows select new AppUserInfo(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM usp_Admin_GetUsers {0} Error", IdAccount), ex));

			}
			return users;
		}

		public List<KeyValuePair<int, string>> GetPermissionGroupsLookup()
		{
			var groups = new List<KeyValuePair<int, string>>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup)
			};

			try
			{
				var grouplist = DbHelperSQL.RunProcedure("usp_Admin_GetUserPermissionGroups", parameters, "agents");
				if (grouplist != null)
				{
					groups.AddRange(from DataRow record in grouplist.Tables[0].Rows
						select
							new KeyValuePair<int, string>(Convert.ToInt32(record["IdPermissionGroup"]),
								Convert.ToString(record["GroupName"])));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException("CRM usp_Admin_GetUserPermissionGroups Error", ex));
			}
			return groups;
		}

		public bool DeleteLeadRecordAssociation(int idLeadRecordAssociation)
		{
			return LeadController.DeleteLeadRecordAssociation(idLeadRecordAssociation, Token);
		}

		public string GetTempAuthenticationToken(int idAppUser)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@AuthenticationToken", Token)
			};

			try
			{
				var token = DbHelperSQL.RunProcedure("usp_Admin_GetTempAuthenticationToken", parameters, "token");
				if (token != null && token.Tables.Count > 0 && token.Tables[0].Rows.Count > 0)
				{
					return Convert.ToString(token.Tables[0].Rows[0]["TempAuthenticationToken"]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetTempAuthenticationToken  {0} Error ", idAppUser), ex));

			}

			return null;
		}

		public List<MassEmailCampaign> GetMassEmails()
		{
			return CampaignController.GetMassEmailCampaign(IdAccountGroup, IdAccount, UserType == UserType.Broker? null : IdUser);
		}

		public List<DripMarketingCampaign> GetDripMarketingCampaigns()
		{
			return CampaignController.GetDripMarketingCampaigns(IdAccountGroup, IdAccount, UserType == UserType.Broker? null : IdUser);
		}

		public List<CampaignStats> GetMassEmailUserStatusDetail(int idCampaign)
		{
			return CampaignController.GetMassEmailUserStatusDetail(idCampaign, Token);
		}

		public KeyValuePair<long, List<Listing>> GetOpenHouseListings()
		{
			return ListingController.GetOpenHouseListings(Website, IdAccount, IdAccountGroup);
		}

		public List<Contact> GetShowingAgents()
		{
			return ContactController.GetShowingAgents(IdAccount, IdAccountGroup);
		}

		public LeadReferralInfo GetLeadReferralInfo(int idReferall)
		{
			return LeadController.GetLeadReferralInfo(idReferall, IdAppUser);
		}

		public bool DeleteLeadReferral(int idReferall)
		{
			return LeadController.DeleteLeadReferral(idReferall, IdAppUser);
		}

		public FilteredTableSearchResult GetLeadReferrals(int referralType, DateTime? start = null, DateTime? end = null,
			string service = null, int recordsFrom = 0, int? recordsTo = null, string searchTerm = null, string orderBy = "Date",
			bool orderAscending = true)
		{
			return LeadController.GetLeadReferrals(referralType, IdAppUser, start, end, service, recordsFrom, recordsTo,
				searchTerm, orderBy, orderAscending);
		}

		public List<Showing> GetAllShowings()
		{
			return ListingController.GetAllShowings(IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
		}

		public List<UploadedFile> GetFiles(int idFileType, string tag = null)
		{
			return FileController.GetFiles(idFileType, tag, IdAccount, IdAccountGroup, UserType == UserType.Agent  ? IdUser : null);
		}

		public List<string> GetFileTag(int idFileType)
		{
			return FileController.GetFileTag(idFileType, IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
		}

		public List<ReportConfig> GetReports()
		{
			return ReportController.GetReports(Token);
		}

		public List<UploadedProtectedFile> GetProtectedFiles(string idSource, int idFileType)
		{
			return FileController.GetProtectedFiles(Token , idSource, idFileType);
		}

		public List<CalendarEvent> GetCalendarEvents(string idListing = null)
		{
			return CalendarController.GetEvents(IdAppUser, IdAccountGroup, IdAccount, UserType == UserType.Agent ? IdUser : null, idListing);
		}

		public List<RecurringEvent> GetRecurringEvents()
		{
			return CalendarController.GetRecurringEvents(IdAccountGroup, IdAccount, UserType == UserType.Agent ? IdUser : null);
		}

		public RecurringEvent GetRecurringEventById(int idRecurringEvent)
		{
			return CalendarController.GetRecurringEventById(idRecurringEvent, Token);
		}

		public List<FollowUpLead> GetFollowUpLeads()
		{
			return LeadController.GetFollowUpLeads(IdAccountGroup, IdAccount, UserType == UserType.Agent ? IdUser : null);
		}

		public List<AODAssistantAvailability> AODAssistantAvailabilityCalendar() 
		{
			return ProjectTaskController.AODAssistantAvailabilityCalendar(IdAppUser);
		}
		
		public List<AODAssistant> GetAvalableAssistants(List<AODTaskRequest> taskRequests) 
		{
			return ProjectTaskController.GetAvailableAssistants(taskRequests, IdAppUser);
		}
		public List<AODTaskType> GetAODTaskType() 
		{
			return ProjectTaskController.GetAODTaskType(Token);
		}

		public List<AppUserInfo> GetAEProjectUsers()
		{
			return ProjectTaskController.GetAEAppUsers(IdAccount, IdAccountGroup);
		}

		public List<AODAssistantAvailability> GetAssistantAvailabilityCalendarAdminView()
		{
			return ProjectTaskController.GetAssistantAvailabilityCalendarAdminView(IdAppUser);
		}

		public List<ProjectTask> GetProjectTasks(int? idTaskTypeGroup, string idTaskType = null, string idListing = null, int? status = null,
			bool? excludeClosedTasks = false)
		{
			return ProjectTaskController.GetProjectTasks(IdAppUser, idTaskTypeGroup, idTaskType, idListing, status, excludeClosedTasks);
		}

		public List<ProjectTask> GetPMPTasks(string idListing = null, int? status = null, bool? excludeClosedTasks = false)
		{
			return ProjectTaskController.GetPMPTasks(IdAppUser, idListing, status, excludeClosedTasks);
		}

		public List<PMPDesigner> PMPGetDesigners()
		{
			return ProjectTaskController.PMPGetDesigners(IdAppUser);
		}

		public int PMPGetDesignerAvailabilityStatus()
		{
			return ProjectTaskController.PMPGetDesignerAvailabilityStatus(IdAppUser);
		}

		public int PMPSetDesignerAvailabilityStatus(int idAvailabilityStatus)
		{
			return ProjectTaskController.PMPSetDesignerAvailabilityStatus(IdAppUser, idAvailabilityStatus);
		}

		public List<PMPService> PMPGetServices()
		{
			return ProjectTaskController.PMPGetServices(IdAppUser);
		}

		public List<PMPAvaialability> PMPGetAvailabilityStatuses()
		{
			return ProjectTaskController.PMPGetAvailabilityStatuses(IdAppUser);
		}

		public string DeleteProjectTask(int idTask)
		{
			return ProjectTaskController.DeleteProjectTask(IdAppUser, idTask);
		}	  

		public List<Template> GetTemplates(int idType = 20)
		{
			return TemplateController.GetTemplates(IdAccount, IdAccountGroup, idType, UserType == UserType.Agent? IdUser:null);
		}

		public List<KeyValuePair<string, int>> GetEmailTemplateGroups()
		{
			return TemplateController.GetEmailTemplateGroups(IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
		}

		public Template GetTemplate(int id)
		{
			return TemplateController.GetTemplate(id, Token);
		}

		public KeyValuePair<long, List<Listing>> GetOfflineListings()
		{
			return ListingController.GetOfflineListings(Website, Configuration.GetBool("enableLocalCurrency"));
		}

		public KeyValuePair<long, List<Listing>> GetFilteredListings(ActionParams parameters,
			ListingFilterType filterType = ListingFilterType.All, Pipeline pipeline = Pipeline.ActiveListings)
		{
			var usePriceLocal = Configuration.GetBool("enableLocalCurrency");

			if (filterType == ListingFilterType.AgentListings)
			{
				return ListingController.GetFilteredListings(IdAccount, IdAccountGroup, Website, parameters,
					UserType == UserType.Agent ? IdUser : null, UserType == UserType.Broker, false, usePriceLocal, pipeline);
			}

			if (filterType == ListingFilterType.AgentSoldListings)
			{
				return ListingController.GetFilteredListings(IdAccount, IdAccountGroup, Website, parameters,
					UserType == UserType.Agent ? IdUser : null, UserType == UserType.Broker, true, usePriceLocal, pipeline);
			}

			if (filterType == ListingFilterType.CompanyListings)
			{
				return ListingController.GetFilteredListings(IdAccount, IdAccountGroup, Website, parameters, null, true,
					UsePriceLocal: usePriceLocal, Pipeline: pipeline);
			}

			return ListingController.GetFilteredListings(IdAccount, IdAccountGroup, Website, parameters,
				UsePriceLocal: usePriceLocal, Pipeline: pipeline);
		}

        public KeyValuePair<long, List<Listing>> GetExpiredListings(ActionParams parameters)
		{
            var addressDisplay = parameters.GetString("addressDisplay");
            if (string.IsNullOrEmpty(addressDisplay) && !Configuration.GetBool("enableExpiredListingsOnLoad"))
            {
                return new KeyValuePair<long, List<Listing>>(0, new List<Listing>());
            }

            string idOffice = null;
            string idAgent = null;
            var loadedDaysAgo = 7;

            if(parameters.Exists("loadedDaysAgo") && parameters.GetInt("loadedDaysAgo") >= 0)
            {
                loadedDaysAgo = parameters.GetInt("loadedDaysAgo");
            }

            if (parameters.Exists("showExclusive") && parameters.GetBool("showExclusive"))
            {
                if (UserType == UserType.Agent) 
				{
                    idAgent = IdUser;
                    idOffice = IdAccount.ToString();
                } 
				else 
				{
                    // broker or virtual
                    idOffice = IdAccount == 0 ? string.Join(",", Offices.Select(officeInfo => officeInfo.IdAccount).ToArray()) : IdAccount.ToString();
                }
            }            
           
            return ListingController.GetExpiredListings(Website, addressDisplay, idOffice, idAgent, loadedDaysAgo, Configuration.GetBool("enableLocalCurrency"));            
		}

		public List<Listing> GetPocketListings()
		{
			return ListingController.GetPocketListings(IdAccountGroup, IdAccount);
		}

		public int ConvertPortfolioUserToLead(int idUser)
		{
			return LeadController.ConvertPortfolioUserToLead(idUser, Website, IdAccount, IdAccountGroup);
		}

		public List<KeyValuePair<string, int>> GetLatestLeadCount(int mode, string idAgent = null)
		{
			var id = idAgent ?? (UserType == UserType.Agent ? IdUser : null);
			return LeadController.GetLatestLeadCount(IdAccount, IdAccountGroup, mode, id);
		}

		public List<KeyValuePair<string, int>> GetLatestActivityCount(int mode, int idActivityType, string idAgent = null)
		{
			var id = idAgent ?? (UserType == UserType.Agent ? IdUser : null);
			return LeadController.GetLatestActivityCount(IdAccount, IdAccountGroup, mode, idActivityType, id);
		}

		public List<ActivitySummary> GetAgentActivitySummary(int timeUnit, string idTeam, int idLeadStatus)
		{
			return LeadController.GetAgentActivitySummary(IdAccountGroup, IdAccount,
				UserType == UserType.Broker ? null : IdUser, timeUnit, idTeam, idLeadStatus);
		}

		public List<KeyValuePair<string, int>> GetLeadStatusCount(string idAgent = null)
		{
			var id = idAgent ?? (UserType == UserType.Agent ? IdUser : null);
			return LeadController.GetLeadStatusCount(IdAccountGroup, IdAccount, id);
		}

		public List<KeyValuePair<string, int>> GetTagCount()
		{
			return ContactController.GetContactTagsCount(IdAccount, IdAccountGroup,
				UserType == UserType.Broker ? null : IdUser);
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
			var allActivities = LeadController.GetAllActivityType(IdAccountGroup, IdAccount,
				UserType == UserType.Broker ? null : IdUser);

			return
				allActivities.Where(a => a.AllowLogActivity).Select(
					a => new KeyValuePair<string, int>(a.Description, a.Type)).ToList();
		}


		public List<ActivityType> GetAllActivityType(int? idTeam = null)
		{
			return LeadController.GetAllActivityType(IdAccountGroup, IdAccount, UserType == UserType.Broker ? null : IdUser,
				idTeam);
		}

		public List<Deal> GetDeals()
		{
			return DealController.GetDeals(IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null, Website);
		}

		public Deal GetDeal(int idDeal)
		{
			return DealController.GetDeal(idDeal, Website, Token);
		}

		public ProcessActionResult GetLatestLeadMessage(int recordCount)
		{
			return LeadController.GetLatestLeadMessage(IdAccountGroup, Website, IdAccount, recordCount,
				UserType == UserType.Agent ? IdUser : null);
		}

		public Listing GetExpiredListing(string idListing)
		{
			return ListingController.GetExpiredListing(idListing, Website, Configuration.GetBool("enableLocalCurrency"));
		}

		public Listing GetListing(string idListing)
		{
			return ListingController.GetListing(idListing, Website, UsePriceLocal: Configuration.GetBool("enableLocalCurrency"));
		}

		public Listing GetOfflineListing(string idListing)
		{
			return ListingController.GetOfflineListing(idListing, Website, Configuration.GetBool("enableLocalCurrency"));
		}

		public Listing GetListingByIdMLS(string idMls, Pipeline pipelineInfo = Pipeline.ActiveListings)
		{
			return ListingController.GetListingByIdMLS(idMls, Website, pipelineInfo);
		}

		public Listing GetPocketListing(int idListing)
		{
			return ListingController.GetPocketListing(idListing, Token);
		}

		public List<Listing> GetListingsByIds(string ids)
		{
			return ListingController.GetListingsByIds(ids, Website);
		}

		public List<ListingSearchCampaign> GetListingSearches()
		{
			return CampaignController.GetListingSearches(IdAccount, IdAccountGroup, UserType == UserType.Agent ? IdUser : null);
		}

		public ListingSearchCampaign GetListingSearch(int id)
		{
			return CampaignController.GetListingSearchById(id, Token);
		}

		public List<DripMarketingWorkflow> GetDripMarketingWorkflows(int idCampaignType = (int) CampaignType.DripMarketing)
		{
			return CampaignController.GetDripMarketingWorkflows(idCampaignType, IdAccount, IdAccountGroup,
				UserType == UserType.Agent ? IdUser : null);
		}

		public List<EventTemplateAssociation> GetEventTemplateAssociations()
		{
			return TemplateController.GetEventTemplateAssociations(IdAccount, IdAccountGroup);
		}

		public Contact GetContact(int idContact)
		{
			return ContactController.GetContact(idContact, Token,
				Configuration.GetBool("allowAgentAccessBrokerContacts") ? "Y" : "N");
		}

		public ServiceProvider GetServiceProvider(int idServiceProvider)
		{
			return ServiceProviderController.GetServiceProvider(idServiceProvider, Token);
		}

		public List<string> GetPredefinedTagValues()
		{
			return ContactController.GetPredefinedTagValues(IdAccount, IdAccountGroup);
		}

		public List<ContactGroup> GetContactGroups(string IdAgent = null)
		{
			return ContactController.GetContactGroups(UserType==UserType.Broker?IdAgent:IdUser, IdAccount, IdAccountGroup);
		}

		public List<Theme> GetThemes(string section)
		{
			return TemplateController.GetThemes(IdAccount, IdAccountGroup, section);
		}

		#endregion

		#region ProcessAction

		public ProcessActionResult ProcessAction(PageAction action, ActionParams actionParameters)
		{
			try
			{
				bool status = false;
				string message;

				// get campaign type from call
				var campaignTypeId = actionParameters.GetInt("campaigntype");
				var campaignType = Enum.IsDefined(typeof(CampaignType), campaignTypeId) ? (CampaignType)campaignTypeId : CampaignType.ListingSearch;

				switch (action)
				{
					#region AppendAEProjectLog

					case PageAction.AppendAEProjectLog:
					{
						var appended = AEProjectController.AppendAEProjectLog(IdAppUser, actionParameters.GetInt("IdAEProject"),
							actionParameters.GetString("Description"),
							actionParameters.GetInt("TimeSpent"),
							actionParameters.GetString("InteractionVia"),
							actionParameters.GetInt("ProjectValue"),
							actionParameters.GetString("ProjectFiles"),
							actionParameters.GetString("ProjectUrls"),
							actionParameters.GetString("Category"),
							actionParameters.GetString("IdAgents"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetInt("Rating"),
							actionParameters.GetString("Comments"),
							actionParameters.Exists("IsCharged") ? "Y" : "N",
							actionParameters.Exists("ShowOnListingReport") ? "Y" : "N");

						return new ProcessActionResult
						{
							Status = appended,
							Message = appended ? "AE Project Log Success" : "Error logging AE Project"
						};
					}

					#endregion

					#region Create RsvpEvent

					case PageAction.CreateRsvpEvent:
					{
						var idRsvpEvent = CalendarController.AddRsvpEvent(IdAccountGroup,
							IdAccount,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y" ? 'Y' : 'N')
								: 'N',
							!actionParameters.Exists("ParticipantLimit")
								? 0
								: actionParameters.GetInt("ParticipantLimit"));
						if (idRsvpEvent > 0)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "New RSVP Event is added" : "Error creating RSVP Event",
							Data = new {idRsvpEvent = idRsvpEvent}
						};
					}

					#endregion

					#region Update RsvpEvent

					case PageAction.UpdateRsvpEvent:
					{
						status = CalendarController.UpdateRsvpEvent(
							actionParameters.GetInt("idRsvpEvent"),
							actionParameters.GetString("name"),
							actionParameters.GetString("description"),
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? "Y"
									: "N")
								: null,
							actionParameters.GetInt("ParticipantLimit"),
							actionParameters.GetString("Active"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating RSVP event" : "Error updating RSVP event"
						};

					}

					#endregion

					#region Case CreateTeam

					case PageAction.CreateTeam:
					{
						var idTeam = TeamController.CreateTeam(IdAccountGroup,
							IdAccount,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("IdAgentList"),
							actionParameters.GetString("IdAgentTeamLeaderList"));

						if (idTeam == -1)
						{
							return new ProcessActionResult
							{
								Data = null,
								Status = false
							};

						}

						return new ProcessActionResult
						{
							Data = new
							{
								idTeam = idTeam
							},
							Status = true
						};
					}

					#endregion

					#region Case UpdateTeam

					case PageAction.UpdateTeam:
					{
						status = TeamController.UpdateAgentTeam(actionParameters.GetInt("IdTeam"),
							actionParameters.GetString("Name"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("IdAgentList"),
							actionParameters.GetString("IdAgentTeamLeaderList"),
							actionParameters.GetString("Active"));

						return new ProcessActionResult
						{
							Data = null,
							Status = status,
							Message = status ? "Error Updating Team" : "Success Updating Team"
						};
					}

					#endregion

					#region Case DeleteTeam

					case PageAction.DeleteTeam:
					{
						status = TeamController.DeleteTeam(actionParameters.GetInt("IdTeam"));
						return new ProcessActionResult
						{
							Data = null,
							Status = status,
							Message = status ? "Error Deleting Team" : "Success Deleting Team"
						};
					}

					#endregion

					#region Case AddServiceProvider

					case PageAction.AddServiceProvider:
					{
						string strerror;

						var kvpStatus = ServiceProviderController.AddServiceProvider(actionParameters.GetInt("IdServiceProviderCategory"),
							IdAccount,
							IdAccountGroup,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("Company"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("Tag"));

						if (kvpStatus.Key > -1)
						{
							status = true;
							strerror = "";

						}
						else
						{
							strerror = kvpStatus.Value;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = strerror
						};
					}

					#endregion

					#region Case ReviewServiceProvider

					case PageAction.ReviewServiceProvider:
					{
						status = ServiceProviderController.ReviewServiceProvider(
							actionParameters.GetInt("IdServiceProvider"),
							IdUser,
							actionParameters.GetInt("Rating"),
							actionParameters.GetString("Comments"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Reviewing Service Provider"
						};
					}

					#endregion

					#region Case UpdateServiceProvider

					case PageAction.UpdateServiceProvider:
					{
						status = ServiceProviderController.UpdateServiceProvider(IdAppUser, actionParameters.GetInt("IdServiceProvider"),
							actionParameters.GetInt("IdServiceProviderCategory"),
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("Company"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("Tag"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success Updating Service Provider" : "Error Updating Service Provider",
							Data = new {serviceProvider = status ? GetServiceProvider(actionParameters.GetInt("IdServiceProvider")) : null}
						};
					}

					#endregion

					#region Case DeleteServiceProvider

					case PageAction.DeleteServiceProvider:
					{
						status = ServiceProviderController.DeleteServiceProvider(actionParameters.GetInt("IdServiceProvider"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success Deleting Service Provider" : "Error Deleting Service Provider"
						};
					}

					#endregion

					#region Case AddPocketListing

					case PageAction.AddPocketListing:
					{
						var idListing = ListingController.AddPocketListing(actionParameters.GetString("listinginfo"),
							IdAccountGroup, IdAccount,
							UserType == UserType.Broker ? null : IdUser);
						status = idListing != -1;

						return new ProcessActionResult
						{
							Status = status,
							Data = idListing,
							Message = status ? "" : "Error Adding Pocket Listing"
						};
					}

					#endregion

					#region Case UpdatePocketListing

					case PageAction.UpdatePocketListing:
					{
						status = ListingController.UpdatePocketListing(actionParameters.GetInt("idlisting"), Token,
							actionParameters.GetString("listinginfo"), actionParameters.GetString("active"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "" : "Error Updating Pocket Listing"
						};
					}

					#endregion

					#region Case UpdateCampaign - Name, Frequency, Status, Filters

					case PageAction.UpdateLeadCampaign:
					{
						status = CampaignController.UpdateLeadCampaign(actionParameters.GetInt("idcampaign"),
							actionParameters.GetInt("idlead"),
							campaignType,
							actionParameters.GetString("name"),
							Convert.ToInt32(actionParameters.GetString("frequency")));
						//ListingSearchCampaign campaign = GetListingSearch(actionParameters.GetInt("idcampaign");
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Campaign  has been updated successfully"
									: "Error Updating Campaign "
						};
					}

					case PageAction.UpdateCampaignName:
					{
						status = CampaignController.UpdateCampaignName(actionParameters.GetInt("pk"), campaignType,
							actionParameters.GetString("value"));
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Campaign name has been updated successfully"
									: "Error Updating Campaign Name",
							Data = new {id = actionParameters.GetInt("pk")}
						};
					}

					case PageAction.CreateDripMarketingWorkflow:
					{
						var iddripmarketingworkflow =
							CampaignController.CreateDripMarketingWorkflow(actionParameters.GetString("Name"),
								actionParameters.GetString("Description"),
								actionParameters.GetIntOrNull(
									"IdDripMarketingWorkflow"), IdAccount,
								IdAccountGroup,
								UserType == UserType.Agent ? IdUser : null,
								FixedDate: actionParameters.Exists("FixedDate") ? actionParameters.GetString("FixedDate") : "N");
						var success = iddripmarketingworkflow > 0;

						return new ProcessActionResult
						{
							Status = success,
							Data = new {id = iddripmarketingworkflow},
							Message = success ? "Success Creating Drip Workflow" : "Error Creating Drip Workflow"
						};
					}

					case PageAction.UpdateDripMarketingWorkflow:
					{
						var updateDripWorkflowStatus =
							CampaignController.UpdateDripMarketingWorkflow(actionParameters.GetInt("IdDripMarketingWorkflow"),
								actionParameters.GetString("Name"),
								actionParameters.GetString("Description"),
								Token,
								actionParameters.Exists("FixedDate") ? (actionParameters.GetString("FixedDate") == "Y" ? 'Y' : 'N') : 'N');

						return new ProcessActionResult
						{
							Status = updateDripWorkflowStatus,
							Message = updateDripWorkflowStatus ? "Success Updating Drip Workflow" : "Error Updating Drip Workflow"
						};
					}

					case PageAction.CreateDripMarketingWorkflowTask:
					{
						var idDripMarketingWorkflowTask = CampaignController.CreateDripMarketingWorkflowTask(Token,
							actionParameters.GetInt("IdDripMarketingWorkflow"),
							actionParameters.GetInt("TaskType"),
							actionParameters.Exists("DelayUnit") ? actionParameters.GetInt("DelayUnit") : -1,
							actionParameters.Exists("DelayValue") ? actionParameters.GetInt("DelayValue") : -1,
							actionParameters.GetString("ScheduledDate"),
							actionParameters.GetString("WorkflowTaskDescription"),
							actionParameters.GetString("Email_Subject"),
							actionParameters.GetString("Email_Body"),
							actionParameters.GetString("CalendarEvent_Title"),
							actionParameters.GetString("CalendarEvent_Description"));

						return new ProcessActionResult
						{
							Status = idDripMarketingWorkflowTask > 0,
							Data = new {id = idDripMarketingWorkflowTask},
							Message =
								idDripMarketingWorkflowTask > 0 ? "Success Creating Drip Workflow Task" : "Error Creating Drip Workflow Task"
						};
					}

					case PageAction.UpdateDripMarketingWorkflowTask:
					{
						var statusUpdateTask = CampaignController.UpdateDripMarketingWorkflowTask(Token,
							actionParameters.GetInt("IdDripMarketingWorkflow"),
							actionParameters.GetInt("IdDripMarketingWorkflowTask"),
							actionParameters.GetInt("TaskType"),
							actionParameters.Exists("DelayUnit") ? actionParameters.GetInt("DelayUnit") : -1,
							actionParameters.Exists("DelayValue") ? actionParameters.GetInt("DelayValue") : -1,
							actionParameters.GetString("ScheduledDate"),
							actionParameters.GetString("WorkflowTaskDescription"),
							actionParameters.GetString("Email_Subject"),
							actionParameters.GetString("Email_Body"),
							actionParameters.GetString("CalendarEvent_Title"),
							actionParameters.GetString("CalendarEvent_Description"));

						return new ProcessActionResult
						{
							Status = statusUpdateTask,
							Data = null,
							Message = statusUpdateTask ? "Success Updating Drip Workflow Task" : "Error Updating Drip Workflow Task"
						};
					}

					case PageAction.UpdateCampaignFrequency:
					{
						status = CampaignController.UpdateFrequency(actionParameters.GetInt("pk"),
							Convert.ToInt32(actionParameters.GetString("value")));
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Campaign frequency has been updated successfully"
									: "Error Updating Campaign Frequency"
						};
					}

					case PageAction.UpdateCampaignStatus:
					{
						status = CampaignController.UpdateCampaignStatus(actionParameters.GetInt("idcampaign"), campaignType,
							actionParameters.GetBool("status"),
							actionParameters.Exists("reset") && actionParameters.GetBool("reset"));
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Campaign status has been updated successfully"
									: "Error Updating Campaign Status"
						};
					}

					#endregion

					#region UpdateCampaignFilters

					case PageAction.UpdateCampaignFilters:
					{
						var searchlookup =
							EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);
						var searchPropertyTypes = "";
						var searchLifeStyles = "";
						var searchChannel = "";
						var searchIdregion = "";
						var openHouse = "";
						var datasource = "";

						var searchlotacreage = "";
						var searchparking = "";

						var searchIdRegionCounty = "";
						var searchKeyword = "";
						var searchAddress = "";

						string searchInterface;

						var searchPriceMax = string.IsNullOrEmpty(actionParameters.GetString("pricemax"))
							? "999000000"
							: actionParameters.GetString("pricemax");
						var searchPriceMin = string.IsNullOrEmpty(actionParameters.GetString("pricemin"))
							? "0"
							: actionParameters.GetString("pricemin");
						var searchBeds = string.IsNullOrEmpty(actionParameters.GetString("beds"))
							? ""
							: actionParameters.GetString("beds");
						var searchBaths = string.IsNullOrEmpty(actionParameters.GetString("baths"))
							? ""
							: actionParameters.GetString("baths");

						if (!string.IsNullOrEmpty(actionParameters.GetString("keyword")))
						{
							searchInterface = string.IsNullOrEmpty(actionParameters.GetString("si"))
								? "address"
								: actionParameters.GetString("si");
							if (searchInterface == "address")
							{
								searchAddress = actionParameters.GetString("keyword");
							}
							else if (searchInterface == "keyword")
							{
								searchKeyword = actionParameters.GetString("keyword");
							}
						}

						var searchFilters = string.IsNullOrEmpty(actionParameters.GetString("filters"))
							? "{}"
							: actionParameters.GetString("filters");

						if (!string.IsNullOrEmpty(actionParameters.GetString("openhouse")))
						{
							//lookup for selected values
							var openhouse = searchlookup["Open_House"];
							var kvOpenHouse =
								openhouse.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("openhouse"));
							openHouse = kvOpenHouse.Equals(default(KeyValuePair<string, string>))
								? ""
								: kvOpenHouse.Key;
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("datasourcetype")))
						{
							//lookup for selected values
							var dstype = searchlookup["DataSourceType"];
							var kvDsType =
								dstype.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("datasourcetype"));
							datasource = kvDsType.Equals(default(KeyValuePair<string, string>)) ? "" : kvDsType.Key;
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("lotacreage")))
						{
							//lookup for selected values
							var dsLa = searchlookup["Lot_Acreage"];
							var kvLotAcreage =
								dsLa.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("lotacreage"));
							searchlotacreage = kvLotAcreage.Equals(default(KeyValuePair<string, string>)) ? "" : kvLotAcreage.Key;
						}
						if (!string.IsNullOrEmpty(actionParameters.GetString("parking")))
						{
							//lookup for selected values
							var arrParking = actionParameters.GetString("parking").Split(',');
							var parkings = searchlookup["Parking"];
							searchparking = string.Join(",",
								parkings.Where(
									kvp => arrParking.Contains(kvp.Value.Split('|')[0])).
									Select(kvp => kvp.Key).Distinct().ToArray());
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("propertytype")))
						{
							//lookup for selected values
							var arrTypes = actionParameters.GetString("propertytype").Split(',');
							var proptypes = searchlookup["PropertyType"];
							searchPropertyTypes = string.Join(",",
								proptypes.Where(
									kvp => arrTypes.Contains(kvp.Value.Split('|')[0])).
									Select(kvp => kvp.Key).Distinct().ToArray());
						}
						if (!string.IsNullOrEmpty(actionParameters.GetString("lifestyle")))
						{
							//lookup for selected values
							var arrStyles = actionParameters.GetString("lifestyle").Split(',');
							var lifestyles = searchlookup["LifeStyle"];
							searchLifeStyles = string.Join(",",
								lifestyles.Where(
									kvp => arrStyles.Contains(kvp.Value.Split('|')[0])).
									Select(kvp => kvp.Key).Distinct().ToArray());
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("channel")))
						{
							//lookup for selected values
							var channels = searchlookup["Channel"];
							var kvChannel =
								channels.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("channel"));
							searchChannel = kvChannel.Equals(default(KeyValuePair<string, string>))
								? ""
								: kvChannel.Key;
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("location")))
						{
							var loc = actionParameters.GetString("location");
							if (loc.Contains(","))
							{
								var locations = actionParameters.GetString("location").Split(',');
								var locs = locations.Select(l => l.Split(':')[1]).ToArray();
								searchIdregion = string.Join(",", locs);
							}
							else
							{
								var arr = loc.Split(':');
								searchIdregion = arr.Length > 1 ? loc.Split(':')[1] : loc;
							}

						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("areas")))
						{
							var county = actionParameters.GetString("areas");
							if (county.Contains(","))
							{
								var counties = actionParameters.GetString("areas").Split(',');
								var c = counties.Select(l => l.Split(':')[1]).ToArray();
								searchIdRegionCounty = string.Join(",", c);
							}
							else
							{
								searchIdRegionCounty = county.Split(':')[1];
							}
						}

						var searchregions = new List<string> {searchIdregion, searchIdRegionCounty};
						searchIdregion = string.Join(",", searchregions.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToArray());


						status = CampaignController.UpdateFilters(actionParameters.GetInt("idcampaign"), searchIdregion, searchAddress,
							searchKeyword, searchPropertyTypes, searchLifeStyles,
							searchChannel, openHouse, datasource,
							Convert.ToInt32(searchBeds),
							Convert.ToInt32(searchBaths), searchPriceMin,
							searchPriceMax, searchparking, searchlotacreage, searchFilters);

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Campaign filters have been updated successfully"
									: "Error Updating Campaign Filters"
						};
					}

					#endregion

					#region Case AddLeadCampaign

					case PageAction.AddLeadCampaign:
					{
						var lookup =
							EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);

						var propertyTypes = "";
						var oHouse = "";
						var datasourcetype = "";
						var parking = "";
						var lotacreage = "";
						var lifeStyles = "";
						var channel = "";
						var idregion = "";
						var idregioncounty = "";
						var sKeyword = "";
						var sAddress = "";
						var priceMax = string.IsNullOrEmpty(actionParameters.GetString("pricemax"))
							? ""
							: actionParameters.GetString("pricemax");
						var priceMin = string.IsNullOrEmpty(actionParameters.GetString("pricemin"))
							? ""
							: actionParameters.GetString("pricemin");
						var beds = string.IsNullOrEmpty(actionParameters.GetString("beds"))
							? ""
							: actionParameters.GetString("beds");
						var baths = string.IsNullOrEmpty(actionParameters.GetString("baths"))
							? ""
							: actionParameters.GetString("baths");
						var keyword = string.IsNullOrEmpty(actionParameters.GetString("keyword"))
							? ""
							: actionParameters.GetString("keyword");

						if (!string.IsNullOrEmpty(keyword))
						{
							var sInterface = string.IsNullOrEmpty(actionParameters.GetString("si"))
								? "address"
								: actionParameters.GetString("si");
							if (sInterface == "address")
							{
								sAddress = keyword;
							}
							else if (sInterface == "keyword")
							{
								sKeyword = keyword;
							}
						}

						var serializedFilters = string.IsNullOrEmpty(actionParameters.GetString("filters"))
							? "{}"
							: actionParameters.GetString("filters");

						if (!string.IsNullOrEmpty(actionParameters.GetString("openhouse")))
						{
							//lookup for selected values
							var openhouse = lookup["Open_House"];
							var kvOpenHouse =
								openhouse.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("openhouse"));
							oHouse = kvOpenHouse.Equals(default(KeyValuePair<string, string>)) ? "" : kvOpenHouse.Key;
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("lotacreage")))
						{
							//lookup for selected values
							var dsLa = lookup["Lot_Acreage"];
							var kvLotAcreage =
								dsLa.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("lotacreage"));
							lotacreage = kvLotAcreage.Equals(default(KeyValuePair<string, string>)) ? "" : kvLotAcreage.Key;
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("parking")))
						{
							var arrParking = actionParameters.GetString("parking").Split(',');
							var parkings = lookup["Parking"];
							parking = string.Join(",",
								parkings.Where(
									kvp => arrParking.Contains(kvp.Value.Split('|')[0])).
									Select(kvp => kvp.Key).Distinct().ToArray());
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("datasourcetype")))
						{
							//lookup for selected values
							var dataSource = lookup["DataSourceType"];
							var kvDataSource =
								dataSource.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("datasourcetype"));
							datasourcetype = kvDataSource.Equals(default(KeyValuePair<string, string>))
								? ""
								: kvDataSource.Key;
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("propertytype")))
						{
							//lookup for selected values
							var arrTypes = actionParameters.GetString("propertytype").Split(',');
							var proptypes = lookup["PropertyType"];
							propertyTypes = string.Join(",",
								proptypes.Where(
									kvp => arrTypes.Contains(kvp.Value.Split('|')[0])).Select(
										kvp => kvp.Key).Distinct().ToArray());
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("lifestyle")))
						{
							//lookup for selected values
							var arrStyles = actionParameters.GetString("lifestyle").Split(',');
							var lifestyles = lookup["LifeStyle"];
							lifeStyles = string.Join(",",
								lifestyles.Where(kvp => arrStyles.Contains(kvp.Value.Split('|')[0]))
									.Select(kvp => kvp.Key).Distinct().ToArray());
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("channel")))
						{
							//lookup for selected values
							var channels = lookup["Channel"];
							var kvChannel =
								channels.FirstOrDefault(
									kvp => kvp.Value.Split('|')[0] == actionParameters.GetString("channel"));
							channel = kvChannel.Equals(default(KeyValuePair<string, string>)) ? "" : kvChannel.Key;
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("location")))
						{
							var loc = actionParameters.GetString("location");
							if (loc.Contains(","))
							{
								var locations = actionParameters.GetString("location").Split(',');
								var locs = locations.Select(l => l.Split(':')[1]).ToArray();
								idregion = string.Join(",", locs);
							}
							else
							{
								idregion = loc.Split(':')[1];
							}
						}

						if (!string.IsNullOrEmpty(actionParameters.GetString("areas")))
						{
							var county = actionParameters.GetString("areas");
							if (county.Contains(","))
							{
								var counties = actionParameters.GetString("areas").Split(',');
								var c = counties.Select(l => l.Split(':')[1]).ToArray();
								idregioncounty = string.Join(",", c);
							}
							else
							{
								idregioncounty = county.Split(':')[1];
							}
						}

						var regions = new List<string> {idregion, idregioncounty};
						idregion = string.Join(",", regions.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToArray());

						var idCampaign = CampaignController.AddLeadCompaign(IdAccount, IdAccountGroup, actionParameters.GetInt("idlead"),
							IdUser,
							actionParameters.GetString("name"),
							actionParameters.GetInt("mode"), propertyTypes, lifeStyles,
							channel, oHouse, datasourcetype,
							idregion, priceMax, priceMin, beds, baths, sAddress,
							sKeyword,
							parking, lotacreage,
							serializedFilters);
						status = idCampaign > 0;
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "" : "Error Adding Campaign",
							Data = new {IdCampaign = idCampaign}
						};
					}

					#endregion

					#region Case UpdateDripMarketingCampaign:

					case PageAction.UpdateDripMarketingCampaign:
					{
						status = CampaignController.UpdateDripMarketingCampaign(
							actionParameters.GetInt("IdDripEmail"),
							actionParameters.GetString("Subject"),
							actionParameters.GetString("Body"),
							actionParameters.GetString("ProcessStatus"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Updating Campaign"
						};
					}

					#endregion

					#region Case AddDripMarketingCampaignRecipients

					case PageAction.AddDripMarketingCampaignRecipients:
					{
						var dtype = actionParameters.Exists("type")
							? actionParameters.GetInt("type")
							: (int) CampaignType.DripMarketing;

						var idleads = actionParameters.GetString("idleads");

						if (!string.IsNullOrEmpty(idleads))
						{
							var leads = idleads.Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries);
							foreach (var idlead in leads)
							{
								status = CampaignController.AddDripMarketingCampaign(IdAppUser, Convert.ToInt32(idlead),
									actionParameters.GetInt("dripmarketingworkflow"),
									IdUser,
									actionParameters.GetString("StartDate"),
									actionParameters.GetString("IdListing"),
									IdAccount,
									IdAccountGroup,
									UserType == UserType.Broker ? "" : IdUser,
									dtype);
							}

							return new ProcessActionResult
							{
								Status = status,
								Message =
									status ? "" : "Error Adding Some of the selected recipients"
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Error Adding Recipients"
							};
						}
					}

					#endregion

					#region Case AddDripMarketingCampaign

					case PageAction.AddDripMarketingCampaign:
					{
						var driptype = actionParameters.Exists("type")
							? actionParameters.GetInt("type")
							: (int) CampaignType.DripMarketing;

						status = CampaignController.AddDripMarketingCampaign(IdAppUser, actionParameters.GetInt("idlead"),
							actionParameters.GetInt("dripmarketingworkflow"),
							IdUser,
							actionParameters.GetString("StartDate"),
							actionParameters.GetString("IdListing"),
							IdAccount,
							IdAccountGroup,
							UserType == UserType.Broker ? "" : IdUser,
							driptype);

						List<DripMarketingCampaign> dripMarketing = null;
						if (status)
						{
							if (driptype == (int) CampaignType.DripMarketing)
							{
								dripMarketing = CampaignController.GetDripMarketingCampaignsByIdLead(actionParameters.GetInt("idlead"), Token);
							}
							else if (driptype == (int) CampaignType.ListingDripWorkflow)
							{
								dripMarketing =
									CampaignController.GetDripMarketingCampaignsByIdListing(
										actionParameters.GetString("IdListing"), Token);
							}
						}

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "" : "Error Adding Campaign",
							Data = new {DripCampaigns = status ? dripMarketing : null}
						};
					}

					#endregion

					#region Case UpdateProfile

					case PageAction.UpdateProfile:
					{
						var appUser = AuthenticationManager.UpdateAppUser(Email, actionParameters.GetString("password"),
							actionParameters.GetString("facebookurl"),
							actionParameters.GetString("twitterurl"),
							actionParameters.GetString("IdNotificationPreference"),
							actionParameters.GetString("linkedinurl"),
							actionParameters.GetString("RealtorProfileUrl"),
							leadRoutingEnabled: actionParameters.GetString("LeadRoutingEnabled"),
							contactEmail: actionParameters.GetString("ContactEmail"),
							contactMobile: actionParameters.GetString("ContactMobile"),
							contactWebsite: actionParameters.GetString("ContactWebsite"),
							instagramUrl: actionParameters.GetString("InstagramUrl"),
							profileImageUrl: actionParameters.GetString("ProfileImageUrl"));
						if (appUser != null)
						{
							status = true;
							FacebookUrl = actionParameters.GetString("facebookurl");
							TwitterUrl = actionParameters.GetString("twitterurl");
							LinkedInUrl = actionParameters.GetString("linkedinurl");
							RealtorProfileUrl = actionParameters.GetString("RealtorProfileUrl");
							IdNotificationPreference = actionParameters.GetString("IdNotificationPreference");
							ContactEmail = actionParameters.GetString("ContactEmail");
							ContactMobile = actionParameters.GetString("ContactMobile");
							ContactWebsite = actionParameters.GetString("ContactWebsite");
							InstagramUrl = actionParameters.GetString("InstagramUrl");
							LeadRoutingEnabled = actionParameters.GetString("LeadRoutingEnabled");
							ProfileImageUrl = Convert.ToString(appUser["ProfileImageUrl"]);
							RenderContext = GetRenderContext();
						}
						message = status ? "" : "Error Updating Profile";
						return new ProcessActionResult() {Status = status, Message = message};
					}

					#endregion

					#region Case CreateLead - No IdUser is passed for Broker

					case PageAction.CreateLead:
					{
						var idLead = LeadController.CreateLead(Token, IdAccount, IdAccountGroup, actionParameters.GetString("name"),
							actionParameters.GetString("email"),
							actionParameters.GetString("phone"),
							UserType == UserType.Agent
								? IdUser
								: actionParameters.GetString("idagent"),
							actionParameters.GetString("comments"),
							actionParameters.GetInt("leadstatus"),
							actionParameters.GetInt("leadtype"),
							UserType == UserType.Agent ? null : actionParameters.GetString("leadflag"));

						if (idLead > 0)
						{
							status = true;
						}

						message = status ? "" : "Error Creating Lead";
						return new ProcessActionResult() {Status = status, Message = message, Data = GetLead(idLead)};
					}

					#endregion

					#region Case CreateOpenHouse Lead

					case PageAction.CreateOpenHouseLead:
					{
						var id = LeadController.CreateOpenHouseLead(Website,
							IdAccount,
							IdAccountGroup,
							actionParameters.GetString("name"),
							actionParameters.GetString("email"),
							actionParameters.GetString("phone"),
							actionParameters.GetString("idrecord"));

						if (id > 0)
						{
							status = true;
						}

						message = status ? "" : "Error Creating Lead";

						//TODO: maybe later we will need the lead object ; for now lets return id only
						return new ProcessActionResult() {Status = status, Message = message, Data = id};
					}

					#endregion

					//TODO: Remove - the functionality of ImportLead will be moved to utility
					#region ImportLead

					case PageAction.ImportLead:
					{
						var idImportedLead = LeadController.ImportLead(actionParameters.GetString("name"),
							actionParameters.GetString("location"),
							actionParameters.GetString("office"),
							actionParameters.GetString("url"));
						
							if (idImportedLead > 0)
						{
							status = true;
						}

						message = status ? "" : "Error Creating Lead";
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = GetLead(idImportedLead)
						};
					}

					#endregion

					#region Case Update

					case PageAction.Update:
					{
						status = LeadController.UpdateLead(Token, actionParameters.GetInt("idlead"), actionParameters.GetString("name"),
							actionParameters.GetString("email"), actionParameters.GetString("phone"),
							actionParameters.GetString("comments"),
							actionParameters.GetInt("leadstatus"),
							actionParameters.GetInt("leadtype"),
							UserType == UserType.Broker ? actionParameters.GetString("LeadFlag") : null);

						message = status ? "" : "Error Editing Lead";
						return new ProcessActionResult
						{
							Status = status,
							Message = message,
							Data = new {lead = GetLead(actionParameters.GetInt("idlead"))}
						};
					}

					#endregion

					#region UpdateLeadStatus (Converts GTSLead To Customer, Converts GTSLead to Lost)

					case PageAction.UpdateLeadStatus:
					{
						status = LeadController.UpdateLeadStatus(Token, actionParameters.GetInt("IdLead"),
							actionParameters.GetInt("leadstatus"),
							actionParameters.GetString("Reason"),
							actionParameters.GetString("Competitor"),
							actionParameters.GetString("Comments"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Success converting the lead",
							Data = null
						};
					}

					#endregion

					#region Case ReassignLead - agent is not authorized

					case PageAction.ReassignLead:
					{
						if (UserType == UserType.Agent && Teams.Count == 0 && !Configuration.GetBool("enableGTS"))
							return new ProcessActionResult() {Status = false, Message = "ErrorAuthorizingAction"};

						status = LeadController.ReassignAgentLead(IdAppUser, actionParameters.GetInt("idlead"),
							actionParameters.GetString("idagent"),
							actionParameters.GetString("comments"),
							string.IsNullOrEmpty(actionParameters.GetString("ShouldNotifyAgentByEmail"))
								? "Y"
								: actionParameters.GetString("ShouldNotifyAgentByEmail"));

						return new ProcessActionResult
						{
							Status = status, Message = "", Data = new {lead = GetLead(actionParameters.GetInt("idlead"))}
						};
					}

					#endregion

					#region Case AddLeadActivity

					case PageAction.AddLeadActivity:
					{
						status = LeadController.AddLeadActivity(IdAppUser, actionParameters.GetInt("idlead"),
							actionParameters.GetInt("activitytype"),
							UserType == UserType.Agent ? IdUser : null,
							string.IsNullOrEmpty(actionParameters.GetString("comments"))
								? ""
								: actionParameters.GetString("comments"),
							actionParameters.Exists("idcontact")
								? actionParameters.GetInt("IdContact")
								: -1,
							actionParameters.GetString("idrecord"));

						message = !status ? "Error Adding Lead Activity" : "";
						return new ProcessActionResult()
						{
							Status = status,
							Message = message,
							Data = new {lead = GetLead(actionParameters.GetInt("idlead"))}
						};
					}

					#endregion

					#region Case Delete Lead

					case PageAction.DeleteLead:
					{
						var markAsSpam = !string.IsNullOrEmpty(actionParameters.GetString("markAsSpam")) && actionParameters.GetString("markAsSpam") == "Yes";

						status = LeadController.DeleteLead(actionParameters.GetInt("idlead"), actionParameters.GetInt("idcontact"), markAsSpam);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Lead has been deleted " + (markAsSpam ? " and marked as spam" : "") : "Error deleting lead"
						};
					}
					#endregion

					#region Case Delete Contacts

					case PageAction.DeleteLeads:
					{
						var leadstodelete = actionParameters.GetString("idleads").Contains(",")
							? actionParameters.GetString("idleads").Split(new[] {","}, StringSplitOptions.RemoveEmptyEntries)
							: new[] {actionParameters.GetString("idleads")};
						var statusDeleteLeads = true;

						foreach (var l in leadstodelete)
						{
							statusDeleteLeads = LeadController.DeleteLead(Convert.ToInt32(l), 0);
						}

						return new ProcessActionResult
						{
							Status = statusDeleteLeads,
							Message = statusDeleteLeads ? "Leads have been deleted" : "Error deleting some leads"
						};
					}

					#endregion

					#region Case Add LeadReferrals

					case PageAction.AddLeadReferralSources:
					{
						status = LeadController.AddLeadReferralSources(IdAppUser,
							actionParameters.GetString("Sources"));

						message = status ? "" : "Error Adding Lead Referral Sources";
						return new ProcessActionResult() {Status = status, Message = message};
					}

					#endregion

					#region Case Add LeadReferrals

					case PageAction.AddLeadReferralInfo:
					{
						status = LeadController.AddLeadReferralInfo(IdAppUser,
							actionParameters.GetInt("IdLead"),
							actionParameters.GetString("Date"),
							actionParameters.GetString("ReferralSource"),
							actionParameters.GetString("ReferralAgent"),
							actionParameters.GetString("ReceivingBroker"),
							actionParameters.GetString("BrokerContact"),
							actionParameters.GetString("PhoneNo"),
							actionParameters.GetString("ClientName"),
							actionParameters.GetString("ClientPhoneNo"),
							actionParameters.GetString("Service"),
							actionParameters.GetString("Address"),
							actionParameters.GetString("Category"),
							actionParameters.GetDecimalOrNull("AgentFee"),
							actionParameters.GetString("FollowUp"),
							actionParameters.GetDecimalOrNull("ReferralDueOut"),
							actionParameters.GetString("Notes"),
							actionParameters.GetString("Status"),
							actionParameters.GetDecimalOrNull("ContractPrice"),
							actionParameters.GetString("ClosingDate"),
							actionParameters.GetDecimalOrNull("SalePrice"),
							actionParameters.GetDecimalOrNull("ActionCommission"),
							actionParameters.GetDecimalOrNull("ReferralReceived"),
							actionParameters.GetDecimalOrNull("ReferralPaidOut"),
							actionParameters.GetString("Property"),
							actionParameters.GetDecimalOrNull("PaidToCartus"),
							actionParameters.GetDecimalOrNull("PaidToAgent"),
							actionParameters.GetString("CheckMailed"),
							actionParameters.GetIntOrNull("ReferralType"),
							actionParameters.GetString("IdAgent"),
							actionParameters.GetIntOrNull("Registered"));

						message = status ? "" : "Error Adding Lead Referral Info";
						return new ProcessActionResult() {Status = status, Message = message};
					}

					#endregion

					#region Case AddContactGroup

					case PageAction.AddContactGroup:
					{
						var idContactGroup = ContactController.AddContactGroup(IdAccount, IdAccountGroup,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("IsShared"),
							UserType == UserType.Agent
								? IdUser
								: null);
						status = idContactGroup > -1;

						return new ProcessActionResult
						{
							Status = status,
							Data = new {IdContactGroup = idContactGroup},
							Message = status ? "New contact group has been created" : "Error creating group"
						};
					}

					#endregion

					#region Case DeleteContactGroup

					case PageAction.DeleteContactGroup:
					{
						if (actionParameters.GetInt("IdContactGroup") == 0)
						{
							return new ProcessActionResult
							{Status = false, Message = "The Default Group cannot be removed"};
						}

						status = ContactController.DeleteContactGroup(actionParameters.GetInt("IdContactGroup"), IdAccount,
							IdAccountGroup,
							UserType == UserType.Agent ? IdUser : null);

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success Deleting Contact Group" : "Error Deleting Contact Group"
						};
					}

					#endregion

					#region Case AddContact

					case PageAction.AddContact:
					{
						string errMessage;
						var autoConvertToLead = actionParameters.Exists("LeadMode") && actionParameters.GetBool("LeadMode");
						var kvpResult = ContactController.AddContact(actionParameters.GetInt("IdContactGroup"),
							IdAccount,
							IdAccountGroup,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("Tag"),
							actionParameters.Exists("IdParentContact")
								? actionParameters.GetInt("IdParentContact")
								: 0,
							UserType == UserType.Agent ? IdUser : actionParameters.GetString("idagent"),
							actionParameters.GetIntOrNull("LeadType"),
							actionParameters.GetIntOrNull("LeadStatus"),
							UserType == UserType.Broker ? actionParameters.GetString("LeadFlag") : null,
							autoConvertToLead,
							actionParameters.GetString("ContactFlag"));

						if (kvpResult.Key < 0)
						{
							errMessage = kvpResult.Value;
						}
						else
						{
							status = true;
							errMessage = "";
						}

						ProcessActionResult actResult;
						if (autoConvertToLead)
						{
							actResult = new ProcessActionResult
							{
								Status = status,
								Message = errMessage,
								Data = new {lead = LeadController.GetLead(kvpResult.Key, Token)}
							};
						}
						else
						{
							actResult = new ProcessActionResult
							{
								Status = status,
								Message = errMessage,
								Data = new {contact = ContactController.GetContact(kvpResult.Key, Token)}
							};
						}
						return actResult;
					}

					#endregion

					#region Case MoveContactGroup

					case PageAction.MoveContactGroup:
					{
						status = ContactController.MoveContactGroup(actionParameters.GetString("IdContacts"),
							actionParameters.GetString("IdContactGroup"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
						};
					}

					#endregion

					#region Case UpdatedContact

					case PageAction.UpdateContact:
					{
						status = ContactController.UpdateContact(Token,
							actionParameters.GetInt("IdContact"),
							actionParameters.GetInt("IdContactGroup"),
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("IdAgent"),
							actionParameters.GetIntOrNull("IdEmailPreference"),
							actionParameters.GetString("Tag"),
							actionParameters.GetString("Active"),
							actionParameters.GetString("ContactFlag"));
						var leadMode = actionParameters.Exists("LeadMode") && actionParameters.GetBool("LeadMode");
						var includeLeadData = actionParameters.GetInt("IdLead") > 0 && leadMode;

						if (includeLeadData & status)
						{
							status = LeadController.UpdateLead(Token,
								actionParameters.GetInt("IdLead"),
								actionParameters.GetString("Name"),
								actionParameters.GetString("Email"),
								actionParameters.GetString("Phone"),
								"",
								actionParameters.GetInt("LeadStatus"),
								actionParameters.GetInt("LeadType"),
								UserType == UserType.Broker ? actionParameters.GetString("LeadFlag") : null);
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success Updating Contact" : "Error Updating Contact",
							Data = new
							{
								contact = status ? GetContact(actionParameters.GetInt("IdContact")) : null,
								lead = includeLeadData && status ? GetLead(actionParameters.GetInt("IdLead")) : null
							}
						};
					}

					#endregion

					#region Case Delete Contact

					case PageAction.DeleteContact:
					{
						status = ContactController.DeleteContact(actionParameters.GetInt("idcontact"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Contact has been deleted" : "Error deleting contact"
						};
					}

					#endregion

					#region Case Delete Contacts

					case PageAction.DeleteContacts:
					{
						var contacts = actionParameters.GetString("idcontacts").Contains(",")
							? actionParameters.GetString("idcontacts").Split(new[] {","}, StringSplitOptions.RemoveEmptyEntries)
							: new[] {actionParameters.GetString("idcontacts")};
						var statusDeleteContacts = true;
						
						foreach (var c in contacts)
						{
							statusDeleteContacts = ContactController.DeleteContact(Convert.ToInt32(c));
						}

						return new ProcessActionResult
						{
							Status = statusDeleteContacts,
							Message = statusDeleteContacts ? "Contacts have been deleted" : "Error deleting some contacts"
						};
					}

					#endregion

					#region Case Add RecurringEvent

					case PageAction.AddRecurringEvent:
					{
						var idRecurringEvent = CalendarController.CreateCalendarRecurringEvent(
							IdAppUser,
							IdAccountGroup,
							IdAccount,
							actionParameters.GetString("title"),
							actionParameters.GetString("description"),
							actionParameters.Exists("isprivate")
								? (actionParameters.GetString("isPrivate") == "Y"
									? 'Y'
									: 'N')
								: 'Y',
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.Exists("isrepeating")
								? (actionParameters.GetString("isrepeating") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.GetString("repeattype"),
							actionParameters.GetString("repeatdays"),
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.GetString("starttime"),
							actionParameters.GetString("endtime"),
							!actionParameters.Exists("ideventtype")
								? 10
								: actionParameters.GetInt("ideventtype"),
							!actionParameters.Exists("idlead")
								? -1
								: actionParameters.GetInt("idlead"),
							UserType == UserType.Agent ? IdUser : null);

						if (idRecurringEvent > 0)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "New recurring event is added" : "Error recurring calendar event",
							Data = new {IdRecurringEvent = idRecurringEvent}
						};
					}

					#endregion

					#region Case Add Calendar Event

					case PageAction.AddEvent:
					{
						var idCalendarEvent = CalendarController.AddEvent(IdAppUser, IdAccountGroup,
							IdAccount,
							actionParameters.GetString("eventtitle"),
							actionParameters.GetString("description"),
							actionParameters.Exists("isprivate")
								? (actionParameters.GetString("isPrivate") == "Y"
									? 'Y'
									: 'N')
								: 'Y',
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							!actionParameters.Exists("ideventtype")
								? 10
								: actionParameters.GetInt("ideventtype"),
							!actionParameters.Exists("idlead")
								? 0
								: actionParameters.GetInt("idlead"),
							UserType == UserType.Agent ? IdUser : null,
							actionParameters.GetString("idlisting"));

						if (idCalendarEvent > 0)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "New calendar event is added" : "Error creating calendar event",
							Data = new {IdCalendarEvent = idCalendarEvent}
						};
					}

					#endregion

					#region Case Update Calendar Event

					case PageAction.UpdateEvent:
					{
						status = CalendarController.UpdateEvent(Token,
							actionParameters.GetInt("idevent"),
							actionParameters.GetString("title"),
							actionParameters.GetString("description"),
							actionParameters.Exists("isprivate")
								? (actionParameters.GetString("isPrivate") == "Y"
									? "Y"
									: "N")
								: null,
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? "Y"
									: "N")
								: null,
							actionParameters.GetString("ideventtype"),
							actionParameters.GetString("idlead"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating calendar event" : "Error updating calendar event"
						};
					}

					#endregion

					#region Case Update RecurringEvent

					case PageAction.UpdateRecurringEvent:
					{
						status = CalendarController.UpdateRecurringEvent(
							Token,
							actionParameters.GetInt("idrecurringevent"),
							actionParameters.GetString("title"),
							actionParameters.GetString("description"),
							actionParameters.Exists("isprivate")
								? (actionParameters.GetString("isPrivate") == "Y"
									? 'Y'
									: 'N')
								: 'Y',
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.Exists("isrepeating")
								? (actionParameters.GetString("isrepeating") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.GetString("repeattype"),
							actionParameters.GetString("repeatdays"),
							actionParameters.Exists("forceupdate")
								? (actionParameters.GetString("forceupdate") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.GetString("starttime"),
							actionParameters.GetString("endtime"),
							!actionParameters.Exists("ideventtype")
								? 10
								: actionParameters.GetInt("ideventtype"),
							actionParameters.GetString("idlead"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating calendar event" : "Error updating calendar event"
						};
					}

					#endregion

					#region Case Delete Calendar Event

					case PageAction.DeleteEvent:
					{
						status = CalendarController.UpdateEventStatus(Token, actionParameters.GetInt("idevent"), EventStatus.Deleted);
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success deleting calendar event" : "Error deleting calendar event"
						};
					}

					#endregion

					#region Case Delete Recurring Event

					case PageAction.DeleteRecurringEvent:
					{
						status = CalendarController.DeleteRecurringEvent(Token,
							actionParameters.GetInt("idrecurringevent"),
							actionParameters.Exists("forceupdate")
								? (actionParameters.GetString("forceupdate") == "Y"
									? 'Y'
									: 'N')
								: 'N');
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success deleting recurring event" : "Error deleting recurring event"
						};
					}

					#endregion

					#region Case MarkAsCompleted Calendar Event

					case PageAction.MarkAsCompleted:
					{
						status = CalendarController.UpdateEventStatus(Token, actionParameters.GetInt("idevent"),
							EventStatus.Completed);
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Success completing calendar event"
									: "Error completing calendar event"
						};
					}

					#endregion

					#region Case MoveEmailTemplateGroup

					case PageAction.MoveEmailTemplateGroup:
					{
						status = TemplateController.MoveEmailTemplateGroup(actionParameters.GetString("IdEmailTemplates"),
							actionParameters.GetInt("IdEmailTemplateGroup"));
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
						};
					}

					#endregion

					#region Case AddTemplate

					case PageAction.AddTemplate:
					{
						var idEmailTemlate = TemplateController.AddTemplate(IdAccount,
							IdAccountGroup,
							UserType == UserType.Agent ? IdUser : "",
							actionParameters.GetString("Name"),
							actionParameters.Exists("IdEmailTemplateGroup")
								? actionParameters.GetInt("IdEmailTemplateGroup")
								: 0, //default by default :)
							actionParameters.Exists("DefaultCC")
								? actionParameters.GetString("DefaultCC")
								: null,
							actionParameters.Exists("DefaultBCC")
								? actionParameters.GetString("DefaultBCC")
								: null,
							actionParameters.Exists("IsShared")
								? actionParameters.GetString("IsShared")
								: null,
							actionParameters.Exists("UseTemplateStudio")
								? actionParameters.GetString("UseTemplateStudio")
								: "N",
							actionParameters.GetString("Subject"),
							actionParameters.GetString("Body"),
							actionParameters.Exists("IdEmailTemplateType") &&
							actionParameters.GetInt("IdEmailTemplateType") > 0
								? actionParameters.GetInt("IdEmailTemplateType")
								: 20,
                            actionParameters.GetIntOrNull("NoOfPages"),
                            actionParameters.GetString("IdListing"));

						return new ProcessActionResult
						{
							Status = idEmailTemlate > 0,
							Message = status ? "New template has been created" : "Error creating template",
							Data = new {IdEmailTemplate = idEmailTemlate}
						};
					}

					#endregion

					#region Case UpdateTemplate

					case PageAction.UpdateTemplate:
					{
						string defaultFrom = null;

						if (actionParameters.Exists("DefaultFromName"))
						{
							if (actionParameters.GetString("DefaultFromName") != null)
							{
								defaultFrom = actionParameters.GetString("DefaultFromName");
							}
						}

						status = TemplateController.UpdateTemplate(Token, actionParameters.GetInt("IdEmailTemplate"),
							actionParameters.Exists("Name")
								? actionParameters.GetString("Name")
								: null,
							actionParameters.GetIntOrNull("IdEmailTemplateGroup"),
							actionParameters.Exists("DefaultCC")
								? actionParameters.GetString("DefaultCC")
								: null,
							actionParameters.Exists("DefaultBCC")
								? actionParameters.GetString("DefaultBCC")
								: null,
							defaultFrom,
							actionParameters.Exists("IsShared")
								? actionParameters.GetString("IsShared")
								: null,
							actionParameters.Exists("Subject")
								? actionParameters.GetString("Subject")
								: null,
							actionParameters.Exists("Body")
								? actionParameters.GetString("Body")
								: null);

						Template template = null;
						if (status)
						{
							template = GetTemplate(actionParameters.GetInt("IdEmailTemplate"));
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success updating template" : "Error updating template",
							Data = new {template = template}
						};
					}

					#endregion

					#region Case DeleteTemplate

					case PageAction.DeleteTemplate:
					{
						status = TemplateController.DeleteTemplate(actionParameters.GetInt("IdEmailTemplate"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Template has been deleted" : "Error deleting Template"
						};
					}

					#endregion

					#region UpdateLeadRouting

					case PageAction.UpdateLeadRouting:
					{
						if (UserType == UserType.Broker)
						{
							var listIds = new List<string>(actionParameters.GetString("RoutingAgentList").Split(','));
							if (listIds.Count > 0)
							{
								status = LeadController.UpdateLeadRouting(IdAccountGroup, IdAccount,
									actionParameters.Exists("Active") &&
									actionParameters.GetBool("Active"),
									actionParameters.GetInt("RoutingMode"),
									string.Join(",", listIds), DateTime.Now);
							}
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success updating lead routing" : "Error updating lead routing"
						};
					}

					#endregion

					#region RequestFloorDuty

					case PageAction.RequestFloorDuty:
					{
						if (UserType == UserType.Agent)
						{
							status = LeadController.UpdateLeadRouting(IdAccountGroup, IdAccount, true, 2, IdUser, DateTime.Now, Token);
						}
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success requesting floor duty" : "Error requesting floor duty"
						};
					}

					#endregion

					#region Case AcknowledgeLeadRouting

					case PageAction.AcknowledgeLeadRouting:
					{
						if (UserType == UserType.Agent)
						{
							var idlead = NotificationController.AcknowledgeLeadRouting(
								actionParameters.GetString("verificationcode"));
							status = idlead > -1;
							message = status ? "" : "Error Acknowledging LeadRouting";
							
							return new ProcessActionResult
							{
								Status = status, Message = message, Data = new {IdLead = idlead}
							};
						}

						return new ProcessActionResult();
					}

					#endregion

					#region Case UpdateInstructions

					case PageAction.UpdateInstructions:
					{
						status = ListingController.UpdateInstructions(actionParameters.GetString("idlisting"),
							actionParameters.GetString("ifActive") == "No"
								? 'N'
								: 'Y',
							actionParameters.GetString("ifVacant") == "No"
								? 'N'
								: 'Y',
							actionParameters.GetInt("showingInstruct"),
							actionParameters.GetInt("entryInstruct"),
							actionParameters.GetString("instructDetails"),
							actionParameters.GetString("Note"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Success updating showing instructions"
									: "Error updating showing instructions"
						};
					}

					#endregion

					#region Case UpdateShowings

					case PageAction.UpdateShowing:
					{
						var idContct = actionParameters.GetInt("agentName");

						if (idContct == -1)
						{
							//create a new contact first and pass the id of a new contact 
							var kvpIdErrorMessage = ContactController.AddContact(0, IdAccount, IdAccountGroup,
								actionParameters.GetString("Name"),
								actionParameters.GetString("Email"),
								actionParameters.GetString("Phone"),
								actionParameters.GetString("extrainfo"), "Showing Agent");
							idContct = kvpIdErrorMessage.Key;
						}

						if (idContct > -1)
						{
							status = ListingController.UpdateShowing(actionParameters.GetInt("IdShowing"),
								actionParameters.GetString("startDate"),
								actionParameters.GetString("endDate"),
								idContct,
								actionParameters.GetInt("status"),
								actionParameters.GetString("note"),
								actionParameters.GetString("Buyer"));
						}
						else
							status = false;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success updating showing " : "Error updating showing"
						};
					}

					#endregion

					#region DeleteShowing

					case PageAction.DeleteShowing:
					{
						status = ListingController.DeleteShowing(actionParameters.GetInt("idshowing"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Showing has been deleted" : "Error deleting showing"
						};
					}

					#endregion

					#region AppendRecordLookup

					case PageAction.AppendRecordLookup:
					{
						status = ListingController.AppendRecordLookup(actionParameters.GetString("idlisting"),
							actionParameters.GetString("thumbnail"),
							actionParameters.GetString("channel"),
							actionParameters.GetString("title"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success" : "Error"
						};
					}

					#endregion

					#region RequestMarketPackage

					case PageAction.RequestMarketingPackage:
					{
						status = ListingController.CreateListingMarketingRequest(actionParameters.GetString("IdListing"),
							actionParameters.GetString("MarketingRequestData"),
							IdAppUser,
							actionParameters.GetInt("Designer"),
							actionParameters.GetString("Comments"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success" : "Error"
						};
					}

					#endregion

					#region AddShowing

					case PageAction.AddShowing:
					{
						var idContact = actionParameters.GetInt("agentName");
						if (idContact == -1)
						{
							//create a new contact first and pass the id of a new contact 
							idContact = ContactController.AddShowingAgent(IdAccount, IdAccountGroup,
								actionParameters.GetString("Name"),
								actionParameters.GetString("Email"),
								actionParameters.GetString("Phone"),
								actionParameters.GetString("extrainfo"));

						}

						if (idContact > -1)
						{
							status = ListingController.AddShowing(actionParameters.GetString("idlisting"),
								actionParameters.GetString("startDate"),
								actionParameters.GetString("endDate"),
								idContact,
								actionParameters.GetInt("status"),
								actionParameters.GetString("note"),
								actionParameters.GetString("IdListingAgent"),
								actionParameters.GetString("Buyer"));
						}
						else
							status = false;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success adding showing" : "Error adding showing"
						};
					}

					#endregion

					#region RunReportAction

					case PageAction.RunReportAction:
					{
						var statusActionReport = ReportController.RunReportAction(actionParameters.GetString("action"),
							actionParameters.GetString("id"));

						return new ProcessActionResult {Data = null, Status = statusActionReport};
					}

					#endregion

					#region RunReport

					case PageAction.RunReport:
					case PageAction.ToCSV:
					{
						var config = ReportController.GetReportConfigById(actionParameters.GetInt("IdReport"));
						if (config.IdReport > 0)
						{
							var procedure = config.StoredProcedureName;
							var sqlParams = new List<SqlParameter>();
							var prm =
								config.StoredProcedureParams.Where(
									s => s != "" || s != "IdAccount" || s != "IdAccountGroup" || s != "IdUser").
									ToArray();
							if (prm.Length > 0)
							{
								sqlParams.AddRange(from param in prm
									select new SqlParameter(param, actionParameters.GetObjectOrNull(param)));
							}

							sqlParams.Add(new SqlParameter("IdAccount", IdAccount));
							sqlParams.Add(new SqlParameter("IdAccountGroup", IdAccountGroup));
							sqlParams.Add(new SqlParameter("IdUser", IdAppUser));


							var rd = ReportController.RunReport(Website.IdWebsite, procedure, sqlParams);
							if (rd.DataRows.Count > 0)
							{
								return new ProcessActionResult {Data = new {reportData = rd}, Message = "", Status = true};
							}
						}

						return new ProcessActionResult {Data = null, Message = "No report", Status = false};
					}

					#endregion

					#region UpdateLaunchStatus

					case PageAction.UpdateLaunchStatus:
					{
						status = LeadController.UpdateLaunchStatus(actionParameters.GetInt("IdLead"),
							actionParameters.GetInt("IdLaunchStatus"),
							actionParameters.GetString("date"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating launch status" : "Error updating lunch status"
						};
					}

					#endregion

					#region DeleteFile

					case PageAction.DeleteFile:
					{
						status = FileController.DeleteFile(actionParameters.GetInt("IdFile"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Document has been deleted" : "Error deleting document"
						};
					}

					#endregion

					#region UpdateFile

					case PageAction.UpdateFile:
					{
						status = FileController.UpdateFile(actionParameters.GetInt("IdFile"), actionParameters.GetInt("IdParentFile"),
							actionParameters.GetString("FileName"), actionParameters.GetString("IdAgent"), Token,
							actionParameters.GetString("Tag"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Updating document"
						};
					}

					#endregion

					#region UpdateProtectedFile

					case PageAction.UpdateProtectedFile:
					{
						status = FileController.UpdateProtectedFile(actionParameters.GetInt("IdFile"),
							actionParameters.GetInt("IdDocumentType"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Updating document"
						};
					}

					#endregion

					#region DeleteProtectedFile

					case PageAction.DeleteProtectedFile:
					{
						status = FileController.DeleteProtectedFile(actionParameters.GetInt("idfile"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Deleting document"
						};
					}

					#endregion

					#region DeletePocketListing

					case PageAction.DeletePocketListing:
					{
						status = ListingController.DeletePocketListing(actionParameters.GetInt("idlisting"), Token);
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Deleting Listing"
						};
					}

					#endregion

					#region CreateFolder

					case PageAction.CreateFolder:
					{
						var idFile = FileController.CreateFolder(actionParameters.GetInt("IdFileType"), Token,
							actionParameters.GetString("FileName"), actionParameters.GetInt("IdParentFile"));
						
						if (idFile > -1)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Document has been deleted" : "Error deleting document",
							Data = new
							{
								idFile = idFile
							}
						};
					}

					#endregion

					#region AddDeal

					case PageAction.AddDeal:
					{
						status = DealController.AddDeal(IdAccount, IdAccountGroup,
							actionParameters.GetInt("IdLead"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetIntOrNull("IdDealStatus"),
							actionParameters.GetString("DisplayAddress"),
							actionParameters.GetDouble("ListingPrice"),
							actionParameters.GetString("MLSID"),
							actionParameters.GetDouble("ContractPrice"),
							actionParameters.GetString("ClosingDate"),
							actionParameters.GetInt("IdDealSide"),
							actionParameters.GetInt("IdAgentBuy"),
							actionParameters.GetString("IdAgentList"),
							IdUser,
							actionParameters.GetIntOrNull("IdDealType")
						);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Deal has been created" : "Error creating deal"
						};
					}

					#endregion

					#region UpdatePrintOrderStatus

					case PageAction.UpdatePrintOrderStatus:
					{
						status = PrintController.UpdatePrintOrderStatus(actionParameters.GetInt("IdPrintOrder"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Print order was resent" : "Error resending print order"
						};
					}

					#endregion

					#region UpdateDeal

					case PageAction.UpdateDeal:
					{
						status = DealController.UpdateDeal(actionParameters.GetInt("IdDeal"),
							actionParameters.GetIntOrNull("IdLead"),
							actionParameters.GetIntOrNull("IdDealStatus"),
							actionParameters.GetDoubleOrNull("ListingPrice"),
							actionParameters.GetDoubleOrNull("ContractPrice"),
							actionParameters.GetString("ClosingDate"),
							actionParameters.GetString("DealSide"),
							actionParameters.GetString("IdAgentBuy"),
							actionParameters.GetString("IdAgentList"),
							actionParameters.GetDoubleOrNull("CommissionBuy"),
							actionParameters.GetDoubleOrNull("CommissionList"),
							actionParameters.GetIntOrNull("IdDealType"),
							actionParameters.GetString("PaidDate")
						);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Deal has been updated" : "Error updating deal"
						};
					}

					#endregion

					#region DeleteDeal

					case PageAction.DeleteDeal:
					{
						status = DealController.DeleteDeal(actionParameters.GetInt("IdDeal"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error deleting deal", Data = null};
					}

					#endregion

					#region RemoveWorkflowTask

					case PageAction.RemoveWorkflowTask:
					{
						status = CampaignController.RemoveWorkflowTask(Token, actionParameters.GetInt("idTask"),
							actionParameters.GetInt("idWorkflow"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error removing task", Data = null};
					}

					#endregion

					#region UpdateQueueDripEmail

					case PageAction.UpdateQueueDripEmail:
					{
						status = CampaignController.UpdateQueueDripEmail(actionParameters.GetInt("IdDripEmail"),
							actionParameters.GetString("Subject"), actionParameters.GetString("Body"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error updating pending drip email",
							Data = null
						};
					}

					#endregion

					#region RemoveWorkflow

					case PageAction.RemoveWorkflow:
					{
						status = CampaignController.RemoveWorkflow(Token, actionParameters.GetInt("idWorkflow"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error removing workflow", Data = null};
					}

					#endregion

					#region SaveCustomerInfo

					case PageAction.UpdateCustomerInfo:
					{
						status = LeadController.UpdateCustomerInfo(actionParameters.GetInt("IdLead"),
							actionParameters.GetString("IdAgentSales"),
							actionParameters.GetString("IdAgentCsm"),
							actionParameters.GetInt("IdContractTerm"),
							actionParameters.GetInt("IdWebsite"),
							actionParameters.GetInt("ImplementationCycle"),
							actionParameters.GetInt("ImplementationType"),
							actionParameters.GetIntOrNull("Monthly_AdvanceAgentWebsite"),
							actionParameters.GetIntOrNull("Powering_Affinity"),
							actionParameters.GetIntOrNull("Powering_Xcelerate"),
							actionParameters.GetIntOrNull("Implementation_Affinity"),
							actionParameters.GetIntOrNull("Implementation_Xcelerate"),
							actionParameters.GetIntOrNull("CustomerTier"),
							actionParameters.GetString("BetaSiteUrl"),
							actionParameters.GetString("ProductionLaunchUrl"),
							actionParameters.GetString("EstimatedLaunchDate"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error saving customer info",
							Data = null
						};
					}

					#endregion

					#region ConvertContactToLead

					case PageAction.ConvertContactToLead:
					{
						var convertResult = ContactController.ConvertContactToLead(Token, actionParameters.GetInt("IdContact"));
						status = convertResult.Key > -1;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : convertResult.Value,
							Data = new {idLead = convertResult.Key}
						};
					}

					#endregion

					#region AddEventTemplateAssociation

					case PageAction.AddEventTemplateAssociation:
					{
						var eventTypeAssociations =
							(List<EventTemplateAssociation>)
								actionParameters.GetJSONParsed("associations", typeof(List<EventTemplateAssociation>));
						var allstatus = true;

						foreach (var eAss in eventTypeAssociations)
						{
							if (!TemplateController.AddEventTemplateAssociation(IdAccountGroup, IdAccount, eAss.IdEventType, eAss.IdEmailTemplate))
								allstatus = false;
						}
						status = allstatus;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error adding event template association",
							Data = null
						};
					}

					#endregion

					#region XcelerateConnect

					case PageAction.XcelerateConnect:
					{
						status = LeadController.XcelerateConnect(actionParameters.GetInt("IdLead"),
							actionParameters.GetString("IdListings"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error connecting listings", Data = null};
					}

					#endregion

					#region SubmitSurveyData

					case PageAction.SaveCustomerAccountHealthSurvey:
					{
						status = LeadController.SaveCustomerAccountHealthSurvey(actionParameters.GetInt("IdLead"),
							IdUser,
							actionParameters.GetInt("RatingOverall"),
							actionParameters.GetString("CommentsOverall"),
							actionParameters.GetInt("RatingAffinity"),
							actionParameters.GetString("CommentsAffinity"),
							actionParameters.GetInt("RatingXcelerate"),
							actionParameters.GetString("CommentsXcelerate"),
							actionParameters.GetInt("RatingCustomerService"),
							actionParameters.GetString("CommentsCustomerService")
							);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Saving Customer Account Health Survey",
							Data = null
						};
					}

					#endregion

					#region AddLeadListingAssociation

					case PageAction.AddLeadListingAssociation:
					{
						status = LeadController.AddLeadListingAssociation(actionParameters.GetInt("IdLead"),
							actionParameters.GetString("message"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetString("title"),
							actionParameters.GetString("PropertyThumbnail"),
							actionParameters.GetString("Channel")

							);
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success adding lead listing association" : "",
							Data = null
						};
					}

					#endregion

					#region UpdateWidget

					case PageAction.UpdateWidget:
					{
						status = CustomWidgetController.UpdateCustomWidgetbyId(actionParameters.GetInt("IdCustomWidget"),
							actionParameters.GetString("WidgetConfiguration"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Success updating widget configuration",
							Data = null
						};
					}

					#endregion

					#region UpdateAppUser

					case PageAction.UpdateAppUser:
					{
						var password = actionParameters.GetString("password") == null ? null : actionParameters.GetString("password").Trim();
						var hashedPwd = password == null ? null : AuthenticationManager.GenerateMD5Hash(password);
						var sendNotification = actionParameters.Exists("ShouldNotifyAgentByEmail") && actionParameters.GetString("ShouldNotifyAgentByEmail") == "Y";
						
						IDataParameter[] parameters =
						{
							new SqlParameter("@IdAppUser", actionParameters.GetInt("IdAppUser")),
							new SqlParameter("@Password", hashedPwd),
							new SqlParameter("@IdPermissionGroup",
								actionParameters.Exists("IdPermissionGroup") ? actionParameters.GetIntOrNull("IdPermissionGroup") : null),
							new SqlParameter("@Active", actionParameters.GetBool("Active") ? "Y" : "N")
						};

						try
						{
							var aUser = DbHelperSQL.RunProcedure("usp_Admin_UpdateUser", parameters, "AppUser");
							if (aUser.Tables.Count > 0)
							{
								var rows = aUser.Tables[0].Rows;
								// the id is unique identifier we should have one contact
								if (rows.Count > 0)
								{
									var record = rows[0];
									if (sendNotification)
									{
										var nameparts = new List<string> {record["FirstName"].ToString(), record["LastName"].ToString()};
										nameparts.RemoveAll(string.IsNullOrEmpty);

										var agentName = string.Join(" ", nameparts.ToArray());
										AuthenticationManager.SendUserConfirmationEmail(Convert.ToInt32(record["IdAppUser"]), agentName,
											record["Email"].ToString(), password, false, record["TemplateHeaderLogo"].ToString());
									}

									// this will reset the agents and broker agents and update the permissions as well as active /inactive properties
									_agents = null;
									_brokerAgents = null;

									return new ProcessActionResult
									{
										Status = true,
										Message = "Success updating appuser",
										Data = new {appUser = new AppUserInfo(record)}
									};

								}
							}
						}
						catch (Exception ex)
						{
							ExceptionLogger.LogException(new CRMException(string.Format("usp_Admin_UpdateUser {0}", IdUser), ex));
						}

						return new ProcessActionResult {Status = false, Message = "Error", Data = null};
					}

					#endregion

					#region Update Listing Document 

					case PageAction.UpdateListingDocument:
					{
						status = ListingDocumentController.UpdateListingDocument(
							actionParameters.GetInt("IdDocument"),
							Token,
							actionParameters.GetString("IdDocumentTemplate"),
							actionParameters.GetInt("IdDocumentType"),
							actionParameters.GetString("DocumentName"),
							actionParameters.GetString("DocumentContent"),
							actionParameters.GetString("DocumentMetaData"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating listing document" : "Error updating listing document"
						};
					}

                    #endregion

                    #region AddApprovalTaskPrint

                    case PageAction.AddApprovalTaskPrint:
                        {

                            int idTask = ProjectTaskController.AddApprovalTaskPrint(
                                IdAppUser,
                                actionParameters.GetString("IdListing"),
                                actionParameters.GetString("OrderTitle"),
                                actionParameters.GetString("OrderDescription"),
                                actionParameters.GetString("FileType"),
                                actionParameters.GetInt("NumberOfPages"),
                                actionParameters.GetString("DueDate"),
                                actionParameters.GetString("IdDocumentTemplate"),
                                actionParameters.GetInt("IdDocumentType"),
                                actionParameters.GetString("DocumentName"),
                                actionParameters.GetString("DocumentContent"),
                                actionParameters.GetString("DocumentMetaData"),
                                actionParameters.GetString("Address"));

                            if (idTask > 0)
                            {
                                status = true;
                            }

                            return new ProcessActionResult
                            {
                                Status = status,
                                Message = status ? "New approval request is added in approval queue" : "Error adding new approval request",
                                Data = new { idTask }
                            };
                        }

                    #endregion

                    #region UpdateApprovalTaskPrint

                    case PageAction.UpdateApprovalTaskPrint:
                        {

                            status = ProjectTaskController.UpdateApprovalTaskPrint(
                                IdAppUser,
                                actionParameters.GetInt("IdTask"),
                                actionParameters.GetString("IdListing"),
                                actionParameters.GetString("OrderTitle"),
                                actionParameters.GetString("OrderDescription"),
                                actionParameters.GetString("FileType"),
                                actionParameters.GetInt("NumberOfPages"),
                                actionParameters.GetString("DueDate"),
                                actionParameters.GetString("IdDocumentTemplate"),
                                actionParameters.GetInt("IdDocumentType"),
                                actionParameters.GetString("DocumentName"),
                                actionParameters.GetString("DocumentContent"),
                                actionParameters.GetString("DocumentMetaData"),
                                actionParameters.GetString("Address"));

                           
                            return new ProcessActionResult
                            {
                                Status = status,
                                Message = status ? "Approval request is updated " : "Error updating approval request"
                            };
                        }

                    #endregion
                    #region Add Listing Document

                    case PageAction.AddListingDocument:
					{
                        
                        var idlistingdocument = ListingDocumentController.AddListingDocument(
							actionParameters.GetString("IdListing"),
							IdAppUser,
							actionParameters.GetString("IdDocumentTemplate"),
							actionParameters.GetInt("IdDocumentType"),
							actionParameters.GetString("DocumentName"),
							actionParameters.GetString("DocumentContent"),
							actionParameters.GetString("DocumentMetaData"));

						if (idlistingdocument > 0)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "New listing document is added" : "Error adding new listing document",
							Data = new {IdDocument = idlistingdocument}
						};
					}

					#endregion

					#region Delete Listing Document

					case PageAction.DeleteListingDocument:
					{
						status = ListingDocumentController.DeleteListingDocument(actionParameters.GetInt("IdDocument"), Token);
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success deleting listing document" : "Error deleting listing document"
						};
					}

					#endregion

					#region UpdateProjectTask

					case PageAction.UpdateProjectTask:
					{
						status = ProjectTaskController.UpdateProjectTask(actionParameters.GetInt("IdTask"),
							actionParameters.GetString("IdAgent"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetString("Title"),
							actionParameters.GetString("Description"),
							actionParameters.GetInt("Status"),
							actionParameters.GetString("DueDate"),
							IdAppUser,
							actionParameters.GetString("Watchers"),
							actionParameters.GetIntOrNull("Assignee") > 0 ? actionParameters.GetIntOrNull("Assignee") : null
							);

						message = !status ? "Error Updating Project Task" : "";
						return new ProcessActionResult() {Status = status, Message = message, Data = null};
					}

					#endregion

					#region AddAEProjectTask 

					case PageAction.AddAEProjectTask:
					{
						var idTask = ProjectTaskController.AddAEProjectTask(actionParameters.GetString("IdAgent"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetString("Address"),
							Website.IdWebsite,
							actionParameters.GetString("Title"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("Notes"),
							actionParameters.GetString("DueDate"),
							actionParameters.GetString("StartDate"),
							IdAppUser,
							actionParameters.GetInt("IdType"),
							actionParameters.GetIntOrNull("IdTaskType"),
							actionParameters.Exists("Reporter") && actionParameters.GetIntOrNull("Reporter") > 0
								? actionParameters.GetIntOrNull("Reporter")
								: null,
							actionParameters.Exists("Assignee") && actionParameters.GetIntOrNull("Assignee") > 0
								? actionParameters.GetIntOrNull("Assignee")
								: null,
							actionParameters.Exists("IdParentTask") && actionParameters.GetIntOrNull("IdParentTask") > 0
								? actionParameters.GetIntOrNull("IdParentTask")
								: null
							);

						message = idTask < 0 ? "Error Adding AE Project Task" : "";

						return new ProcessActionResult
						{
							Status = idTask > 0, Message = message, Data = new {IdTask = idTask}
						};
					}

					#endregion

					#region AddProjectTask 

					case PageAction.AddProjectTask:
					{
						var idTask = ProjectTaskController.AddProjectTask(actionParameters.GetString("IdListing"),
							actionParameters.GetString("Address"),
							Website.IdWebsite,
							actionParameters.GetString("Title"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("Notes"),
							actionParameters.GetString("DueDate"),
							actionParameters.GetString("StartDate"),
							IdAppUser,
							actionParameters.GetInt("IdType"),
							actionParameters.GetInt("IdTaskType"),
							actionParameters.Exists("Reporter") && actionParameters.GetIntOrNull("Reporter") > 0
								? actionParameters.GetIntOrNull("Reporter")
								: null,
							actionParameters.Exists("Assignee") && actionParameters.GetIntOrNull("Assignee") > 0
								? actionParameters.GetIntOrNull("Assignee")
								: null,
							actionParameters.Exists("IdParentTask") && actionParameters.GetIntOrNull("IdParentTask") > 0
								? actionParameters.GetIntOrNull("IdParentTask")
								: null
							);

						message = idTask < 0 ? "Error Adding Project Task" : "";

						return new ProcessActionResult
						{
							Status = idTask > 0, Message = message, Data = new {IdTask = idTask}
						};
					}

					#endregion

					#region Case AddProjectSubmission

					case PageAction.AddProjectSubmission:
					{
						status = ProjectTaskController.AddProjectSubmission(actionParameters.GetInt("IdTask"),
							actionParameters.GetString("Comments"),
							actionParameters.GetString("AttachmentUrl"),
							actionParameters.GetString("AttachmentName"), IdAppUser) > 0;

						message = !status ? "Error Adding Project Submission" : "";
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AddProjectSubmission

					case PageAction.AddProjectSubmissionPM:
					{
						status = ProjectTaskController.AddProjectSubmissionPM(actionParameters.GetInt("IdTask"),
							IdAppUser, actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetString("AttachmentUrl"),
							actionParameters.GetString("AttachmentName"),
							actionParameters.GetInt("TimeSpent"),
							actionParameters.GetIntOrNull("IsFinal")) > 0;

						message = !status ? "Error Adding Project Submission" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region ImportToListingDocumentsPM

					case PageAction.ImportToListingDocumentsPM:
					{
						status = ProjectTaskController.ImportToListingDocumentsPM(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							IdAppUser) > 0;

						message = !status ? "Error Importing to Listing Documents" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AddProjectSubmission

					case PageAction.CompleteWithTimePM:
					{
						status = ProjectTaskController.CompleteWithTimePM(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetInt("TimeSpent"),
							IdAppUser);

						message = !status ? "Error Completing Project" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region UpdateProjectSubmission

					case PageAction.UpdateProjectSubmission:
					{
						status = ProjectTaskController.UpdateProjectSubmission(actionParameters.GetInt("IdSubmission"),
							actionParameters.GetString("Comments"), IdAppUser);
						message = !status ? "Error Adding Project Submission" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region CompleteAEProject

					case PageAction.CompleteAEProject:
					{
						status = ProjectTaskController.CompleteAEProject(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetInt("TimeSpent"),
							actionParameters.GetInt("ProjectValue"),
							actionParameters.GetString("InteractionVia"),
							actionParameters.Exists("IsCharged") && actionParameters.GetString("IsCharged") == "Y" ? 1 : 0,
							actionParameters.Exists("ShowOnListingReport") && actionParameters.GetString("ShowOnListingReport") == "Y"
								? 1
								: 0,
							actionParameters.GetInt("Rating"),
							actionParameters.GetString("AttachmentUrl"),
							actionParameters.GetString("AttachmentName"),
							IdAppUser);

						message = !status ? "Error Completing AE Project Task" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region CompleteAODTask

					case PageAction.CompleteAODTask:
					{

						status = ProjectTaskController.CompleteAODTask(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetInt("TimeSpent"),
							IdAppUser);

						message = !status ? "Error Completing AOD Task" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region RejectAODTask

					case PageAction.RejectAODTask:
					{
						status = ProjectTaskController.RejectAODTask(actionParameters.GetInt("IdTask"), IdAppUser);
						message = !status ? "Error Rejecting AODTask" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AcceptRequestPM

					case PageAction.AcceptRequestPM:
					{
						status = ProjectTaskController.AcceptRequestPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("IdTransition"));
						message = !status ? "Error Accepting PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region RejectRequestPM

					case PageAction.RejectRequestPM:
					{
						status = ProjectTaskController.RejectRequestPM(actionParameters.GetInt("IdTask"), IdAppUser);
						message = !status ? "Error Rejecting PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region CancelPM

					case PageAction.CancelPM:
					{
						status = ProjectTaskController.CancelRequestPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("IdTransition"));
						message = !status ? "Error Canceling PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region ClosePM

					case PageAction.ClosePM:
					{
						status = ProjectTaskController.CloseRequestPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("IdTransition"));
						message = !status ? "Error Closing PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region Reassign

					case PageAction.Reassign:
					{
						status = ProjectTaskController.ReAssignTask(actionParameters.GetInt("IdTask"), actionParameters.GetInt("Assignee"),
							IdAppUser);

						message = !status ? "Reassign Error" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion



					#region ReassignPM

					case PageAction.ReassignPM:
					{

						status = ProjectTaskController.ReAssignTaskPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("Assignee"));

						message = !status ? "Reassign Error" : "";
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region PushCustomFormSubmission

					case PageAction.PushCustomFormSubmission:
					{
						status = FormController.PushCustomFormSubmission(actionParameters.GetInt("IdCustomForm"),
							actionParameters.GetString("SubmissionData"), Token);
						message = !status ? "Error Processing Custom Form " : "";
						
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AddAssistantAvailability

					case PageAction.AddAssistantAvailability:
					{
						status = ProjectTaskController.AddAssistantAvailability(Token,
							actionParameters.GetInt("IsRepeating"),
							actionParameters.GetInt("RepeatType"),
							actionParameters.GetString("StartDate"),
							actionParameters.GetString("EndDate"),
							actionParameters.Exists("IdAvailabilityType") ? actionParameters.GetInt("IdAvailabilityType") : 0);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Availability has been set" : "Error setting availability"
						};
					}

                    #endregion

                    #region ApproveAQTask

                    case PageAction.ApproveAQTask:
                        {
                            status = ProjectTaskController.ApproveAQTask(IdAppUser, actionParameters.GetInt("IdTask"), actionParameters.GetInt("IdTransition"));
                            message = !status ? "Approve AQ Task Error" : "";

                            return new ProcessActionResult
                            {
                                Status = status,
                                Message = message,
                                Data = null
                            };
                        }

                    #endregion

                    #region AssignAQTaskForReview

                    case PageAction.AssignAQTaskForReview:
                        {
                            status = ProjectTaskController.AssignAQTaskForReview(IdAppUser, actionParameters.GetInt("IdTask"), actionParameters.GetInt("IdTransition"));

                            message = !status ? "Assign AQ Task For Review Error" : "";

                            return new ProcessActionResult
                            {
                                Status = status,
                                Message = message,
                                Data = null
                            };
                        }

                    #endregion

                    #region CancelAQTask

                    case PageAction.CancelAQTask:
                        {
                            status = ProjectTaskController.CancelAQTask(IdAppUser, actionParameters.GetInt("IdTask"), actionParameters.GetInt("IdTransition"));
                            message = !status ? "Cancel AQ Task Error" : "";

                            return new ProcessActionResult
                            {
                                Status = status,
                                Message = message,
                                Data = null
                            };
                        }

                        #endregion
                }
            }
			catch (Exception ex)
			{
				ExceptionLogger.LogException( new CRMException(string.Format("ProcessAction [{0}] - actionParameters [{1}]", Enum.GetName(typeof(PageAction), action), LeadManagementHelper.Serialize(actionParameters)), ex));
				return new ProcessActionResult
				{
					Status = false, Message = "ErrorProcessingAction"
				};
			}

			return new ProcessActionResult
			{
				Status = false, Message = "ErrorProcessingAction"
			};
		}

		#endregion
	   
	}

}