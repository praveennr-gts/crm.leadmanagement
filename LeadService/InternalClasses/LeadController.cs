using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
namespace Gabriels.CRM.LeadService
{
    public static class LeadController
    {
       
        public static bool ProcessLead(Lead Lead)
        {


            var connection = new SqlConnection(BaseConfiguration.CRMConnectionString);
            var command = new SqlCommand
            {
                CommandText = "usp_CRM_SaveLead",
                CommandType = CommandType.StoredProcedure,
                Connection = connection
            };

            command.Parameters.Add("@IdWebsite", SqlDbType.Int).Value = Lead.IdWebsite;
            command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Lead.Name;
            command.Parameters.Add("@Email", SqlDbType.NVarChar).Value = Lead.Email;
            command.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = Lead.Phone;
            command.Parameters.Add("@Message", SqlDbType.NVarChar).Value = Lead.Message;
            command.Parameters.Add("@IdAgents", SqlDbType.NVarChar).Value = Lead.IdAgents;
            command.Parameters.Add("@ContactIdAgent", SqlDbType.NVarChar).Value = Lead.ContactIdAgent;
            command.Parameters.Add("@IdRecord", SqlDbType.NVarChar).Value = Lead.IdRecord;
            command.Parameters.Add("@IdUser", SqlDbType.Int).Value = Lead.IdUser;
            command.Parameters.Add("@SEOUrl", SqlDbType.NVarChar).Value = Lead.SEOUrl;
            command.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Lead.Title;
            command.Parameters.Add("@RecordType", SqlDbType.Int).Value = (int)Lead.RecordType;
            command.Parameters.Add("@RequestDateTime", SqlDbType.NVarChar).Value = Lead.RequestDateTime;
            
            //serializing the command for quick test in sql 
            //maybe comment it out later
            string parameters = "";
                foreach(SqlParameter p in command.Parameters)
                {
                    parameters += String.Format("{0}='{1}', ", p.ParameterName, p.Value);
                }
                string storedProcTextForTesting = string.Format("{0} {1}", command.CommandText, parameters);

            try
            {
                connection.Open();
                object returnedValue = command.ExecuteScalar();

            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException("Trying to open connection and execute usp_CRM_SaveLead[" + storedProcTextForTesting + "]", ex));
            }
            finally
            {
                command.Dispose();
                connection.Close();
            }

            return true;
        }

    }
}
