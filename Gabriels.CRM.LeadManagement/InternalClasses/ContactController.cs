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

        #region GetContactContextByIdLead

        public static Dictionary<string, object> GetContactContextByIdLead(int idLead)
        {
	        var contactContext = new Dictionary<string, object>();

	        IDataParameter[] parameters =
	        {
		        new SqlParameter("@IdLead", idLead),
		        new SqlParameter("@IdAppUserContext", AuthenticationManager.CurrentUser.CurrentContext.IdAppUserContext)
	        };

	        try
	        {
		        var userContact = DbHelperSQL.RunProcedure("usp_CRM_GetContactByIdLead", parameters, "Contact");
		        if (userContact != null && userContact.Tables.Count > 0)
		        {
			        contactContext = userContact.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>().ToDictionary(
				        column => column.ColumnName,
				        column => userContact.Tables[0].Rows[0][column.ColumnName]);
		        }
	        }
	        catch (Exception ex)
	        {
		        ExceptionLogger.LogException(new CRMException(
			        $"CRM Retrieving contact context for Lead {idLead} Error ", ex));
	        }

	        return contactContext;
        }

        #endregion

      		
		#region GetContactTagsCount
        public static List<KeyValuePair<string, int>> GetContactTagsCount()
		{
            var currentUser = AuthenticationManager.CurrentUser;            
            int IdAccount = currentUser.CurrentContext.IdAccount;
            int IdAccountGroup = currentUser.CurrentContext.IdAccountGroup;           
            string IdAgent = currentUser.CurrentContext.IdAgent;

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
        
        #region AddShowingAgent
        public static int AddShowingAgent(string Name, string Email, string Phone, string ExtraInfo)
		{
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.CurrentContext.IdAccount;
            int IdAccountGroup = currentUser.CurrentContext.IdAccountGroup;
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
	}
}