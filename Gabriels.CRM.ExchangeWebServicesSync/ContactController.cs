using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Exchange.WebServices.Data;
using Gabriels.CRM.ModuleContainer;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.Contacts.EWS;
using Gabriels.CRM.ModuleContainer;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using Container = Gabriels.CRM.ModuleContainer.Container;
using Task = System.Threading.Tasks.Task;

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

        public static List<CrmContact> GetContacts(int IdAppUserContext)
        {
            List<CrmContact> contacts = new List<CrmContact>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
												new SqlParameter("@IdAppUserContext", IdAppUserContext),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};
            try
            {
                DataSet userContacts = DbHelperSQL.RunProcedure("usp_Utility_ProcessExchangeContact", parameters, "Contacts");
                if (userContacts != null && userContacts.Tables != null && userContacts.Tables.Count > 0 && userContacts.Tables[0].Rows != null && userContacts.Tables[0].Rows.Count > 0)
                {
                    contacts.AddRange(from DataRow record in userContacts.Tables[0].Rows select new CrmContact(record));
                    return contacts;
                }
				return new List<CrmContact>();
			}
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("CRM Agent Retrieving contacts for {0} Error ", IdAppUserContext), ex));
               
            }
            return null;
        }
        #endregion

        #region Update Contact's ExternalSyncId

		public static bool UpdateContactExternalSyncId(string authenticationToken, int idContact, string externalSyncId)
		{
			var parameters = new SqlParameter[]
			{
				new SqlParameter("@IdContact", idContact),
				new SqlParameter("@ExternalSyncId", externalSyncId),
				new SqlParameter("@AuthenticationToken", authenticationToken),
				new SqlParameter("@SyncProviderType", Base.SyncProviderType)
			};
			try
			{
				var rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateContactExternalSyncId", parameters, out rowsAffected);
				return rowsAffected > 0;

				//TODO: should be replaced with
				//return await _contactsBL.UpdateContactExternalSyncId(authenticationToken, idContact, externalSyncId, syncProviderType) > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new EWSException($"usp_CRM_UpdateContactExternalSyncId IdContact {idContact}", ex));
			}

			return false;
		}

		#endregion

		#region Update Contact
		public static bool UpdateContact(int IdAppUserContext,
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
                                                new SqlParameter("@IdAppUserContext", IdAppUserContext),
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
        public static async Task AddContacts(IEnumerable<Contact> NewOutlookEvents, AppUser AppUser, List<CrmContact> crmContacts )
        {
			Parallel.ForEach(NewOutlookEvents, async c =>
			{
				CrmContact crmContact =
						   crmContacts.FirstOrDefault(A => A.ExternalSyncId == c.Id.UniqueId);
				if (crmContact == null)
				{
					try
					{
						string phone = EwsUtility.TryGetPhone(c);
						string email = EwsUtility.TryGetEmail(c);
						string name = EwsUtility.TryGetName(c);

						if (!string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(name))
						{

						    await AddContact(AppUser, name, email, phone, c.Id.UniqueId, c.LastModifiedTime);
                           

						}
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new EWSException(String.Format("AddContact for  {0} [outlook id {1}]", AppUser.AuthenticationToken, c.Id.UniqueId), ex));
					}
				}
			});
        }

        private static async Task<int> AddContact(AppUser AppUser,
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

				var idContact = (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
					? Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"])
					: -1;
                if(idContact > 0)
                {
                    var ewsContactsBL = Container.Resolve<IEWSContactsBL>();
                    // can we use here BL entity 
                  
                    await ewsContactsBL.CreateContactAsync(idContact);
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("AddContact for  {0}", AppUser.AuthenticationToken), ex));
            }
            return -1;
        }
		#endregion

		#region DeleteContacts
		public static async Task<bool> DeleteContact(int IdAppUserContext,
											int IdContact,
											DateTime? DateModified
											)
		{
            var ewsContactsBL = Container.Resolve<IEWSContactsBL>();
            await ewsContactsBL.DeleteByIdAsync(IdContact);

            SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdContact", IdContact),
												new SqlParameter("@DateModified", DateModified),
												new SqlParameter("@IdAppUserContext", IdAppUserContext),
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
		public static async void DeleteContacts(int IdAppUserContext, IEnumerable<CrmContact> ToBeDeletedInCrm )
        {

            var ewsContactsBL = Container.Resolve<IEWSContactsBL>();
            Parallel.ForEach(ToBeDeletedInCrm, async contact =>
			{
				await DeleteContact(IdAppUserContext, contact.IdContact, DateTime.Now);
			});
        }
        #endregion
    }

}
