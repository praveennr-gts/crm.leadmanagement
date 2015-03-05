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
        //public static List<KeyValuePair<string, int>> GetReports(int IdAccount, int IdAccountGroup)
        //{
        //    List<KeyValuePair<string, int>> reports = new List<KeyValuePair<string, int>>();
        //    SqlParameter[] parameters = new SqlParameter[]
        //                                   {
        //                                       new SqlParameter("@IdAccount", IdAccount),
        //                                       new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                               
        //                                   };
        //    try
        //    {
        //        DataSet reportlist = DbHelperSQL.RunProcedure("usp_Report_GetReports", parameters, "Reports");
        //        if (reportlist != null)
        //        {
        //            reports.AddRange(from DataRow record in reportlist.Tables[0].Rows
        //                             select
        //                                 new KeyValuePair<string, int>(Convert.ToString(record["ReportName"]),
        //                                                                Convert.ToInt32(record["IdReport"])));
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogger.LogException(new CRMException("GetReports", ex));

        //    }

        //    return reports;
            

        //}

        public static List<ReportConfig> GetReports(int IdAccount, int IdAccountGroup)
        {
            List<ReportConfig> reports = new List<ReportConfig>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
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
        public static ReportData RunReport(string Procedure, IEnumerable<SqlParameter> SQLParams)
         {
             ReportData report = new ReportData();
             
             try
             {
                 DataSet reportData = DbHelperSQL.RunProcedure(Procedure, SQLParams.ToArray(), "ReportData");
                 if (reportData != null)
                 {
                     DataTable dt = reportData.Tables[0];
                     //DataRow row = reportData.Tables[0].Rows[0];
                     return new ReportData(dt);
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
                    widgetData.Add(new KeyValuePair<string, int>("Dough 91", 91));
                    widgetData.Add(new KeyValuePair<string, int>("Nicole 84", 84));
                    widgetData.Add(new KeyValuePair<string, int>("Mitch 201", 201));
                    widgetData.Add(new KeyValuePair<string, int>("John 58", 58));
                    widgetData.Add(new KeyValuePair<string, int>("Niraj 15", 15));

                    return widgetData;

                    string procedure = Convert.ToString(widgetProcedure.Tables[0].Rows[0]["StoredProcedureName"]);
                    List<SqlParameter> sqlParams = (from KeyValuePair<string, object> entry in Parameters
                                                select
                                                    new SqlParameter("@" + entry.Key,entry.Value)).ToList();

                    sqlParams.Add(new SqlParameter("@IdAccount", IdAccount));
                    sqlParams.Add(new SqlParameter("@IdAccountGroup", IdAccountGroup));
                    sqlParams.Add(new SqlParameter("@IdAgent", IdAgent));

                    
                    DataSet widgetDs = DbHelperSQL.RunProcedure(procedure, sqlParams.ToArray(), "WidgetData");
                    if(widgetDs!=null)
                    {
                        widgetData.AddRange(from DataRow record in widgetDs.Tables[0].Rows
                                     select
                                         new KeyValuePair<string, int>(Convert.ToString(record["DisplayName"]), Convert.ToInt32(record["DisplayValue"])));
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
    }
    

}