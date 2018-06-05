using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;
using System.Transactions;
using Gabriels.CRM.ModuleContainer;
using Gabriels.CRM.BusinessLayer.TimeZone;
using System.Threading.Tasks;

namespace LeadManagement.InternalClasses
{
	public static class ContactController
	{
		#region Authorization

	    	public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

	    #endregion

        #region ContactPhones
        public static bool RemoveContactPhone(int IdContactPhone)
        {
           
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactPhone", IdContactPhone)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_RemoveContactPhoneByIdContactPhone " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))). ToArray())));
                DbHelperSQL.RunProcedure("usp_RemoveContactPhoneByIdContactPhone", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM RemoveContactPhone Result error", ex));
            }
            return false;
        }
        public static bool UpdateContactPhone(int IdContactPhone, int IdPhoneType, string Phone, bool Verified)
        {
           
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactPhone", IdContactPhone),
                new SqlParameter("@IdPhoneType", IdPhoneType),
                new SqlParameter("@Phone", Phone),
                new SqlParameter("@Verified", Verified)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_UpdateContactPhone " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))). ToArray())));
                DbHelperSQL.RunProcedure("usp_UpdateContactPhone", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM UpdateContactPhone Result error", ex));
            }
            return false;
        }
        public static int AddContactPhone(int IdContact, int IdPhoneType, string Phone, bool Verified)
        {
           
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@IdPhoneType", IdPhoneType),
                new SqlParameter("@Phone", Phone),
                new SqlParameter("@Verified", Verified)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_AddContactPhone " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))). ToArray())));
                var result = DbHelperSQL.RunProcedure("usp_AddContactPhone", parameters, "result");
                if (result != null && result.Tables.Count > 0)
                {
                    return Convert.ToInt32(result.Tables[0].Rows[0]["IdContactPhone"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM AddContactPhone Result error", ex));
            }
            return -1;
        }
        public static bool SetContactPhonePrimary(int IdContact, int IdContactPhone)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@IdContactPhone", IdContactPhone)
                
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_SetContactPhonePrimary " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))). ToArray())));
                DbHelperSQL.RunProcedure("usp_SetContactPhonePrimary", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM SetContactPhonePrimary Result error", ex));
            }
            return false;
        }
        public static List<ContactPhoneType> GetContactPhoneTypes() {
            
            List<ContactPhoneType> phoneTypes = new List<ContactPhoneType>();
            IDataParameter[] parameters =  {};
            try
            {
               
                ExceptionLogger.LogException(new CRMException("usp_GetContactPhoneTypes " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))). ToArray())));
                var contactPhoneTypes = DbHelperSQL.RunProcedure("usp_GetContactPhoneTypes", parameters, "ContactPhoneType");

                if (contactPhoneTypes != null && contactPhoneTypes.Tables.Count > 0)
                {
                    phoneTypes.AddRange(from DataRow record in contactPhoneTypes.Tables[0].Rows select new ContactPhoneType(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactPhoneTypes Result error", ex));
            }
          

            return phoneTypes;
        }
        public static List<ContactPhone> GetContactPhonesByIdContact(int IdContact)
        {
            
            List<ContactPhone> phones = new List<ContactPhone>();
            IDataParameter[] parameters =
           {
                new SqlParameter("@IdContact", IdContact)
            };
            try
            {
                
                ExceptionLogger.LogException(new CRMException("usp_GetContactPhonesByIdContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))). ToArray())));
                var contactPhone = DbHelperSQL.RunProcedure("usp_GetContactPhonesByIdContact", parameters, "ContactPhoneType");

                if (contactPhone != null && contactPhone.Tables.Count > 0)
                {
                    phones.AddRange(from DataRow record in contactPhone.Tables[0].Rows select new ContactPhone(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactPhonesByIdContact Result error", ex));
            }


            return phones;
        }

        #endregion

        #region ContactListings
        public static List<ContactListingInfo> GetContactListingsByIdContact(int IdContact)
        {
            List<ContactListingInfo> listings = new List<ContactListingInfo>();
            
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_GetContactListingsByIdContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))). ToArray())));
                var contactlistings = DbHelperSQL.RunProcedure("usp_GetContactListingsByIdContact", parameters, "ContactListings");

                if (contactlistings != null && contactlistings.Tables.Count > 0)
                {
                    listings.AddRange(from DataRow record in contactlistings.Tables[0].Rows select new ContactListingInfo(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactListingsByIdContact Result error", ex));
            }            
            return listings;
        }

        public static bool RemoveContactListing(int IdContact, string IdListing)
        {

            List<ContactType> contactTypes = new List<ContactType>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@IdListing", IdListing)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_RemoveContactListing " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_RemoveContactListing", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactListingsByIdContact Result error", ex));
            }
            return false;
        }
        public static bool AddContactListing(int IdContact, string IdListing, string ListingAddress)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@IdListing", IdListing),
                new SqlParameter("@ListingAddress", ListingAddress)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_AddContactListing " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_AddContactListing", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactListingsByIdContact Result error", ex));
            }
            return false;
        }
        #endregion

        #region ContactTypes

        [RequiresAuthentication]
        public static List<ContactType> GetContactTypesByIdWebsite()
        {
            //should we require idwebsite as a parameter, or should we pass it from fe?

            var currentUser = AuthenticationManager.CurrentUser;
            int IdWebsite = currentUser.Website.IdWebsite;

            List<ContactType> contactTypes = new List<ContactType>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdWebsite", IdWebsite)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_Configuration_ContactTypes " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var contacttype = DbHelperSQL.RunProcedure("usp_Configuration_ContactTypes", parameters, "ContactTypes");

                if (contacttype != null && contacttype.Tables.Count > 0)
                {
                    contactTypes.AddRange(from DataRow record in contacttype.Tables[0].Rows select new ContactType(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactTypes Result error", ex));
            }

            return contactTypes;
        }

        public static List<ContactType> GetContactTypesByIdContact(int IdContact)
        {
            
            List<ContactType> contactTypes = new List<ContactType>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_GetContactTypesByIdContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var contacttype = DbHelperSQL.RunProcedure("usp_GetContactTypesByIdContact", parameters, "ContactTypes");

                if (contacttype != null && contacttype.Tables.Count > 0)
                {
                    contactTypes.AddRange(from DataRow record in contacttype.Tables[0].Rows select new ContactType(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactTypesByIdContact Result error", ex));
            }

            return contactTypes;
        }
       
        public static bool RemoveContactContactType(int IdContact, int IdContactType)
        {

            List<ContactType> contactTypes = new List<ContactType>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@IdContactType", IdContactType)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_RemovedContact_ContactType " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_RemovedContact_ContactType", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM RemoveContactContactType Result error", ex));
            }
            return false;
        }

        public static bool AddContactContactType(int IdContact, int IdContactType)
        {

            List<ContactType> contactTypes = new List<ContactType>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@IdContactType", IdContactType)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_AddContact_ContactType " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var result = DbHelperSQL.RunProcedure("usp_AddContact_ContactType", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM RemoveContactContactType Result error", ex));
            }
            return false;
        }
        #endregion

        #region ContactCompanies
        [RequiresAuthentication]
        public static List<ContactCompany> GetContactCompaniesByIdWebsite()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdWebsite = currentUser.Website.IdWebsite;
            List<ContactCompany> contactcompanies = new List<ContactCompany>();
            
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdWebsite", IdWebsite)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_GetContactCompaniesByIdWebsite " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var companies = DbHelperSQL.RunProcedure("usp_GetContactCompaniesByIdWebsite", parameters, "ContactCompanies");

                if (companies != null && companies.Tables.Count > 0)
                {
                    contactcompanies.AddRange(from DataRow record in companies.Tables[0].Rows select new ContactCompany(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactCompaniesByIdWebsite Result error", ex));
            }

           
            return contactcompanies;

        }
        [RequiresAuthentication]
        public static bool AddContactCompany(int IdContact, int IdWebsite, string Name, int? EmployeeCount) {
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    int IdCompany = AddCompany(IdWebsite, Name, EmployeeCount);
                    if(IdCompany > 0)
                    {
                        if (UpdateContact(IdContact, IdCompany:IdCompany))
                        {
                            tran.Complete();
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Complete AEProject  error", ex));
            }

            return false;

        }
        [RequiresAuthentication]
        private static int AddCompany(int IdWebsite, string Name, int? EmployeeCount)
        {
            //will return idcompany - is it going to be called separatelly
            List<ContactType> contactTypes = new List<ContactType>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdWebsite", IdWebsite),
                new SqlParameter("@Name", Name),
                new SqlParameter("@EmployeeCount", EmployeeCount.HasValue ? (object) EmployeeCount.Value : null)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_AddContactCompany " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var company = DbHelperSQL.RunProcedure("usp_AddContactCompany", parameters, "company");
                if (company != null && company.Tables.Count > 0)
                {
                    return Convert.ToInt32(company.Tables[0].Rows[0]["IdCompany"]);                    
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM AddContactCompany Result error", ex));
            }
            return -1;
        }
        public static bool UpdateContactCompany(int IdCompany, string Name, int? EmployeeCount)
        {

            List<ContactType> contactTypes = new List<ContactType>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdCompany", IdCompany),
                new SqlParameter("@Name", Name),
                new SqlParameter("@EmployeeCount", EmployeeCount.HasValue ? (object) EmployeeCount.Value : null)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_UpdateContactCompany " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_UpdateContactCompany", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM UpdateContactCompany Result error", ex));
            }
            return false;
        }
        #endregion

        #region ContactEmails
        public static bool RemoveContactEmail(int IdContactEmail)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactEmail", IdContactEmail)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_RemoveContactEmailByIdContactEmail " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_RemoveContactEmailByIdContactEmail", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM RemoveContactEmail Result error", ex));
            }
            return false;
        }
        public static bool UpdateContactEmail(int IdContactEmail, string Email, bool Verified)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactEmail", IdContactEmail),
                new SqlParameter("@Email", Email),
                new SqlParameter("@Verified", Verified)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_UpdateContactEmail " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_UpdateContactEmail", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM UpdateContactEmail Result error", ex));
            }
            return false;
        }
        public static bool SetContactEmailPrimary(int IdContact, int IdContactEmail)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@IdContactEmail", IdContactEmail)

            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_SetContactEmailPrimary " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_SetContactEmailPrimary", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM SetContactEmailPrimary Result error", ex));
            }
            return false;
        }
        public static int AddContactEmail(int IdContact,  string Email, bool Verified)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),                
                new SqlParameter("@Email", Email),
                new SqlParameter("@Verified", Verified)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_AddContactEmail " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var result = DbHelperSQL.RunProcedure("usp_AddContactEmail", parameters, "result");
                if (result != null && result.Tables.Count > 0)
                {
                    return Convert.ToInt32(result.Tables[0].Rows[0]["IdContactEmail"]);
                }
               
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM AddContactEmail Result error", ex));
            }
            return -1;
        }
        public static List<ContactEmail> GetContactEmailsByIdContact(int IdContact)
        {
            List<ContactEmail> emails = new List<ContactEmail>();
            IDataParameter[] parameters =
           {
                new SqlParameter("@IdContact", IdContact)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_GetContactEmailsByIdContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var contactEmails = DbHelperSQL.RunProcedure("usp_GetContactEmailsByIdContact", parameters, "ContactEmails");

                if (contactEmails != null && contactEmails.Tables.Count > 0)
                {
                    emails.AddRange(from DataRow record in contactEmails.Tables[0].Rows select new ContactEmail(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactEmailsByIdContact Result error", ex));
            }


            return emails;
        }
        #endregion

        #region ContactAddress
        public static bool UpdateContactAddress(int IdContactAddress, string Address1, string Address2, string City, string State, string Zip, string Country)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactAddress", IdContactAddress),
                new SqlParameter("@Address1", Address1),
                new SqlParameter("@Address2", Address2),
                new SqlParameter("@City", City),
                new SqlParameter("@State", State),
                new SqlParameter("@Zip", Zip),
                new SqlParameter("@Country", Country)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_UpdateContactAddress " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_UpdateContactAddress", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM UpdateContactAddress Result error", ex));
            }
            return false;
        }
        public static bool RemoveContactAddress(int IdContactAddress)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactAddress", IdContactAddress)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_RemoveContactAddressByIdContactAddress " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_RemoveContactAddressByIdContactAddress", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM RemoveContactAddress Result error", ex));
            }
            return false;
        }
        public static int AddContactAddress(int IdContact, string Address1, string Address2, string City, string State, string Zip, string Country)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@Address1", Address1),
                new SqlParameter("@Address2", Address2),
                new SqlParameter("@City", City),
                new SqlParameter("@State", State),
                new SqlParameter("@Zip", Zip),
                new SqlParameter("@Country", Country)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_AddContactAddress " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var result = DbHelperSQL.RunProcedure("usp_AddContactAddress", parameters, "result");
                if (result != null && result.Tables.Count > 0)
                {
                    return Convert.ToInt32(result.Tables[0].Rows[0]["IdContactAddress"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM AddContactAddress Result error", ex));
            }
            return -1;
        }
        public static List<ContactAddress> GetContactAddressesByIdContact(int IdContact)
        {
            List<ContactAddress> addresses = new List<ContactAddress>();
            IDataParameter[] parameters =
           {
                new SqlParameter("@IdContact", IdContact)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_GetContactAddressByIdContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var contactAddresses = DbHelperSQL.RunProcedure("usp_GetContactAddressByIdContact", parameters, "ContactAddresses");

                if (contactAddresses != null && contactAddresses.Tables.Count > 0)
                {
                    addresses.AddRange(from DataRow record in contactAddresses.Tables[0].Rows select new ContactAddress(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactAddressesByIdContact Result error", ex));
            }


            return addresses;
        }
        #endregion

        #region ContactFamilyMember
        public static bool UpdateContactFamilyMember(int IdContactFamilyMember, string Name, int IdContactRelationshipType, string Birthday, string Notes)
        {
            var timezoneBL = Container.Resolve<ITimeZoneBL>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactFamilyMember", IdContactFamilyMember),
                new SqlParameter("@Name", Name),
                new SqlParameter("@IdContactRelationshipType", IdContactRelationshipType),
                new SqlParameter("@Birthday",timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(Birthday), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
                new SqlParameter("@Notes", Notes)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_UpdateContactFamilyMember " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_UpdateContactFamilyMember", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM UpdateContactFamilyMember Result error", ex));
            }
            return false;
        }
        public static bool RemoveContactFamilyMember(int IdContactFamilyMember)
        {
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContactFamilyMember", IdContactFamilyMember)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_RemoveContactFamilyMember " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DbHelperSQL.RunProcedure("usp_RemoveContactFamilyMember", parameters, "result");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM RemoveContactFamilyMember Result error", ex));
            }
            return false;
        }
        public static int AddContactFamilyMember(int IdContact, string Name, int IdContactRelationshipType, string Birthday, string Notes)
        {
            var timezoneBL = Container.Resolve<ITimeZoneBL>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@Name", Name),
                new SqlParameter("@IdContactRelationshipType", IdContactRelationshipType),
                new SqlParameter("@Birthday",timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(Birthday), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
                new SqlParameter("@Notes", Notes)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_AddcontactFamilyMember " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var result = DbHelperSQL.RunProcedure("usp_AddcontactFamilyMember", parameters, "result");                
                if (result != null && result.Tables.Count > 0)
                {
                    return Convert.ToInt32(result.Tables[0].Rows[0]["IdContactFamilyMember"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM AddContactFamilyMember Result error", ex));
            }
            return -1;
        }
        public static List<ContactFamilyMember> GetContactFamilyMembersByIdContact(int IdContact)
        {
            List<ContactFamilyMember> familyMember = new List<ContactFamilyMember>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdContact", IdContact)
            };
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_GetContactFamilyMembersByIdContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var contactfamily = DbHelperSQL.RunProcedure("usp_GetContactFamilyMembersByIdContact", parameters, "ContactFamily");

                if (contactfamily != null && contactfamily.Tables.Count > 0)
                {
                    familyMember.AddRange(from DataRow record in contactfamily.Tables[0].Rows select new ContactFamilyMember(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactFamilyMembersByIdContact Result error", ex));
            }


            return familyMember;
        }

        public static List<ContactRelationshipType> GetContactRelationshipTypes()
        {

            List<ContactRelationshipType> types = new List<ContactRelationshipType>();
            IDataParameter[] parameters = {};
            try
            {
                ExceptionLogger.LogException(new CRMException("usp_CRM_GetContactRelationshipTypes " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var relTypes = DbHelperSQL.RunProcedure("usp_CRM_GetContactRelationshipTypes", parameters, "ContactRelationshipTypes");

                if (relTypes != null && relTypes.Tables.Count > 0)
                {
                    types.AddRange(from DataRow record in relTypes.Tables[0].Rows select new ContactRelationshipType(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM GetContactRelationshipTypes Result error", ex));
            }


            return types;
        }
        #endregion

        
        #region GetQuickSearchResult
        [RequiresAuthentication]
        public static List<QuickSearchResult> GetQuickSearchResult(string Term)
		{
            var currentUser = AuthenticationManager.CurrentUser;           
            string AuthenticationToken = currentUser.Token;

            var quickSearchResults = new List<QuickSearchResult>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@Term", Term)
			};

			try
			{
				var quicksearch = DbHelperSQL.RunProcedure("usp_CRM_GetQuickSearchResult", parameters, "QuickSearchResult");

				if (quicksearch != null && quicksearch.Tables.Count > 0)
				{
					quickSearchResults.AddRange(from DataRow record in quicksearch.Tables[0].Rows select new QuickSearchResult(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("CRM QuickSearch Result error", ex));
			}

			return quickSearchResults;
		}

        #endregion


        #region GetContactContext
        [RequiresAuthentication]
        public static Dictionary<string, object> GetContactContext(string IdContact, bool? IncludeCompanyDetails = null)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string AuthenticationToken = currentUser.Token;

            var contactContext = new Dictionary<string, object>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", string.IsNullOrEmpty(IdAgent) ? null : IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdContacts", IdContact),
                new SqlParameter("@IncludeCompanyDetails", IncludeCompanyDetails.HasValue? (object)IncludeCompanyDetails.Value : null)

            };

			try
			{
				var userContact = DbHelperSQL.RunProcedure("usp_CRM_GetContactsWithFilter", parameters, "Contact");
				if (userContact != null && userContact.Tables.Count > 0)
				{
					contactContext =
						userContact.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>()
							.ToDictionary(Column => Column.ColumnName, Column => userContact.Tables[0].Rows[0][Column.ColumnName]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM Retrieving contact context for {0} Error ", IdContact), ex));
			}

			return contactContext;
		}



        #endregion

        #region GetContacts

        [RequiresAuthentication]
        public static FilteredTableSearchResult GetCustomerLeads(string IdAgent = null)
        {
            // init return values
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            IdAgent = (currentUser.RecordType == RecordType.Agent) ? currentUser.IdUser : IdAgent;
            
            var leads = new List<Lead>();
            var totalResults = 0;

            // init query parameters
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAgent", IdAgent),
                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                new SqlParameter("@IdAccount", IdAccount)
                
            };

            try
            {
                ExceptionLogger.LogException(new CRMException("usp_CRM_GTS_GetCustomers  " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var userContacts = DbHelperSQL.RunProcedure("usp_CRM_GTS_GetCustomers ", parameters, "Customers");

                // if any data
                if (userContacts != null)
                {
                    leads.AddRange(userContacts.Tables[0].AsEnumerable().Select(Record => new Lead(Record)));
                    // read total results
                    totalResults = (int)userContacts.Tables[0].Rows[0]["TotalResults"];

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(
                        string.Format("CRM Agent Retrieving customers for {0} Error ",
                            string.IsNullOrEmpty(IdAgent) ? IdAccount.ToString() : IdAgent), ex));

            }

            return new FilteredTableSearchResult { Data = leads, TotalResults = totalResults };

        }

        #endregion

        #region GetContacts

        [RequiresAuthentication]
        public static FilteredTableSearchResult GetContacts(
            string IdContacts = null, 
            string IdAgent = null, 
            int? IdContactGroup = null, 
            string Tag = null, 
            int RecordsFrom = 0, 
            int? RecordsTo = null,
			string SearchTerm = null, 
            string OrderBy = "name",
            bool OrderAscending = true,
            bool? IncludeCompanyDetails = null,
            bool? IncludeLeadDetails = null)
		{
            // init return values
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            IdAgent = (currentUser.RecordType == RecordType.Agent) ? currentUser.IdUser : IdAgent;
           

			bool EnableAgentContactGroup = FeatureConfiguration.IsFeatureEnabled("enableAgentContactGroup");

            bool leadResult = (IncludeLeadDetails.HasValue && IncludeLeadDetails.Value);
            
            var contacts = new List<Contact>();
            var leads = new List<Lead>();

			var totalResults = 0;

			// init query parameters
			IDataParameter[] parameters =
			{
				new SqlParameter("@EnableAgentContactGroup", EnableAgentContactGroup ? "Y" : "N"),
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdContacts", IdContacts),
				new SqlParameter("@IdContactGroup", IdContactGroup.HasValue ? (object) IdContactGroup.Value : null),
				new SqlParameter("@Tag", string.IsNullOrEmpty(Tag) ? null : Tag),
				new SqlParameter("@RecordsFrom", RecordsFrom + 1),
				new SqlParameter("@RecordsTo", RecordsTo.HasValue ? (object) RecordsTo.Value : null),
				new SqlParameter("@SearchTerm", string.IsNullOrEmpty(SearchTerm) ? null : SearchTerm),
				new SqlParameter("@OrderBy", string.IsNullOrEmpty(OrderBy) ? "name" : OrderBy),
				new SqlParameter("@OrderAscending", OrderAscending),
                new SqlParameter("@IncludeCompanyDetails", IncludeCompanyDetails.HasValue? (object)IncludeCompanyDetails.Value : false),
                new SqlParameter("@IncludeLeadDetails", IncludeLeadDetails.HasValue? (object)IncludeLeadDetails.Value : false)
            };

			try
			{
                ExceptionLogger.LogException(new CRMException("usp_CRM_GetContactsWithFilter " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var userContacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactsWithFilter", parameters, "Contacts");
                
				// if any data
				if (userContacts != null)
				{
                    if(leadResult)
                    {
                        //or read leads
                        leads.AddRange(userContacts.Tables[0].AsEnumerable().Select(Record => new Lead(Record)));

                    }
                    else
                    {
                        // read contacts
                        contacts.AddRange(userContacts.Tables[0].AsEnumerable().Select(Record => new Contact(Record)));
                    }
                    // read total results
                    totalResults = (int)userContacts.Tables[0].Rows[0]["TotalResults"];

                }
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("CRM Agent Retrieving contacts for {0} Error ",
							string.IsNullOrEmpty(IdAgent) ? IdAccount.ToString() : IdAgent), ex));

			}

            // return result set
            if (leadResult)
            {
                return new FilteredTableSearchResult { Data =   leads, TotalResults = totalResults };
            }else

                return new FilteredTableSearchResult { Data = contacts, TotalResults = totalResults };

        }

        #endregion

        #region GetContact
        [RequiresAuthentication]
        public static Contact GetContact(int IdContact)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            
            string AuthenticationToken = currentUser.Token;
            

            IDataParameter[] parameters =
			{
				new SqlParameter("@IdContact", IdContact),
				new SqlParameter("@AuthenticationToken", AuthenticationToken)
			};

			try
			{
                ExceptionLogger.LogException(new CRMException("usp_CRM_GetContactById " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var contacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactById", parameters, "Contact");
				if (contacts.Tables.Count > 0)
				{
					var rows = contacts.Tables[0].Rows;

					// the id is unique identifier we should have one contact
					if (rows.Count > 0)
					{
						var record = rows[0];
						Contact contact =  new Contact(record);
                        if (contact.IdContact > 0)
                        {
                            contact.ContactTypes = GetContactTypesByIdContact(IdContact);
                            contact.Phones = GetContactPhonesByIdContact(IdContact);
                            contact.Emails = GetContactEmailsByIdContact(IdContact);
                            contact.Addresses = GetContactAddressesByIdContact(IdContact);
                            contact.Listings = GetContactListingsByIdContact(IdContact);
                            contact.FamilyMembers = GetContactFamilyMembersByIdContact(IdContact);
                        }
                        return contact;
                        //ask about contacttype - company or contact
                    }
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("CRM GetContact {0}", IdContact), ex));
			}

			return null;
		}

		#endregion

		#region GetChildContacts

		public static List<Contact> GetChildContacts(int IdContact)
		{
			var childContacts = new List<Contact>();
			if (IdContact <= 0)
				return childContacts;

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdParentContact", IdContact)
			};

			try
			{
				var contacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactByParentContactId", parameters, "ChildContacts");
				if (contacts != null)
				{
					childContacts.AddRange(from DataRow record in contacts.Tables[0].Rows select new Contact(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("LeadConteroller GetChildContacts  IdContact={0}", IdContact), ex));
			}

			return childContacts;
		}

        #endregion



        #region GetPredefinedTagValues
        [RequiresAuthentication]
        public static List<string> GetPredefinedTagValues()
		{
            
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
        
            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup)
			};

			try
			{
				var tags = DbHelperSQL.RunProcedure("usp_CRM_GetPredefinedTags", parameters, "Tags");
				if (tags.Tables.Count > 0)
				{
					var rows = tags.Tables[0].Rows;

					// the id is unique identifier we should have one contact
					if (rows.Count > 0)
					{
						var record = rows[0];

						return
							Convert.ToString(Convert.ToString(record["PredefinedTags"]))
								.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
								.ToList();
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("CRM GetPredefinedTagValues {0}", IdAccount), ex));
			}

			return new List<string>();
		}

        #endregion

        #region GetShowingAgents
        [RequiresAuthentication]
        public static List<Contact> GetShowingAgents()
		{
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            var contacts = new List<Contact>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),

			};

			try
			{
				var agentContacts = DbHelperSQL.RunProcedure("usp_Listing_GetShowingAgents", parameters, "Contacts");
				if (agentContacts != null)
				{
					contacts.AddRange(from DataRow record in agentContacts.Tables[0].Rows select new Contact(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetShowingAgents for {0} Error ", IdAccount), ex));

			}

			return contacts;
		}

        #endregion


        #region GetContactGroups
        [RequiresAuthentication]
        public static List<ContactGroup> GetContactGroups(string IdAgentPassed = null)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            
            var contactGroups = new List<ContactGroup>();
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : IdAgentPassed;
            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var groups = DbHelperSQL.RunProcedure("usp_CRM_GetContactGroup", parameters, "ContactGroups");
				if (groups != null)
				{
					contactGroups.AddRange(from DataRow record in groups.Tables[0].Rows select new ContactGroup(record));

					// order first 10 by id 
					// order the rest alphabetically
					var systemGroups =
						contactGroups.Where(Group => Group.IdContactGroup <= 10).OrderBy(Group => Group.IdContactGroup).ToList();
					var customGroups =
						contactGroups.Where(Group => Group.IdContactGroup > 10).OrderBy(Group => Group.IdContactGroup).ToList();

					for (var ind = 0; ind < systemGroups.Count; ind++)
					{
						customGroups.Insert(ind, systemGroups[ind]);
					}
					return customGroups;
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("usp_CRM_GetContactGroup for {0}", IdAppUser), ex));

			}
			return contactGroups;
		}

        #endregion

        #region GetContactTagsCount
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetContactTagsCount()
		{
            var currentUser = AuthenticationManager.CurrentUser;            
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;           
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            var result = new List<KeyValuePair<string, int>>();

			IDataParameter[] parameters =
			{
				// TODO: review if this parameter is needed
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var tagCount = DbHelperSQL.RunProcedure("usp_Report_GetContactTagCount", parameters, "TagCount");
				if (tagCount != null)
				{
					result.AddRange(from DataRow record in tagCount.Tables[0].Rows
									select (new KeyValuePair<string, int>(Convert.ToString(record["Tag"]), Convert.ToInt32(record["Contacts"]))));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("ContactController GetContactTagsCount  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount,
							IdAccountGroup), ex));
			}

			return result;
		}

        #endregion

        #region GetContactTags
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetContactTags(string IdAgentPassed = null)
		{
            // init results
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : IdAgentPassed;
            var result = new List<KeyValuePair<string, int>>();

			// init query parameters
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAgent", IdAgent)
			};

			try
			{
				var tags = DbHelperSQL.RunProcedure("usp_CRM_GetContactTags", parameters, "Tags");

				// if any data
				if (tags != null)
				{
					result.AddRange(tags.Tables[0].AsEnumerable().Select(Record => new KeyValuePair<string, int>(Convert.ToString(Record["Tag"]), Convert.ToInt32(Record["Count"]))));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("ContactController GetContacTags  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
			}

			// return results
			return result;
		}

        #endregion


        #region AddContactGroup
        [RequiresAuthentication]
        public static int AddContactGroup(string Name, string Description, string IsShared)
		{
            string strSqlProcedureLog = "";
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            //agent are not allowed to add the group = the check is on ajax page, prob. added later...
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@Name", Name),
				new SqlParameter("@IsShared", IsShared),
				new SqlParameter("@Description", Description)
			};

			try
			{
                strSqlProcedureLog = "usp_CRM_CreateContactGroup " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                var ds = DbHelperSQL.RunProcedure("usp_CRM_CreateContactGroup", parameters, "group");
				return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContactGroup"]);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("AddContactGroup IdAccount {0}", IdAccount), ex));
			}

			return -1;
		}

        #endregion

        #region ProcessAddContact
       
        [RequiresAuthentication]
        public static ContactResult ProcessAddContact(string JsonContactData, bool LeadMode = false) {
            //async would be nice here...
            var contactResult = new ContactResult();
            var leadResult = new ContactResult();

            try
            {
                var Contact = (Contact)LeadManagementHelper.Deserialize(JsonContactData, typeof(Contact));               
                using (TransactionScope tran = new TransactionScope())
                {
                    contactResult = AddContact(Contact);
                   
                    if (contactResult.Id > 0)
                    {
	                    var IdContact = contactResult.Id;
                        foreach (ContactPhone P in Contact.Phones)
                        {
                            int idcontactphone = AddContactPhone(IdContact, P.IdPhoneType, P.Phone, P.Verified);
                            if (idcontactphone < 0)
                                throw new Exception(String.Format("ProcessAddContact AddContactPhone Error {0}, {1}, {2}, {3}", IdContact, P.IdPhoneType, P.Phone, P.Verified));

                            if (P.Primary)
                            {
                                if (!SetContactPhonePrimary(IdContact, idcontactphone))
                                    throw new Exception(String.Format("ProcessAddContact SetContactPhonePrimary Error {0}, {1}, {2}", IdContact, idcontactphone));
                            }
                        }

                        foreach (ContactEmail E in Contact.Emails) //only create
                        {
                            int idcontactemail = AddContactEmail(IdContact, E.Email, E.Verified);

                            if (idcontactemail < 0)
                                throw new Exception(String.Format("ProcessAddContact AddContactEmail Error {0}, {1}, {2}", IdContact, E.Email, E.Verified));
                            
                            if (E.Primary)
                            {
                                if(!SetContactEmailPrimary(IdContact, idcontactemail))
                                    throw new Exception(String.Format("ProcessAddContact SetContactEmailPrimary Error {0}, {1}", IdContact, idcontactemail));
                            }
                        }
                       
                        foreach (ContactAddress P in Contact.Addresses)
                        {
                            if (AddContactAddress(IdContact, P.Address1, P.Address2, P.City, P.State, P.Zip, P.Country) < 0)
                                throw new Exception(String.Format("ProcessAddContact AddContactAddress Error {0}, {1}, {2}, {3}, {4}, {5}, {6}", IdContact, P.Address1, P.Address2, P.City, P.State, P.Zip, P.Country));
                        }
                        foreach (ContactListingInfo P in Contact.Listings)
                        {
                            if (!AddContactListing(IdContact, P.IdListing, P.ListingAddress))
                                throw new Exception(String.Format("ProcessAddContact AddContactListing Error {0}, {1}, {2}", IdContact, P.IdListing, P.ListingAddress));
                        }
                        foreach (ContactFamilyMember P in Contact.FamilyMembers)
                        {
                            if (AddContactFamilyMember(IdContact, P.Name, P.IdContactRelationshipType, P.Birthday, P.Notes) < 0)
                                throw new Exception(String.Format("ProcessAddContact AddContactAddress Error {0}, {1}, {2}", IdContact, P.Name, P.IdContactRelationshipType, P.Birthday, P.Notes));
                        }
	                    if (!contactResult.IsDuplicate)
	                    {
		                    foreach (ContactType T in Contact.ContactTypes)
		                    {
			                    if (!AddContactContactType(IdContact, T.IdContactType))
				                    throw new Exception(String.Format("ProcessAddContact AddContactContactType Error {0}, {1}",
					                    IdContact, T.IdContactType));
		                    }
	                    }

	                    var currentUser = AuthenticationManager.CurrentUser;
                        ContactCompany company = Contact.Company;
                        if(Contact.Company != null && !String.IsNullOrEmpty(Contact.Company.CompanyName))
                        {
                            int IdCompany = AddCompany(currentUser.Website.IdWebsite, company.CompanyName, company.EmployeeCount);
                            if (IdCompany < 0)
                                throw new Exception(String.Format("ProcessAddContact AddCompany Error {0}, {1}, {2}", currentUser.Website.IdWebsite, company.CompanyName, company.EmployeeCount));

                            if (!UpdateContact(IdContact, IdCompany: IdCompany))
                                throw new Exception(String.Format("ProcessAddContact UpdateContact set IdCompany Error {0}, {1}", IdContact, IdCompany));

                        }
                        if (LeadMode)
                        {
                            var Lead = (Lead)LeadManagementHelper.Deserialize(JsonContactData, typeof(Lead));

                            leadResult = AddLead(IdContact, Lead.LeadStatus, Lead.LeadType, Lead.Flag, "");
	                        
							if (leadResult.Id< 0)
                                throw new Exception(String.Format("ProcessAddContact AddLead Error {0}, {1}, {2}", IdContact, Lead.LeadStatus, Lead.LeadType, Lead.Flag));
                        }

                        tran.Complete();
                    }
                    
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("AddContactData  error", ex));
            }
            if (LeadMode)
            {
                return leadResult;
            }

	        return contactResult;
        }
        [RequiresAuthentication]
        private static ContactResult AddLead(int IdContact, int IdLeadStatus, int IdLeadType, string LeadFlag = null, string Comments = null) {
           
            var currentUser = AuthenticationManager.CurrentUser;
	        var result = new ContactResult();

            List<IDataParameter> parameters =
            new List<IDataParameter> {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@AuthenticationToken", currentUser.Token),
                new SqlParameter("@IdLeadStatus", IdLeadStatus),
                new SqlParameter("@IdLeadType", IdLeadType),
                new SqlParameter("@LeadFlag", LeadFlag),
                new SqlParameter("@Comments", Comments)
           };

            try
            {
                ExceptionLogger.LogException(new CRMException("usp_CRM_CreateLead " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var resultSet = DbHelperSQL.RunProcedure("usp_CRM_CreateLead", parameters.ToArray(), "lead");
                if (resultSet != null && resultSet.Tables.Count > 0)
                {
                    result.Id = Convert.ToInt32(resultSet.Tables[0].Rows[0]["IdLead"]);
                    result.IsDuplicate = Convert.ToBoolean(resultSet.Tables[0].Rows[0]["IsDuplicate"]);
					result.Message = !(resultSet.Tables[0].Rows[0]["ErrorMessage"] is DBNull) ? Convert.ToString(resultSet.Tables[0].Rows[0]["ErrorMessage"]) : String.Empty;
				}
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("AddLead  {0}", IdContact), ex));
            }
            return result;
        }

        [RequiresAuthentication]
        private static ContactResult AddContact(Contact Contact)
        {
			AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewCalendar });
            string strSqlProcedureLog = "";
  	        var result = new ContactResult();
			string Email = "";
            var primaryEmail = Contact.Emails.Where(e => e.Primary).FirstOrDefault();
            if (primaryEmail != null)
            {
                Email = primaryEmail.Email;
            }
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : Contact.IdAgent;
            if (IdAgent == "0") IdAgent = null;

            var timezoneBL = Container.Resolve<ITimeZoneBL>();
          
            List<IDataParameter> parameters =
             new List<IDataParameter> {
                new SqlParameter("@IdContactGroup", Contact.IdContactGroup.HasValue ? (object) Contact.IdContactGroup.Value : 0 ),
                new SqlParameter("@IdAgent", IdAgent),
                new SqlParameter("@IdAccount", IdAccount),
                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                new SqlParameter("@Title", Contact.Title),
                new SqlParameter("@SubscribedToEmails", Contact.SubscribedToEmails),
                new SqlParameter("@Email", Email),
                new SqlParameter("@Name", Contact.Name),
                new SqlParameter("@IdParentContact", Contact.IdParentContact.HasValue ? Contact.IdParentContact:null ),
                new SqlParameter("@ExtraInfo", Contact.ExtraInfo),
                new SqlParameter("@Tag", Contact.Tag), 
                new SqlParameter("@Consultant", Contact.Consultant),
                new SqlParameter("@Budget", Contact.Budget),
                new SqlParameter("@Birthday",   timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(Contact.Birthday), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
                new SqlParameter("@Anniversary",   timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(Contact.Anniversary), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
                new SqlParameter("@IdPurchaseType", Contact.IdPurchaseType),
                new SqlParameter("@PurchaseDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(Contact.PurchaseDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
                new SqlParameter("@Notes", Contact.Notes),
				new SqlParameter("@Website", Contact.Website),
				new SqlParameter("@OfficeLocation", Contact.OfficeLocation)
			};
            
            try
            {
                strSqlProcedureLog = "usp_CRM_CreateContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                var resultSet = DbHelperSQL.RunProcedure("usp_CRM_CreateContact", parameters.ToArray(), "Contact");
                if (resultSet != null && resultSet.Tables.Count > 0)
                {
					result.Id = Convert.ToInt32(resultSet.Tables[0].Rows[0]["IdContact"]);
					result.IsDuplicate = Convert.ToBoolean(resultSet.Tables[0].Rows[0]["IsDuplicate"]);
					result.Message = !(resultSet.Tables[0].Rows[0]["ErrorMessage"] is DBNull) ? Convert.ToString(resultSet.Tables[0].Rows[0]["ErrorMessage"]) : String.Empty;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("AddContact IdAccount {0}", IdAccount), ex));
            }

            return result;
        }

        #endregion
        

        #region AddShowingAgent
        [RequiresAuthentication]
        public static int AddShowingAgent(string Name, string Email, string Phone, string ExtraInfo)
		{
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@Email", Email),
				new SqlParameter("@Phone", Phone),
				new SqlParameter("@Name", Name),
				new SqlParameter("@ExtraInfo", string.IsNullOrEmpty(ExtraInfo) ? "{}" : ExtraInfo)
			};

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_Listing_CreateShowingAgent", parameters, "IdContact");
				return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"]);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("Add Showing Agent IdAccount {0}-{1}", IdAccount, IdAccountGroup), ex));
			}

			return -1;
		}

        #endregion

        #region ProcessUpdateContact 
        [RequiresAuthentication]
        public static bool ProcessUpdateContact(string JsonContactData, bool LeadMode = false)
        {
            //async would be nice here...
            var Contact = (Contact)LeadManagementHelper.Deserialize(JsonContactData, typeof(Contact));

            int IdContact = Contact.IdContact;
            if (IdContact <= 0) return false;
            try
            {
                var emails = Contact.Emails.Where(E => !String.IsNullOrEmpty(E.Action));
                var phones = Contact.Phones.Where(E => !String.IsNullOrEmpty(E.Action));
                var addresses = Contact.Addresses.Where(E => !String.IsNullOrEmpty(E.Action));
                var familyMembers = Contact.FamilyMembers.Where(E => !String.IsNullOrEmpty(E.Action));
                var listings = Contact.Listings.Where(E => !String.IsNullOrEmpty(E.Action));
                var contacttypes = Contact.ContactTypes.Where(E => !String.IsNullOrEmpty(E.Action));

                using (TransactionScope tran = new TransactionScope())
                {
                    #region emails
                    //adding new emails
                   

                    foreach (ContactEmail E in emails.Where(E => E.Action.ToLower() == "add"))
                    {
                        int idcontactemail = AddContactEmail(IdContact, E.Email, E.Verified);

                        if (idcontactemail < 0)
                            throw new Exception(String.Format("ProcessUpdateContact AddContactEmail Error {0}, {1}, {2}", IdContact, E.Email, E.Verified));

                        if (E.Primary)
                        {
                            if (!SetContactEmailPrimary(IdContact, idcontactemail))
                                throw new Exception(String.Format("ProcessUpdateContact SetContactEmailPrimary Error {0}, {1}, {2}", IdContact, idcontactemail));
                        }                            
                    }
                    //remove email
                    foreach (ContactEmail E in emails.Where(E => E.IdContactEmail > 0 && E.Action.ToLower() == "delete"))
                    {
                        if (!RemoveContactEmail(E.IdContactEmail))
                            throw new Exception(String.Format("ProcessUpdateContact RemoveContactEmail Error {0}", E.IdContactEmail));
                    }
                    //updating emails
                    foreach (ContactEmail E in emails.Where(E => E.IdContactEmail > 0 && E.Action.ToLower() == "update"))
                    {
                        if (E.Primary)
                        {
                            if (!SetContactEmailPrimary(IdContact, E.IdContactEmail))
                                throw new Exception(String.Format("ProcessUpdateContact SetContactEmailPrimary Error {0}, {1}, {2}", IdContact, E.IdContactEmail));
                        }
                        if (!UpdateContactEmail(E.IdContactEmail, E.Email, E.Verified))
                            throw new Exception(String.Format("ProcessUpdateContact UpdateContactEmail Error {0}, {1}, {2}", E.IdContactEmail, E.Email, E.Verified));
                    }
                    #endregion

                    #region phones
                    //adding phones
                        
                    foreach (ContactPhone P in phones.Where(P => P.Action.ToLower() == "add"))
                    {
                        int idcontactphone = AddContactPhone(IdContact, P.IdPhoneType, P.Phone, P.Verified);
                        if (idcontactphone < 0)
                            throw new Exception(String.Format("ProcessUpdateContact AddContactPhone Error {0}, {1}, {2}, {3}", IdContact, P.IdPhoneType, P.Phone, P.Verified));

                        if (P.Primary)
                        {
                            if (!SetContactPhonePrimary(IdContact, idcontactphone))
                                throw new Exception(String.Format("ProcessUpdateContact SetContactPhonePrimary Error {0}, {1}, {2}", IdContact, idcontactphone));
                        }

                    }
                    //removing phones
                    foreach (ContactPhone P in phones.Where(P => P.IdContactPhone > 0 && P.Action.ToLower() == "delete"))
                    {
                        if (!RemoveContactPhone(P.IdContactPhone))
                            throw new Exception(String.Format("ProcessUpdateContact RemoveContactPhone Error {0}", P.IdContactPhone));
                    }
                    //updating existing phones
                    foreach (ContactPhone P in phones.Where(P => P.IdContactPhone > 0 && P.Action.ToLower() == "update"))
                    {
                        if (P.Primary)
                        {
                            if (!SetContactPhonePrimary(IdContact, P.IdContactPhone))
                                throw new Exception(String.Format("ProcessUpdateContact SetContactPhonePrimary Error {0}, {1}", IdContact, P.IdContactPhone));
                        }
                        if (!UpdateContactPhone(P.IdContactPhone, P.IdPhoneType, P.Phone, P.Verified))
                            throw new Exception(String.Format("ProcessUpdateContact UpdateContactPhone Error {0}, {1}, {2}, {3}", P.IdContactPhone, P.IdPhoneType, P.Phone, P.Verified));
                    }
                    #endregion

                    #region addresses
                    //adding addresses
                    foreach (ContactAddress P in addresses.Where(A => A.Action.ToLower() == "add"))
                    {
                        if (AddContactAddress(IdContact, P.Address1, P.Address2, P.City, P.State, P.Zip, P.Country) < 0)
                            throw new Exception(String.Format("ProcessUpdateContact AddContactAddress Error {0}, {1}, {2}, {3}, {4}, {5}, {6}", IdContact, P.Address1, P.Address2, P.City, P.State, P.Zip, P.Country));
                    }
                    //updating addresses
                    foreach (ContactAddress P in addresses.Where(A => A.IdContactAddress > 0 &&  A.Action.ToLower() == "update"))
                    {
                        if (!UpdateContactAddress(P.IdContactAddress, P.Address1, P.Address2, P.City, P.State, P.Zip, P.Country))
                            throw new Exception(String.Format("ProcessUpdateContact UpdateContactAddress Error {0}, {1}, {2}, {3}, {4}, {5}, {6}", P.IdContactAddress, P.Address1, P.Address2, P.City, P.State, P.Zip, P.Country));
                    }
                    //adding addresses
                    foreach (ContactAddress P in addresses.Where(A => A.IdContactAddress > 0 && A.Action.ToLower() == "delete"))
                    {
                        if (!RemoveContactAddress(P.IdContactAddress))
                            throw new Exception(String.Format("ProcessUpdateContact RemoveContactAddress Error {0}", P.IdContactAddress));
                    }
                    #endregion

                    #region listings
                    //adding listing
                    foreach (ContactListingInfo P in listings.Where(A => A.Action.ToLower()=="add")) //listing has not idcontactlisting
                    {
                        if (!AddContactListing(IdContact, P.IdListing, P.ListingAddress))

                            throw new Exception(String.Format("ProcessUpdateContact AddContactAddress Error {0}, {1}, {2}", IdContact, P.IdListing, P.ListingAddress));
                    }
                    //removing listing
                    foreach (ContactListingInfo P in listings.Where(A => A.Action.ToLower() == "delete"))
                    {
                        if (!RemoveContactListing(Contact.IdContact, P.IdListing))
                            throw new Exception(String.Format("ProcessUpdateContact RemoveContactListing Error {0}, {1}", IdContact, P.IdListing));
                    }
                     
                    #endregion

                    #region familymembers
                    foreach (ContactFamilyMember P in familyMembers.Where(P => P.Action.ToLower() == "add")) //new one
                    {
                        if (AddContactFamilyMember(IdContact, P.Name, P.IdContactRelationshipType, P.Birthday, P.Notes) < 0)
                            throw new Exception(String.Format("ProcessUpdateContact AddContactAddress Error {0}, {1}, {2}", IdContact, P.Name, P.IdContactRelationshipType, P.Birthday, P.Notes));
                    }
                    foreach (ContactFamilyMember P in familyMembers.Where(P => P.IdContactFamilyMember > 0 && P.Action.ToLower () == "delete"))
                    {
                        if (!RemoveContactFamilyMember(P.IdContactFamilyMember) )
                            throw new Exception(String.Format("ProcessUpdateContact RemoveContactFamilyMember Error {0}", P.IdContactFamilyMember));
                    }
                    foreach (ContactFamilyMember P in familyMembers.Where(P => P.IdContactFamilyMember > 0 && P.Action.ToLower() == "update"))
                    {
                        if (!UpdateContactFamilyMember(P.IdContactFamilyMember, P.Name, P.IdContactRelationshipType, P.Birthday, P.Notes))
                            throw new Exception(String.Format("ProcessUpdateContact RemoveContactFamilyMember Error {0}, {1}, {2}", P.IdContactFamilyMember, P.Name, P.IdContactRelationshipType, P.Birthday, P.Notes));
                    }
                    #endregion


                    #region contacttypes
                    //adding contacttypes
                    foreach (ContactType P in contacttypes.Where(A => A.Action.ToLower() == "add")) 
                    {
                        if (!AddContactContactType(IdContact, P.IdContactType))
                            throw new Exception(String.Format("ProcessUpdateContact AddContactContactType Error {0}, {1}", IdContact, P.IdContactType ));
                    }
                    //removing contacttype
                    foreach (ContactType P in contacttypes.Where(A => A.Action.ToLower() == "delete"))
                    {
                        if (!RemoveContactContactType(Contact.IdContact, P.IdContactType))
                            throw new Exception(String.Format("ProcessUpdateContact RemoveContactContactType Error {0}, {1}", IdContact, P.IdContactType));
                    }

                    #endregion

                    int? IdCompany = null;
                        
                    var currentUser = AuthenticationManager.CurrentUser;
                    ContactCompany company = Contact.Company;
                    if (company != null && !String.IsNullOrEmpty(company.Action))
                    {
                            
                        if (company.Action.ToLower() == "add")
                        {
                            IdCompany = AddCompany(currentUser.Website.IdWebsite, company.CompanyName, company.EmployeeCount);
                            if (IdCompany < 0)
                                throw new Exception(String.Format("ProcessUpdateContact AddCompany Error {0}, {1}, {2}", currentUser.Website.IdWebsite, company.CompanyName, company.EmployeeCount));

                        }
                        else if (company.Action.ToLower() == "update")
                        {
                            if(!UpdateContactCompany(company.IdCompany, company.CompanyName, company.EmployeeCount))
                                throw new Exception(String.Format("ProcessUpdateContact UpdateContactCompany set IdCompany Error {0}, {1}", IdContact, company.IdCompany));
                            IdCompany = company.IdCompany;
                        }

                    }
                    

                    if (!UpdateContact(Contact.IdContact,
                        Contact.SubscribedToEmails,
                        Contact.IdContactGroup,
                        Contact.Name,
                        Contact.ExtraInfo,
                        Contact.Tag,
                        Contact.Active,
                        Contact.IdAgent,
                        Contact.Title,
                        IdCompany,
                        Contact.Budget,
                        Contact.Birthday,
                        Contact.Anniversary,
                        Contact.IdPurchaseType,
                        Contact.PurchaseDate,
                        Contact.Consultant,
                        Contact.Notes,
						Contact.Website,
						Contact.OfficeLocation)) {

                        throw new Exception(String.Format("ProcessUpdateContact UpdateContact Error {0}", IdContact));

                    }
                    
					if (LeadMode)
                    {
                        var Lead = (Lead)LeadManagementHelper.Deserialize(JsonContactData, typeof(Lead));                        
                        if (!UpdateLead(Lead.IdLead, IdContact, Lead.LeadStatus, Lead.LeadType, Lead.Flag, Lead.Comments))
                            throw new Exception(String.Format("ProcessUpdateContact UpdateLead Error {0}, {1}, {2}, {3}", IdContact, Lead.IdLead, Lead.LeadStatus, Lead.LeadType, Lead.Flag));
                    }

                    tran.Complete();
                    return true;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("ProcessUpdateContact  error", ex));
            }
            return false;
        }
        [RequiresAuthentication]
        private static bool UpdateLead(int IdLead, int IdContact, int IdLeadStatus, int IdLeadType, string LeadFlag = null, string Comments = null)
        {

            var currentUser = AuthenticationManager.CurrentUser;
           
            List<IDataParameter> parameters =
            new List<IDataParameter> {
                new SqlParameter("@IdLead", IdLead),
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@AuthenticationToken", currentUser.Token),
                new SqlParameter("@IdLeadStatus", IdLeadStatus),
                new SqlParameter("@IdLeadType", IdLeadType),
                new SqlParameter("@LeadFlag", LeadFlag),
                new SqlParameter("@Comments", Comments)
           };

            try
            {
                ExceptionLogger.LogException(new CRMException("usp_CRM_UpdateLead " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                var result = DbHelperSQL.RunProcedure("usp_CRM_UpdateLead", parameters.ToArray(), "lead");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("UpdateLead  {0}", IdLead), ex));
            }
            return false;
        }

        [RequiresAuthentication]
        private static bool UpdateContact(int IdContact, 
            bool? SubscribedToEmails = null, 
            int? IdContactGroup = null, 
            string Name = null,           
            string ExtraInfo = null, 
            string Tag = null, 
            bool? Active = null, 
            string IdAgent = null,
            string Title = null, 
            int? IdCompany= null, 
            decimal? Budget = null,
            string Birthday = null,
            string Anniversary = null,           
            int? IdPurchaseType = null,
            string PurchaseDate = null,
            string Consultant = null,
            string Notes = null,
			string Website = null,
			string OfficeLocation = null
            )
        {
            string strSqlProcedureLog = "";
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            
            //LeadFlag = currentUser.RecordType == RecordType.Agent ? null : LeadFlag;
            //if (isShowingContact) IdAgent = null;

            var timezoneBL = Container.Resolve<ITimeZoneBL>();
            List<IDataParameter> parameters =
             new List<IDataParameter> {
                new SqlParameter("@IdContact", IdContact),
                new SqlParameter("@SubscribedToEmails", SubscribedToEmails.HasValue ? (object)SubscribedToEmails.Value : null),
                new SqlParameter("@IdContactGroup", IdContactGroup.HasValue ? (object)IdContactGroup.Value : null),
                new SqlParameter("@Name", Name),
                new SqlParameter("@ExtraInfo", ExtraInfo),
                new SqlParameter("@Tag", Tag),
                new SqlParameter("@Active", Active.HasValue ? (object)Active.Value : null),
                new SqlParameter("@IdAgent", IdAgent),
                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                new SqlParameter("@Title", Title),                
                new SqlParameter("@IdCompany", IdCompany.HasValue ? (object)IdCompany.Value: null),
                new SqlParameter("@Consultant", Consultant),
                new SqlParameter("@Budget", Budget.HasValue ? (object)Budget.Value : null),
                new SqlParameter("@Birthday",   timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(Birthday), currentUser.UTCOffsetMinutes)),
                new SqlParameter("@Anniversary",   timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(Anniversary), currentUser.UTCOffsetMinutes)),
                new SqlParameter("@IdPurchaseType", IdPurchaseType.HasValue ? (object)IdPurchaseType.Value : null),
                new SqlParameter("@PurchaseDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(PurchaseDate), currentUser.UTCOffsetMinutes)),
                new SqlParameter("@Notes", Notes),
				new SqlParameter("@Website", Website),
				new SqlParameter("@OfficeLocation", OfficeLocation)
			};
            
            try
            {
                strSqlProcedureLog = "usp_CRM_UpdateContact " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                DbHelperSQL.RunProcedure("usp_CRM_UpdateContact", parameters.ToArray(), "Contact");
                return true;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("UpdateContact {0}", strSqlProcedureLog), ex));
            }

            return false;
        }

        #endregion
        
        #region MoveContactGroup

        public static bool MoveContactGroup(string IdContacts, string IdContactGroup)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdContacts", IdContacts)

			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_MoveContactGroup", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("UpdateContact IdContac {0} Move to Group {1} ", IdContacts, IdContactGroup), ex));
			}

			return false;
		}

		#endregion


		#region DeleteContact

		public static bool DeleteContact(int IdContact)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContact", IdContact)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteContact", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("DeleteContact IdContact {0}", IdContact), ex));
			}

			return false;
		}

        #endregion

        #region DeleteContactGroup
        [RequiresAuthentication]
        public static bool DeleteContactGroup(int IdContactGroup)
		{
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            IDataParameter[] parameters =
			{
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAgent", IdAgent)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteContactGroup", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					string.Format("DeleteContactGroup IdContactGroup {0}", IdContactGroup), ex));
			}

			return false;
		}

        #endregion


        #region ConvertToLead
        [RequiresAuthentication]
        public static KeyValuePair<int, string> ConvertContactToLead( int IdContact)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@IdContact", IdContact)
			};

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_CRM_ConvertContactToLead", parameters, "Lead");
				var idlead = Convert.ToInt32(ds.Tables[0].Rows[0]["IdLead"]);
				return new KeyValuePair<int, string>(idlead,
					idlead > -1 ? "" : Convert.ToString(ds.Tables[0].Rows[0]["ErrorMessage"]));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("ConvertContactToLead AuthenticationToken {0}", AuthenticationToken), ex));
			}

			return new KeyValuePair<int, string>(-1, "DB Error");
		}

        #endregion


        #region TagContacts
        [RequiresAuthentication]
        internal static bool TagContacts(string IdContacts, string Tag)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@IdContacts", IdContacts),
				new SqlParameter("@Tag", Tag)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_BatchUpdateContactTag", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("TagContacts IdContactws [{0}] - tag {1}", IdContacts, Tag), ex));
			}

			return false;
		}

        #endregion

        #region RemoveContactsTag
        [RequiresAuthentication]
        public static bool RemoveContactsTag(string Tag)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RemoveTags))
                return false;

	        int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

	        IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", !string.IsNullOrEmpty(currentUser.IdAgent) ? currentUser.IdAgent : string.Empty),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@Tag", Tag)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_Remove_ContactTag", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					string.Format("RemoveContactsTag agent [{0}] - tag {1}", currentUser.IdAgent, Tag), ex));
			}

			return false;
		}

		#endregion
	}
}