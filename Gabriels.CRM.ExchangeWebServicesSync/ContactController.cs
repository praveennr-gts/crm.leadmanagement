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
using Gabriels.CRM.BusinessLayer.EWS;
using Gabriels.CRM.BusinessLayer.Entities.EWS;
using Gabriels.CRM.ModuleContainer;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using Container = Gabriels.CRM.ModuleContainer.Container;
using Task = System.Threading.Tasks.Task;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
    public class CrmContact_
    {
        #region Fields and Properties
        
        public int IdContact { get; set; }
        public int IdAccount { get; set; }
        public int IdAccountGroup { get; set; }
        public string IdAgent { get; set; }
       
        public bool Active { get; set; }
      
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        
        //TODO : alter contact and contact related procedures to return the following fields...
        public string ExternalSyncId { get; set; }
        public DateTime DateModified { get; set; }
		
		#endregion

		#region Constructors
		public CrmContact_()
        {
            
        }
        public CrmContact_(DataRow Record)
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

        public CrmContact_(Contact ExchangeContact)
        {

        }
        #endregion

    }

    static public class ContactController
    {
      

        #region AddContacts
        public static void AddContacts(IEnumerable<Contact> NewOutlookEvents, AppUser AppUser, List<CrmContact> crmContacts )
        {
			Parallel.ForEach(NewOutlookEvents, c =>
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

						if (!string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(name))						{

						    AddContact(AppUser, name, email, phone, c.Id.UniqueId, c.LastModifiedTime);                           

						}
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new EWSException(String.Format("AddContact for  {0} [outlook id {1}]", AppUser.AuthenticationToken, c.Id.UniqueId), ex));
					}
				}
			});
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

				var idContact = (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
					? Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"])
					: -1;
                                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("AddContact for  {0}", AppUser.AuthenticationToken), ex));
            }
            return -1;
        }
		#endregion

		#region DeleteContacts
		public static bool DeleteContact(int IdAppUserContext,
											int IdContact,
											DateTime? DateModified
											)
		{
            var ewsContactsBL = Container.Resolve<IEWSContactsBL>();          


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
		public static void DeleteContacts(int IdAppUserContext, IEnumerable<CrmContact> ToBeDeletedInCrm )
        {

            var ewsContactsBL = Container.Resolve<IEWSContactsBL>();
            Parallel.ForEach(ToBeDeletedInCrm, contact =>
			{
				DeleteContact(IdAppUserContext, contact.IdContact, DateTime.Now);
			});
        }
        #endregion
    }

}
