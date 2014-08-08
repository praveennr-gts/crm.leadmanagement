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

    }
    

}