using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Microsoft.Exchange.WebServices.Data;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
    public class CrmContact
    {
        #region Fields and Properties
        

        public int IdContact { get; set; }
        public int IdParentContact { get; set; }
        public int IdAccount { get; set; }
        public int IdAccountGroup { get; set; }
        public string IdAgent { get; set; }
        public string Tag { get; set; }

        public bool Active { get; set; }
      
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        
        //TODO : alter contact and contact related procedures to return the following fields...
        public string ExternalSyncId { get; set; }
        public DateTime DateModified { get; set; }
		
		#endregion

		#region Constructors
		public CrmContact()
        {
            
        }
        public CrmContact(DataRow Record)
        {
            IdContact = Convert.ToInt32(Record["IdContact"]);
            IdAccount = Convert.ToInt32(Record["IdAccount"]);
            IdAgent = (!Record.Table.Columns.Contains("IdAgent") || Record["IdAgent"] is DBNull)
                          ? ""
                          : Convert.ToString(Record["IdAgent"]);
            IdAccountGroup = Convert.ToInt32(Record["IdAccountGroup"]);
            Active = Convert.ToBoolean(Record["Active"]);
            Name = Convert.ToString(Record["Name"]);
            Email = Convert.ToString(Record["ContactEmail"]);
            Phone = Convert.ToString(Record["Phone"]);

            ExternalSyncId = (!Record.Table.Columns.Contains("ExternalSyncId") || Record["ExternalSyncId"] is DBNull)
                                 ? ""
                                 : Convert.ToString(Record["ExternalSyncId"]);
            DateModified = (!Record.Table.Columns.Contains("DateModified") || Record["DateModified"] is DBNull)
                               ? new DateTime()
                               : Convert.ToDateTime(Record["DateModified"]);
        }

        public CrmContact(Contact ExchangeContact)
        {

        }
        #endregion

    }

    static public class ContactController
    {
        #region GetContacts
        public static List<CrmContact> GetContacts(string AuthenticationToken)
        {
            List<CrmContact> contacts = new List<CrmContact>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
												new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};
            try
            {
                DataSet userContacts = DbHelperSQL.RunProcedure("usp_Utility_ProcessExchangeContact", parameters, "Contacts");
                if (userContacts != null)
                {
                    contacts.AddRange(from DataRow record in userContacts.Tables[0].Rows select new CrmContact(record));
                    return contacts;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new EWSException(String.Format("CRM Agent Retrieving contacts for {0} Error ", AuthenticationToken), ex));
               
            }
            return null;
        }
        #endregion
        #region Update Contact's ExternalSyncId
        public static bool UpdateContactExternalSyncId(String AuthenticationToken, int IdContact, string ExternalSyncId)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContact", IdContact),
                                                new SqlParameter("@ExternalSyncId", ExternalSyncId),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateContactExternalSyncId", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("usp_CRM_UpdateContactExternalSyncId IdContact {0}", IdContact), ex));
            }
            return false;
        }
		#endregion

		#region Update Contact
		public static bool UpdateContact(String AuthenticationToken,
                                            int IdContact, 
                                            DateTime? DateModified, 
                                            string Name = null,
                                            string Email = null,
                                            string Phone = null)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContact", IdContact),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Phone", Phone),
                                                new SqlParameter("@DateModified", DateModified),                                                
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_EWS_UpdateContact", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("UpdateContact IdContact {0}", IdContact), ex));
            }
            return false;
        }
        #endregion

        #region AddContacts
        public static List<int> AddContacts(IEnumerable<Contact> NewOutlookEvents, AppUser AppUser, List<CrmContact> crmContacts )
        {
            List<int> newIds = new List<int>();
                
            foreach(Contact c in NewOutlookEvents )
            {
                CrmContact crmContact =
                           crmContacts.FirstOrDefault(A => A.ExternalSyncId == c.Id.UniqueId);
                if(crmContact == null)
                {
                    try
                    {
                        string phone = EwsUtility.TryGetPhone(c);
                        string email = EwsUtility.TryGetEmail(c);
                        string name = EwsUtility.TryGetName(c);

                        if (String.IsNullOrEmpty(email) && String.IsNullOrEmpty(name))
                            continue;

                        int id = AddContact(AppUser, name, email, phone, c.Id.UniqueId, c.LastModifiedTime);
                        newIds.Add(id);

                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new EWSException(String.Format("AddContact for  {0} [outlook id {1}]", AppUser.AuthenticationToken, c.Id.UniqueId), ex));
                    }
                }
                
                  
            }

            return newIds;
        }

        private static int AddContact(AppUser AppUser,
                                 string Name,
                                 string Email,
                                 string Phone,
                                 string ExternalSyncId, 
                                 DateTime DateModified)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", String.IsNullOrEmpty(AppUser.IdAgent)? null:AppUser.IdAgent),
                                                new SqlParameter("@IdAccount", AppUser.IdAccount),
                                                new SqlParameter("@IdAccountGroup", AppUser.IdAccountGroup),
                                                new SqlParameter("@IdAppUser", AppUser.IdAppUser),
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Phone", Phone),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@DateModified", DateModified),
                                                new SqlParameter("@ExternalSyncId", ExternalSyncId),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};
            try
            {
                ExceptionLogger.LogException(new EWSException("usp_CRM_EWS_CreateContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_EWS_CreateContact", parameters, "Contact");
                return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"]);
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("AddContact for  {0}", AppUser.AuthenticationToken), ex));
            }
            return -1;
        }
		#endregion

		#region DeleteContacts
		public static bool DeleteContact(String AuthenticationToken,
											int IdContact,
											DateTime? DateModified
											)
		{
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdContact", IdContact),
												new SqlParameter("@DateModified", DateModified),
												new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};
			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_EWS_DeleteContact", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("DeleteContact IdContact {0}", IdContact), ex));
			}
			return false;
		}
		public static void DeleteContacts(String AuthenticationToken, IEnumerable<CrmContact> ToBeDeletedInCrm )
        {
           
            foreach (CrmContact contact in ToBeDeletedInCrm)
            {
                DeleteContact(AuthenticationToken, contact.IdContact, DateTime.Now);
            }
        }
        #endregion
    }

}
