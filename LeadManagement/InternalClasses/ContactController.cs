using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;

namespace LeadManagement.InternalClasses
{
	public static class ContactController
	{
		#region Authorization

	    	public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

	    #endregion


        #region GetQuickSearchResult
        [RequiresAuthentication]
        public static List<QuickSearchResult> GetQuickSearchResult(string Term)
		{
            var currentUser = AuthenticationManager.CurrentUser;           
            string AuthenticationToken = currentUser.Token;

            var quickSearchResults = new List<QuickSearchResult>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@Term", Term)
			};

			try
			{
				var quicksearch = DbHelperSQL.RunProcedure("usp_CRM_GetQuickSearchResult", parameters, "QuickSearchResult");

				if (quicksearch != null && quicksearch.Tables.Count > 0)
				{
					quickSearchResults.AddRange(from DataRow record in quicksearch.Tables[0].Rows select new QuickSearchResult(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("CRM QuickSearch Result error", ex));
			}

			return quickSearchResults;
		}

        #endregion


        #region GetContactContext
        [RequiresAuthentication]
        public static Dictionary<string, object> GetContactContext(string IdContact, bool? IncludeCompanyDetails = null)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string AuthenticationToken = currentUser.Token;

            var contactContext = new Dictionary<string, object>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", string.IsNullOrEmpty(IdAgent) ? null : IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdContacts", IdContact),
                new SqlParameter("@IncludeCompanyDetails", IncludeCompanyDetails.HasValue? (object)IncludeCompanyDetails.Value : null)

            };

			try
			{
				var userContact = DbHelperSQL.RunProcedure("usp_CRM_GetContactsWithFilter", parameters, "Contact");
				if (userContact != null && userContact.Tables.Count > 0)
				{
					contactContext =
						userContact.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>()
							.ToDictionary(Column => Column.ColumnName, Column => userContact.Tables[0].Rows[0][Column.ColumnName]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM Retrieving contact context for {0} Error ", IdContact), ex));
			}

			return contactContext;
		}

        #endregion

        #region GetContacts

        [RequiresAuthentication]
        public static FilteredTableSearchResult GetCustomerLeads(string IdAgent = null)
        {
            // init return values
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            IdAgent = (currentUser.RecordType == RecordType.Agent) ? currentUser.IdUser : IdAgent;
            
            var leads = new List<Lead>();
            var totalResults = 0;

            // init query parameters
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAgent", IdAgent),
                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                new SqlParameter("@IdAccount", IdAccount)
                
            };

            try
            {
                ExceptionLogger.LogException(new CRMException("usp_CRM_GTS_GetCustomers  " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var userContacts = DbHelperSQL.RunProcedure("usp_CRM_GTS_GetCustomers ", parameters, "Customers");

                // if any data
                if (userContacts != null)
                {
                    leads.AddRange(userContacts.Tables[0].AsEnumerable().Select(Record => new Lead(Record)));
                    // read total results
                    totalResults = (int)userContacts.Tables[0].Rows[0]["TotalResults"];

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(
                        string.Format("CRM Agent Retrieving customers for {0} Error ",
                            string.IsNullOrEmpty(IdAgent) ? IdAccount.ToString() : IdAgent), ex));

            }

            return new FilteredTableSearchResult { Data = leads, TotalResults = totalResults };

        }

        #endregion

        #region GetPredefinedTagValues
        [RequiresAuthentication]
        public static List<string> GetPredefinedTagValues()
		{
            
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
        
            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup)
			};

			try
			{
				var tags = DbHelperSQL.RunProcedure("usp_CRM_GetPredefinedTags", parameters, "Tags");
				if (tags.Tables.Count > 0)
				{
					var rows = tags.Tables[0].Rows;

					// the id is unique identifier we should have one contact
					if (rows.Count > 0)
					{
						var record = rows[0];

						return
							Convert.ToString(Convert.ToString(record["PredefinedTags"]))
								.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
								.ToList();
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("CRM GetPredefinedTagValues {0}", IdAccount), ex));
			}

			return new List<string>();
		}

        #endregion

        #region GetContactGroups
        [RequiresAuthentication]
        public static List<ContactGroup> GetContactGroups(string IdAgentPassed = null)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            
            var contactGroups = new List<ContactGroup>();
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : IdAgentPassed;
            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var groups = DbHelperSQL.RunProcedure("usp_CRM_GetContactGroup", parameters, "ContactGroups");
				if (groups != null)
				{
					contactGroups.AddRange(from DataRow record in groups.Tables[0].Rows select new ContactGroup(record));

					// order first 10 by id 
					// order the rest alphabetically
					var systemGroups =
						contactGroups.Where(Group => Group.IdContactGroup <= 10).OrderBy(Group => Group.IdContactGroup).ToList();
					var customGroups =
						contactGroups.Where(Group => Group.IdContactGroup > 10).OrderBy(Group => Group.IdContactGroup).ToList();

					for (var ind = 0; ind < systemGroups.Count; ind++)
					{
						customGroups.Insert(ind, systemGroups[ind]);
					}
					return customGroups;
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("usp_CRM_GetContactGroup for {0}", IdAppUser), ex));

			}
			return contactGroups;
		}

        #endregion

        #region GetContactTagsCount
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetContactTagsCount()
		{
            var currentUser = AuthenticationManager.CurrentUser;            
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;           
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            var result = new List<KeyValuePair<string, int>>();

			IDataParameter[] parameters =
			{
				// TODO: review if this parameter is needed
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var tagCount = DbHelperSQL.RunProcedure("usp_Report_GetContactTagCount", parameters, "TagCount");
				if (tagCount != null)
				{
					result.AddRange(from DataRow record in tagCount.Tables[0].Rows
									select (new KeyValuePair<string, int>(Convert.ToString(record["Tag"]), Convert.ToInt32(record["Contacts"]))));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("ContactController GetContactTagsCount  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount,
							IdAccountGroup), ex));
			}

			return result;
		}

        #endregion

        #region GetContactTags
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetContactTags(string IdAgentPassed = null)
		{
            // init results
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : IdAgentPassed;
            var result = new List<KeyValuePair<string, int>>();

			// init query parameters
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAgent", IdAgent)
			};

			try
			{
				var tags = DbHelperSQL.RunProcedure("usp_CRM_GetContactTags", parameters, "Tags");

				// if any data
				if (tags != null)
				{
					result.AddRange(tags.Tables[0].AsEnumerable().Select(Record => new KeyValuePair<string, int>(Convert.ToString(Record["Tag"]), Convert.ToInt32(Record["Count"]))));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("ContactController GetContacTags  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
			}

			// return results
			return result;
		}

        #endregion


        #region AddContactGroup
        [RequiresAuthentication]
        public static int AddContactGroup(string Name, string Description, string IsShared)
		{
            string strSqlProcedureLog = "";
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            //agent are not allowed to add the group = the check is on ajax page, prob. added later...
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@Name", Name),
				new SqlParameter("@IsShared", IsShared),
				new SqlParameter("@Description", Description)
			};

			try
			{
                strSqlProcedureLog = "usp_CRM_CreateContactGroup " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                var ds = DbHelperSQL.RunProcedure("usp_CRM_CreateContactGroup", parameters, "group");
				return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContactGroup"]);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("AddContactGroup IdAccount {0}", IdAccount), ex));
			}

			return -1;
		}

        #endregion

        #region AddShowingAgent
        [RequiresAuthentication]
        public static int AddShowingAgent(string Name, string Email, string Phone, string ExtraInfo)
		{
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@Email", Email),
				new SqlParameter("@Phone", Phone),
				new SqlParameter("@Name", Name),
				new SqlParameter("@ExtraInfo", string.IsNullOrEmpty(ExtraInfo) ? "{}" : ExtraInfo)
			};

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_Listing_CreateShowingAgent", parameters, "IdContact");
				return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"]);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("Add Showing Agent IdAccount {0}-{1}", IdAccount, IdAccountGroup), ex));
			}

			return -1;
		}

        #endregion

        #region MoveContactGroup

        public static bool MoveContactGroup(string IdContacts, string IdContactGroup)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdContacts", IdContacts)

			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_MoveContactGroup", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("UpdateContact IdContac {0} Move to Group {1} ", IdContacts, IdContactGroup), ex));
			}

			return false;
		}

		#endregion


		#region DeleteContact

		public static bool DeleteContact(int IdContact)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContact", IdContact)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteContact", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("DeleteContact IdContact {0}", IdContact), ex));
			}

			return false;
		}

        #endregion

        #region DeleteContactGroup
        [RequiresAuthentication]
        public static bool DeleteContactGroup(int IdContactGroup)
		{
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            IDataParameter[] parameters =
			{
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAgent", IdAgent)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteContactGroup", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					string.Format("DeleteContactGroup IdContactGroup {0}", IdContactGroup), ex));
			}

			return false;
		}

        #endregion


        #region ConvertToLead
        [RequiresAuthentication]
        public static KeyValuePair<int, string> ConvertContactToLead( int IdContact)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@IdContact", IdContact)
			};

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_CRM_ConvertContactToLead", parameters, "Lead");
				var idlead = Convert.ToInt32(ds.Tables[0].Rows[0]["IdLead"]);
				return new KeyValuePair<int, string>(idlead,
					idlead > -1 ? "" : Convert.ToString(ds.Tables[0].Rows[0]["ErrorMessage"]));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("ConvertContactToLead AuthenticationToken {0}", AuthenticationToken), ex));
			}

			return new KeyValuePair<int, string>(-1, "DB Error");
		}

        #endregion


        #region TagContacts
        [RequiresAuthentication]
        internal static bool TagContacts(string IdContacts, string Tag)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@IdContacts", IdContacts),
				new SqlParameter("@Tag", Tag)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_BatchUpdateContactTag", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("TagContacts IdContactws [{0}] - tag {1}", IdContacts, Tag), ex));
			}

			return false;
		}

        #endregion

        #region RemoveContactsTag
        [RequiresAuthentication]
        public static bool RemoveContactsTag(string Tag)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RemoveTags))
                return false;

	        int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

	        IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", !string.IsNullOrEmpty(currentUser.IdAgent) ? currentUser.IdAgent : string.Empty),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@Tag", Tag)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_Remove_ContactTag", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					string.Format("RemoveContactsTag agent [{0}] - tag {1}", currentUser.IdAgent, Tag), ex));
			}

			return false;
		}

		#endregion
	}
}