using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement{
    public class CustomWidgetConfig
    {
        #region fields
        public int IdCustomWidget { get; set; }
        public int IdCustomWidgetTemplate { get; set; }
        public String Name { get; set; }
        public string DefaultConfiguration { get; set; }
        public string WidgetConfiguration { get; set; }
        #endregion
        #region Constructors
        public CustomWidgetConfig(DataRow Record)
        {
            this.IdCustomWidget = Convert.ToInt32(Record["IdCustomWidget"]);
            this.Name = Convert.ToString(Record["Name"]);
            this.DefaultConfiguration = Convert.ToString(Record["DefaultConfiguration"]);
            this.WidgetConfiguration = Convert.ToString(Record["WidgetConfiguration"]);
            this.IdCustomWidgetTemplate = Convert.ToInt32(Record["IdCustomWidgetTemplate"]);
        }
        public CustomWidgetConfig()
        {
        }
        #endregion
    }
    public static class CustomWidgetController
    {
		#region Authorization

	    public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

	    #endregion

        #region Get Widgets
        [RequiresAuthentication]
        public static List<CustomWidgetConfig> GetCustomWidgetConfigurations ()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            if (!AuthorizationManager.IsUserAuthorized(PermissionKey.EditWidgets))
                return null;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            
            List<CustomWidgetConfig> widgets = new List<CustomWidgetConfig>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                            };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetCustomWidgets", parameters, "widgets");
                if (result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0)
                {
                    widgets.AddRange(from DataRow record in result.Tables[0].Rows select new CustomWidgetConfig(record));
                    return widgets;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetCustomWidgets {0}-{1}", IdAccount, IdAccountGroup), ex));
            }

            return null;
            
        }
        [RequiresAuthentication]
        public static CustomWidgetConfig GetCustomWidgetByIdWidgetTemplate(int IdWidgetTemplate)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

            CustomWidgetConfig widget = new CustomWidgetConfig();
            //add procedure name and remove comments
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCustomWidgetTemplate", IdWidgetTemplate),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                            };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetCustomWidgetConfigurationByIdWidgetTemplate", parameters, "widgets");
                if (result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0)
                {
                    return new CustomWidgetConfig(result.Tables[0].Rows[0]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetCustomWidgetByIdWidgetTemplate {0}", IdWidgetTemplate), ex));
            }

            return null;
        }
        #endregion

        public static bool UpdateCustomWidgetbyId(int IdCustomWidget, string WidgetConfiguration)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdCustomWidget", IdCustomWidget),
                                               new SqlParameter("@WidgetConfiguration", WidgetConfiguration)
                                           };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCustomWidgetConfigurationById", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateCustomWidgetbyId  Error - IdCustomWidget [{0} - {1}]", IdCustomWidget, WidgetConfiguration), ex));

            }return false;

        }
    }
}