using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
   
    public static class ReportController
    {
        #region GetReports
        public static List<ReportConfig> GetReports(int IdAccount, int IdAccountGroup, string IdAgent = null)
        {
            List<ReportConfig> reports = new List<ReportConfig>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                               
                                           };
            try
            {
                DataSet reportlist = DbHelperSQL.RunProcedure("usp_Report_GetReports", parameters, "Reports");
                if (reportlist != null)
                {
                    reports.AddRange(from DataRow record in reportlist.Tables[0].Rows
                                     select
                                         new ReportConfig(record));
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
        public static ReportData RunReport(int IdWebsite, string Procedure, IEnumerable<SqlParameter> SQLParams)
         {
             ReportData report = new ReportData();
             
             try
             {
                 DataSet reportData = DbHelperSQL.RunProcedure(Procedure, SQLParams.ToArray(), "ReportData");
                 if (reportData != null)
                 {
                     DataTable dt = reportData.Tables[0];
                     //DataRow row = reportData.Tables[0].Rows[0];
                     //find distinct
                     /*
                     var distinctMonths = (from r in dt.AsEnumerable()
                                           select r["Date Closed"]).Distinct().OrderBy(Date => Date);

                     var distinctAgents =
                         (from r in dt.AsEnumerable() select r["Sales Agent Name"]).Distinct().OrderBy(Agent => Agent);

                     var allAffinityRevenueEntries = from r in dt.AsEnumerable()
                                                     select r["Affinity Revenue"];
                     var allXcelerateRevenueEntries = from r in dt.AsEnumerable()
                                                     select r["Xcelerate Revenue"];
                     foreach(var month in distinctMonths)
                     {
                         
                         
                         var subtotalAffinity = from r in dt.AsEnumerable()
                                                where r["Date Closed"] == month
                                                select r["Affinity Revenue"];

                         var subtotalXcelerate = from r in dt.AsEnumerable()
                                                 where r["Date Closed"] == month
                                                 select r["Xcelerate Revenue"];

                      

                         DataRow dr = dt.NewRow();
                         dr["Date Closed"] = month + " SubTotal:";
                         dr["Affinity Revenue"] = subtotalAffinity.Sum(X => Convert.ToDecimal(X));
                         dr["Xcelerate Revenue"] = subtotalXcelerate.Sum(X => Convert.ToDecimal(X));
                         dt.Rows.Add(dr);


                     }

                     DataView dv = dt.DefaultView;
                     dv.Sort = "Date Closed ASC, Affinity Revenue ASC, Xcelerate Revenue";
                     dt = dv.ToTable();
                     */
                     return new ReportData(dt, IdWebsite);
                 }

             }
             catch (Exception ex)
             {
                 ExceptionLogger.LogException(new CRMException("Get ReportData", ex));

             }

             return report;
         }

        #endregion

        public static List<WidgetConfig> GetWidgetsConfigurations(int IdAccount, int IdAccountGroup, string IdAgent = null)
        {
            List<WidgetConfig> widgets = new List<WidgetConfig>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAgent", IdAgent) 
                                               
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

        public static List<KeyValuePair<string, int>> GetWidgetData(ActionParams Parameters, int IdAccount, int IdAccountGroup, string IdAgent = null)
        {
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
                                                           new SqlParameter("@IdAgent", IdAgent)
                                                       };
                    sqlParams.AddRange(keys.Where(T=>T.ToUpper()!= "IDCHARTWIDGET").Select(T => new SqlParameter("@" + T, Parameters.GetString(T))));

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

        public static bool RunReportAction(string AuthenticationToken, string Action, string Id)
        {
            return true;

            SqlParameter[] parameters = new SqlParameter[]
                                                       {
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                               new SqlParameter("@Id", Id),
                                               new SqlParameter("@Action", Action)                                            
                                              };

            try
            {
                DataSet ActionReportResultData = DbHelperSQL.RunProcedure("usp_Report_RunActionReport", parameters, "ActionReport");
                if (ActionReportResultData != null)
                {
                    //what will you pass here - I need Status 
                    return true;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Error Running  usp_Report_RunActionReport {0}, {1}, {2}", AuthenticationToken, Id, Action), ex));

            }

            return false;
        }
    }
    

}