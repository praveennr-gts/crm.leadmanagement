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

namespace Gabriels.CRM.LeadManagement
{
   
    public static class ReportController
    {
		#region Authorization

	    public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

	    #endregion

        #region GetReports
        [RequiresAuthentication]
        public static List<ReportConfig> GetReports()
        {
			AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewReports });

            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            List<ReportConfig> reports = new List<ReportConfig>();
            SqlParameter[] parameters = {
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                               
                                           };
            try
            {
                DataSet reportlist = DbHelperSQL.RunProcedure("usp_Report_GetReports", parameters, "Reports");
                if (reportlist != null)
                {
                    reports.AddRange(from DataRow record in reportlist.Tables[0].Rows 
									 select new ReportConfig(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("GetReports", ex));
            }

            return reports;


        }
        #endregion

        #region Get ReportData by IdReport
        public static ReportConfig GetReportConfigById(int IdReport)
        {
            ReportConfig report = new ReportConfig();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdReport", IdReport)
                                           };
            try
            {
                DataSet reportConfig = DbHelperSQL.RunProcedure("usp_Report_GetReportById", parameters, "reportConfig");
                if (reportConfig != null)
                {
                    DataRow row = reportConfig.Tables[0].Rows[0];
                    return new ReportConfig(row);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Get GetReportConfigById", ex));

            }

            return report;

        }
        #endregion

        #region Run Procedure
        [RequiresAuthentication]
        public static ReportData RunReport(int IdReport, ActionParams ActionParameters)
         {

            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            int IdAppUser = currentUser.IdAppUser;
            int IdWebsite = currentUser.Website.IdWebsite;

            //add permission support to view reports for all agents
            if(ActionParameters.Exists("IdAgent") && 
                String.IsNullOrEmpty(ActionParameters.GetString("IdAgent")) &&
                !AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewReportsAllAgents }))
            {
                throw new Exception("Permissions");
            }

            //null option is passed to view reports for all designers
            if (ActionParameters.Exists("IdDesigner") &&
                ActionParameters.GetObjectOrNull("IdDesigner") == null &&
                !AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewReportsAllDesigners }))
            {
                throw new Exception("Permissions");
            }


            var config = GetReportConfigById(IdReport);
            if (config.IdReport <= 0) return null;

            var Procedure = config.StoredProcedureName;
            var SQLParams = new List<SqlParameter>();
            var prm =
                config.StoredProcedureParams.Where(
                    s => s != "" || s != "IdAccount" || s != "IdAccountGroup" || s != "IdUser").
                    ToArray();
            if (prm.Length > 0)
            {
                SQLParams.AddRange(from param in prm
                                    select new SqlParameter(param, ActionParameters.GetObjectOrNull(param)));
            }

            SQLParams.Add(new SqlParameter("IdAccount", IdAccount));
            SQLParams.Add(new SqlParameter("IdAccountGroup", IdAccountGroup));
            SQLParams.Add(new SqlParameter("IdUser", IdAppUser));
            ReportData report = new ReportData();
             
             try
             {
                 DataSet reportData = DbHelperSQL.RunProcedure(Procedure, SQLParams.ToArray(), "ReportData");
                 if (reportData != null)
                 {
                     DataTable dt = reportData.Tables[0];                    
                     return new ReportData(dt, IdWebsite);
                 }

             }
             catch (Exception ex)
             {
                 ExceptionLogger.LogException(new CRMException("Get ReportData", ex));
                return null;
             }
             return report;
         }

        #endregion
        [RequiresAuthentication]
        public static List<WidgetConfig> GetWidgetsConfigurations(string Type = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            List<WidgetConfig> widgets = new List<WidgetConfig>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@Type", Type)

                                           };
            try
            {
                DataSet widgetsConfigs = DbHelperSQL.RunProcedure("usp_CRM_GetChartWidgetConfiguration", parameters, "Widgets");
                if (widgetsConfigs != null)
                {
                    widgets.AddRange(from DataRow record in widgetsConfigs.Tables[0].Rows
                                     select
                                         new WidgetConfig(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("GetReports", ex));

            }
            return widgets;
        }
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetWidgetData(ActionParams Parameters)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            int IdAppUser = currentUser.IdAppUser;

            List<KeyValuePair<string, int>> widgetData = new List<KeyValuePair<string, int>>();
            
            int idChartWidget = Parameters.GetInt("IdChartWidget");

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdChartWidget", idChartWidget)
                                           };
            try
            {
                DataSet widgetProcedure = DbHelperSQL.RunProcedure("usp_CRM_GetChartWidgetConfigurationById", parameters, "widgetProcedure");
                if (widgetProcedure != null )
                {
                    string procedure = Convert.ToString(widgetProcedure.Tables[0].Rows[0]["StoredProcedureName"]);

                    string[] keys = Parameters.GetAllKeys();
                    List<SqlParameter> sqlParams = new List<SqlParameter>
                                                       {
                                                           new SqlParameter("@IdAccount", IdAccount),
                                                           new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                           new SqlParameter("@IdAgent", IdAgent),
                                                           new SqlParameter("@IdAppUser", IdAppUser)
                                                       };
                    sqlParams.AddRange(keys.Where(T=>T.ToUpper()!= "IDCHARTWIDGET").Select(T => new SqlParameter("@" + T, String.IsNullOrEmpty(Parameters.GetString(T)) ?null: Parameters.GetString(T))));
                    string strSqlProcedureLog = String.Join(" ,", sqlParams.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                    ExceptionLogger.LogException(new CRMException("GetWidgetData " + strSqlProcedureLog));

                    DataSet widgetDs = DbHelperSQL.RunProcedure(procedure, sqlParams.ToArray(), "WidgetData");
                    if(widgetDs!=null)
                    {
                        widgetData.AddRange(from DataRow record in widgetDs.Tables[0].Rows
                                     select
                                         new KeyValuePair<string, int>(Convert.ToString(record["DisplayName"]) + " " + Convert.ToString(record["DisplayValue"]), Convert.ToInt32(record["DisplayValue"])));
                      return widgetData;

                    }
                   

                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("GetWidgetdata", ex));

            }
            return null;
        }

        public static bool RunReportAction(string Action, string Id)
        {
            

            SqlParameter[] parameters = new SqlParameter[]
                                                       {
                                               new SqlParameter("@IdObject", Id),
                                               new SqlParameter("@Action", Action)                                            
                                              };

            try
            {
                DataSet reportAction = DbHelperSQL.RunProcedure("usp_Report_ProcessReportAction", parameters, "reportAction");
                if (reportAction != null && reportAction.Tables.Count > 0 && reportAction.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToInt16(reportAction.Tables[0].Rows[0]["ProcessStatus"])==1;
                  
                }              

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Error Running  usp_Report_RunActionReport {0}, {1}", Id, Action), ex));

            }

            return false;
        }
    }
    

}