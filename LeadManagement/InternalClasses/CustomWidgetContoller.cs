using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public class CustomWidgetConfig
    {


        public int IdWidget { get; set; }
        public String Name { get; set; }
        public string DefaultSettings { get; set; }
        public string ConfigurationSettings { get; set; }
        public string Description { get; set; }
        public string WrapperTemplatePath { get; set; }

        public CustomWidgetConfig(DataRow Record)
        {
            this.IdWidget = Convert.ToInt32(Record["IdWidget"]);
            this.Name = Convert.ToString(Record["Name"]);
            this.DefaultSettings = Convert.ToString(Record["DefaultSettings"]);
            this.ConfigurationSettings = Convert.ToString(Record["ConfigurationSettings"]);
            this.Description = Convert.ToString(Record["Description"]);
            this.WrapperTemplatePath = Convert.ToString(Record["WrapperTemplatePath"]);

        }
        public CustomWidgetConfig()
        {
        }
    }
    public static class CustomWidgetController
    {
        #region Get Widgets

        public static List<CustomWidgetConfig> GetCustomWidgetConfigurations(int IdAccount, int IdAccountGroup)
        {
            List<CustomWidgetConfig> widgets = new List<CustomWidgetConfig>();
            CustomWidgetConfig w = new CustomWidgetConfig();
            w.IdWidget = 1;
            w.Name = "Dashboard Ad Banner Widget";
            w.Description = "Advertisement Banner on Dashboard Page";
            w.DefaultSettings = "";
            w.ConfigurationSettings = "";
            w.WrapperTemplatePath = "/widgets/adbanner";
            widgets.Add(w);

            //add procedure name and remove comments
            //SqlParameter[] parameters = new SqlParameter[]
            //                                {
            //                                    new SqlParameter("@IdAccount", IdAccount),
            //                                    new SqlParameter("@IdAccountGroup", IdAccountGroup)
            //                                };
            //try
            //{
            //    DataSet result = DbHelperSQL.RunProcedure("", parameters, "widgets");
            //    if (result.Tables.Count > 0)
            //    {
            //        widgets.AddRange(from DataRow record in result.Tables[0].Rows select new CustomWidgetConfig(record));
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ExceptionLogger.LogException(new CRMException(String.Format("CRM GetPredefinedTagValues {0}", IdAccount), ex));
            //}

            return widgets;
        }
        #endregion

    }
}