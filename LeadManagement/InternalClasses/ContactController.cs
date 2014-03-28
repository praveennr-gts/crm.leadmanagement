using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class ContactController
    {
        #region GetContacts
        public static List<Contact> GetContacts(UserType UserType, string IdUser, int IdAccount, int IdAccountGroup)
        {

            List<Contact> contacts = new List<Contact>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", (UserType==UserType.Agent)? IdUser:null),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet agentContacts = DbHelperSQL.RunProcedure("usp_CRM_GetContacts", parameters, "Contacts");
                if (agentContacts != null)
                {
                    contacts.AddRange(from DataRow record in agentContacts.Tables[0].Rows select new Contact(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Agent Retrieving contacts for {0} Error ", IdUser), ex));

            }
            return contacts;

        }
        #endregion
    }
}