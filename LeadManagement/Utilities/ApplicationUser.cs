using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Web;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Utilities
{
	public class ApplicationUser
	{
		public static ApplicationUser Current => FromContext(HttpContext.Current);

		private static ApplicationUser FromContext(HttpContext context)
		{
			return context?.User?.Identity == null
				? null
				: context.User.Identity.IsAuthenticated && context.User.Identity is ClaimsIdentity
					? AuthenticationManager.GetLoginUser(((ClaimsIdentity)context.User.Identity).FindFirst(ClaimTypes.Sid).Value)
					: null;
		}

		public int IdAppUser { get; protected set; }
		public string Token { get; protected set; }

		public int IdAccount { get; protected set; }
		public int IdAccountGroup { get; protected set; }
		public RecordType RecordType { get; protected set; }

		public List<string> RestrictedViews { get; protected set; }
		public Configuration Configuration { get; protected set; }

		public string AppUserName { get; protected set; }
		public string FirstName { get; protected set; }
		public string LastName { get; protected set; }
		public string Email { get; set; }

		public string ContactEmail { get; set; }
		public string ContactMobile { get; set; }
		public string ContactWebsite { get; set; }
		
		public string RealtorProfileUrl { get; set; }
		public string LeadRoutingEnabled { get; set; }
		public string HeaderLogo { get; set; }

		public bool GoogleSyncEnabled { get; set; }

		public string IdNotificationPreference { get; set; }

		public string FacebookUrl { get; set; }
		public string TwitterUrl { get; set; }
		public string LinkedInUrl { get; set; }
		public string InstagramUrl { get; set; }

		public Website Website { get; }
		public int IdPermissionGroup { get; }
		public string IdUser { get; set; }
		public string Name { get; protected set; }
		public string Phone { get; protected set; }
		public string OfficePhone { get; protected set; }
		public string PhotoUrl { get; protected set; }
		public string AgentDecodeSpokenLanguages { get; protected set; }
		public string ProfileImageUrl { get; set; }

		#region Constructor

		public ApplicationUser(
			int idAppUser,
			string appUserName,
			string firstName,
			string lastName,
			int idAccountGroup,
			string idUser,
			int idAccount,
			string userEmail,
			string token,
			int idPermissionGroup,
			string restrictedViews,
			string userFacebookUrl,
			string userTwitterUrl,
			string userLinkedInUrl,
			string userRealtorProfileUrl,
			Website website,
			RecordType recordType,
			string configuration = null,
			bool googleSyncEnabled = false,
			string templateHeaderLogo = "",
			string idNotificationPreference = "1",
			string userContactEmail = null,
			string userContactMobile = null,
			string userContactWebsite = null,
			string userInstagramUrl = null)
		{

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

			IdUser = idUser;

			switch (recordType)
			{
				case RecordType.Virtual:
				{
					IDataParameter[] parameters =
					{
						new SqlParameter("@IdAccount", idAccount),
						new SqlParameter("@IdAccountGroup", idAccountGroup)
					};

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
				default:
				{
					//Agent and Broker
					var ds = DbHelperSQL.RunProcedure("usp_Utility_GetAgentByAuthenticationToken",
						new IDataParameter[] {new SqlParameter("@AuthenticationToken", Token)}, "record");

					if (ds.Tables[0].Rows.Count > 0)
					{
						var row = ds.Tables[0].Rows[0];

						Name = row["AgentName"].ToString();
						Phone = row["AgentPhonePrimary"].ToString();
						OfficePhone = row["AgentPhoneOffice"].ToString();
						PhotoUrl = string.IsNullOrEmpty(row["AgentPhoto"].ToString())
							? "http://npgimages.gabriels.net/CRM/emails/profile.png"
							: row["AgentPhoto"].ToString();
						AgentDecodeSpokenLanguages = row.Table.Columns.Contains("AgentDecodeSpokenLanguages")
							? row["AgentDecodeSpokenLanguages"].ToString()
							: "";
						ProfileImageUrl = row["ProfileImageUrl"].ToString();
					}
					else
					{
						ExceptionLogger.LogException(
							new CRMException(
								string.Format("User initialization: no record returned for WebsiteId [{0}], CRM UserId [{1}], Token [{2}] ",
									Website.IdWebsite, IdUser, Token)));
					}

					break;
				}
			}
		}

		#endregion
	}
}