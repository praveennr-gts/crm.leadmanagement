
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.Utilities;
namespace Gabriels.CRM.LeadManagement
{
    public class FormConfig {
        #region Fields and Properties

        public int IdCustomForm { get; set; }
        public string FormConfigData { get; set; }
        public string Name { get; set; }
        public string GroupName { get; set; }
        public string Description { get; set; }        
        public string Active { get; set; }

        public FormConfig(DataRow Record)
        {
            IdCustomForm = (Record.Table.Columns.Contains("IdCustomForm")) ? Convert.ToInt32(Record["IdCustomForm"]) : 0;
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            FormConfigData = (Record.Table.Columns.Contains("FormConfigData")) ? Convert.ToString(Record["FormConfigData"]) : "";
            GroupName = (Record.Table.Columns.Contains("GroupName")) ? Convert.ToString(Record["GroupName"]) : "";
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
            Active = (Record.Table.Columns.Contains("Active")) ? Convert.ToString(Record["Active"]) : "";
        }
        public FormConfig()
        {

        }

        #endregion
    }
    public static class FormController
    {

        #region Get Config
        [RequiresAuthentication]
        public static List<FormConfig> GetFormConfigurations()
        {
            var currentUser = ApplicationUser.Current;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            List<FormConfig> customForms = new List<FormConfig>();

            SqlParameter[] parameters = new SqlParameter[]                                               
                                                {
                                                  
                                                   new SqlParameter("@IdAccount", IdAccount),
                                                   new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                                  
                                                };

            try
            {
                DataSet formconfig = DbHelperSQL.RunProcedure("usp_CRM_GetCustomForms", parameters, "FormConfig");
                if (formconfig != null)
                {
                    customForms.AddRange(from DataRow record in formconfig.Tables[0].Rows select new FormConfig(record));
                   
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("GetFormConfigs", ex));

            }

            return customForms;

        }
        public static FormConfig GetFormConfigurationById(int IdFormType, int IdAccount, int IdAccountGroup, string IdAgent = null)
        {

           
            SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                   new SqlParameter("@IdFormType", IdFormType),
                                                   new SqlParameter("@IdAccount", IdAccount),
                                                   new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                   new SqlParameter("@IdAgent", IdAgent)
                                                };

            try
            {
                DataSet formconfig = DbHelperSQL.RunProcedure("", parameters, "FormConfig");
                if (formconfig != null)
                {
                    return new FormConfig(formconfig.Tables[0].Rows[0]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("GetFormConfig", ex));

            }

            return new FormConfig();

        }
        #endregion

        #region PushCustomFormSubmission
        [RequiresAuthentication]
        public static bool PushCustomFormSubmission(int IdCustomForm, string SubmissionData) {

            var currentUser = ApplicationUser.Current;
            string AuthenticationToken = currentUser.Token;

            try
            {
                int rowsAffected = 0;

                SqlParameter[] parameters = new SqlParameter[]
                                               {
                                                   new SqlParameter("@IdCustomForm", IdCustomForm),
                                                   new SqlParameter("@SubmissionData", SubmissionData),
                                                   new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                               };

                rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_PushCustomFormSubmission", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("FormController PushCustomFormSubmission  Error FormData [\n{0}\n]", SubmissionData), ex));

            }
            return false;

        }
        #endregion

    }
}