using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement{
    public class CustomWidgetConfig
    {
        #region fields
        public int IdCustomWidget { get; set; }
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

        }
        public CustomWidgetConfig()
        {
        }
        #endregion
    }
    public static class CustomWidgetController
    {
        #region Get Widgets

        public static List<KeyValuePair<int, string>> GetCustomWidgetConfigurations(int IdAccount, int IdAccountGroup)
        {
            List<KeyValuePair<int, string>> widgets = new List<KeyValuePair<int, string>>();
            KeyValuePair<int, string> w = new KeyValuePair<int, string>(1000, "BHHS Dashboard Widget");
            widgets.Add(w);
            return widgets;
        }
        public static CustomWidgetConfig GetCustomWidgetConfigurationById(int IdWidget)
        {
            CustomWidgetConfig widget = new CustomWidgetConfig();
            //add procedure name and remove comments
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCustomWidget", IdWidget)
                                            };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetCustomWidgetConfigurationById", parameters, "widgets");
                if (result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0)
                {
                    return new CustomWidgetConfig(result.Tables[0].Rows[0]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetCustomWidgetConfigurationById {0}", IdWidget), ex));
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