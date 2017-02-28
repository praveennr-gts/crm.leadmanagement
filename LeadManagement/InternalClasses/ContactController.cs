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
        #region Get Contacts/ Contact Groups/ Get Contacts Context
        public static List<QuickSearchResult>  GetQuickSearchResult(String AuthenticationToken, String Term)
        {
            
            List<QuickSearchResult> qsresult = new List<QuickSearchResult>();

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@Term", Term)
                                            };
            try
            {

                string strSqlProcedureLog = "usp_CRM_GetQuickSearchResult " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());

                DataSet quicksearch = DbHelperSQL.RunProcedure("usp_CRM_GetQuickSearchResult", parameters, "QuickSearchResult");
               
                if (quicksearch != null)
                {
                    if (quicksearch != null && quicksearch.Tables.Count > 0)
                    {
                        qsresult.AddRange(from DataRow record in quicksearch.Tables[0].Rows select new QuickSearchResult(record));
                    }

                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM QuickSearch Result error"), ex));

            }
            return qsresult;
        }
        public static Dictionary<string, object> GetContactContext(string IdAgent, int IdAccount, int IdAccountGroup, string IdContact)
        {
            Dictionary<string, object> contactContext = new Dictionary<string, object>();
            List<BaseContact> contacts = new List<BaseContact>();

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", String.IsNullOrEmpty(IdAgent)?null:IdAgent),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@Mode", 2),
                                                new SqlParameter("@IdContacts", IdContact)
                                            };
            try
            {
               
                string strSqlProcedureLog = "usp_CRM_GetContacts " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException("start getting contacts " + strSqlProcedureLog));
                DataSet userContact = DbHelperSQL.RunProcedure("usp_CRM_GetContacts", parameters, "Contact");
                //ExceptionLogger.LogException(new CRMException("end running  usp_CRM_GetContacts"));
                if (userContact != null)
                {
                    if (userContact != null && userContact.Tables.Count > 0)
                    {
                        contactContext = (userContact.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>().ToDictionary<DataColumn, string, object>(Column => Column.ColumnName, Column => userContact.Tables[0].Rows[0][Column.ColumnName]));
                    }

                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Retrieving contact context for {0} Error ", IdContact), ex));

            }
            return contactContext;

        }
        
        public static ProcessActionResult GetContacts(bool EnableAgentContactGroup, string IdAgent, int IdAccount, int IdAccountGroup, int Mode = 1, string IdContacts = null, string IdLead = null)
        {
           
            List<BaseContact> contacts = new List<BaseContact>();
            
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@EnableAgentContactGroup", EnableAgentContactGroup ? "Y" : "N"),
                                                new SqlParameter("@IdAgent", String.IsNullOrEmpty(IdAgent)?null:IdAgent),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@Mode", Mode),
                                                new SqlParameter("@IdContacts", IdContacts),
                                                new SqlParameter("@IdLead", String.IsNullOrEmpty(IdLead)?null:IdLead)
                                            };
            try
            {
                string strSqlProcedureLog = "usp_CRM_GetContacts " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("start getting contacts " + strSqlProcedureLog));

                DataSet userContacts = DbHelperSQL.RunProcedure("usp_CRM_GetContacts", parameters, "Contacts");
                ExceptionLogger.LogException(new CRMException("end getting contacts "));
                if (userContacts != null)
                {
                    contacts.AddRange(from DataRow record in userContacts.Tables[0].Rows select new BaseContact(record));
                    return new ProcessActionResult {Data = contacts, Status = true, Message = ""};
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Agent Retrieving contacts for {0} Error ", String.IsNullOrEmpty(IdAgent) ? IdAccount.ToString() : IdAgent), ex));

            }
            return new ProcessActionResult { Data = contacts, Status = false, Message = "" };
        }

        public static List<ContactGroup> GetContactGroups(UserType UserType, string IdUser, int IdAccount, int IdAccountGroup)
        {
            List<ContactGroup> contactsGroups = new List<ContactGroup>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", (UserType==UserType.Agent)? IdUser:null),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet groups = DbHelperSQL.RunProcedure("usp_CRM_GetContactGroup", parameters, "ContactGroups");
                if (groups != null)
                {
                    contactsGroups.AddRange(from DataRow record in groups.Tables[0].Rows select new ContactGroup(record));
                    #region "old sort order"
                    ////order alphabeticaly
                    //contactsGroups = contactsGroups.OrderBy(Group => Group.Value).ToList();
                    ////but keep "Default" on top
                    //var ind = contactsGroups.FindIndex(Group => Group.Key == 0); //Key (IdContactGroup for DEFAULT group for each client)
                    //var defaultGroup = contactsGroups[ind];
                    //contactsGroups.RemoveAt(ind);
                    //contactsGroups.Insert(0, defaultGroup);

                    
                    #endregion
                    //new sort order
                    //order first 10 by id 
                    //order the rest alphabetically
                    var systemGroups = contactsGroups.Where(Group => Group.IdContactGroup <= 10).OrderBy(Group => Group.IdContactGroup ).ToList();
                    var customGroups = contactsGroups.Where(Group => Group.IdContactGroup > 10).OrderBy(Group => Group.IdContactGroup).ToList();

                    for (int ind = 0; ind < systemGroups.Count; ind++ )
                    {
                        customGroups.Insert(ind, systemGroups[ind]);
                    }
                    return customGroups;
                }


            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("usp_CRM_GetContactGroup for {0}", (UserType == UserType.Agent)? IdUser:IdAccount.ToString()), ex));

            }
            return contactsGroups;

        }
        #endregion

        #region Add Contact / Add Contact Group
        public static int AddContactGroup(int IdAccount, int IdAccountGroup, string Name, string Description, string IsShared, string IdAgent = null)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@IsShared", IsShared),
                                                new SqlParameter("@Description", Description)
                                            };
            try
            {
                
                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_CreateContactGroup", parameters, "group");
                return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContactGroup"]);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddContactGroup IdAccount {0}", IdAccount), ex));
            }
            return -1;
        }
        public static KeyValuePair<int, string> AddContact(int IdContactGroup, 
                                        int IdAccount, 
                                        int IdAccountGroup, 
                                        string Name, 
                                        string Email, 
                                        string Phone, 
                                        string ExtraInfo,
                                        string Tag = null,
                                        int IdParentContact = 0,
                                        string IdAgent = null,
                                        int? LeadType = null,
                                        int? LeadStatus = null, 
                                        string LeadFlag = null, 
                                        bool AutoConvertToLead = false,
                                        string ContactFlag = null)
        {  
        
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContactGroup", IdContactGroup),
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Phone", Phone),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@IdParentContact", IdParentContact),
                                                new SqlParameter("@ExtraInfo", String.IsNullOrEmpty(ExtraInfo)?"{}":ExtraInfo),
                                                new SqlParameter("@Tag", Tag),
                                                new SqlParameter("@IdLeadType", LeadType),
                                                new SqlParameter("@IdLeadStatus", LeadStatus),
                                                new SqlParameter("@LeadFlag", LeadFlag),
                                                new SqlParameter("@AutoConvertToLead", AutoConvertToLead? "Y" : "N"), 
                                                new SqlParameter("@ContactFlag", ContactFlag)
                                            };
            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_CreateContact", parameters, "Contact");
                int id = AutoConvertToLead ? Convert.ToInt32(ds.Tables[0].Rows[0]["IdLead"]) : Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"]);
                return new KeyValuePair<int, string>(id, ds.Tables[0].Rows[0]["ErrorMessage"].ToString());
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddContact IdAccount {0}", IdAccount), ex));
            }
            return new KeyValuePair<int, string>(-1, "Add Contact failed. Please retry.");
        }

        public static int AddShowingAgent(int IdAccount,
                                         int IdAccountGroup,
                                         string Name,
                                         string Email,
                                         string Phone,
                                         string ExtraInfo)
       {
           SqlParameter[] parameters = new SqlParameter[]
                                            {
                                               new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Phone", Phone),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@ExtraInfo", String.IsNullOrEmpty(ExtraInfo)?"{}":ExtraInfo)
                                            };
           try
           {
               DataSet ds = DbHelperSQL.RunProcedure("usp_Listing_CreateShowingAgent", parameters, "IdContact");
               return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"]);
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Add Showing Agent IdAccount {0}-{1}", IdAccount), ex));
           }
           return -1;
       }

        #endregion

        #region Get Contact
        public static Contact GetContact(int IdContact, string AuthenticationToken, string AllowAgentAccessBrokerContacts = "N")
            {
                SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdContact", IdContact),
                                            new SqlParameter( "@AuthenticationToken", AuthenticationToken),
                                            new SqlParameter( "@AllowAgentAccessBrokerContacts", AllowAgentAccessBrokerContacts)
                                        };
                try
                {
                    DataSet contacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactById", parameters, "Contact");
                    if (contacts.Tables.Count > 0)
                    {
                        DataRowCollection rows = contacts.Tables[0].Rows;
                        //the id is unique identifier we should have one contact
                        if (rows.Count > 0)
                        {
                            DataRow record = rows[0];
                            return new Contact(record);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("CRM GetContact {0}", IdContact), ex));
                }
                return null;
            }
        #endregion

        #region Move Contact Group
            public static bool MoveContactGroup(string IdContacts, string IdContactGroup)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContactGroup", IdContactGroup),
                                                new SqlParameter("@IdContacts", IdContacts)
                                                
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_MoveContactGroup", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateContact IdContac {0} Move to Group {1} ", IdContacts, IdContactGroup), ex));
            }
            return false;
        }
        #endregion

        #region Update Contact
        public static bool UpdateContact(string AuthenticationToken, 
                                            int IdContact, 
                                            int IdContactGroup, 
                                            string Name, 
                                            string Email, 
                                            string Phone, 
                                            string ExtraInfo,
                                            string IdAgent,
                                            int? IdEmailPreference = null,
                                            string Tag=null, 
                                            string Active = null,
                                            string ContactFlag=null)
        {
            if(!String.IsNullOrEmpty(Tag) )
            {
                string[] tags = Tag.Split(new char[]{','}, StringSplitOptions.RemoveEmptyEntries).Select(T => T.Trim()).ToArray();
                Tag = String.Join(",", tags);
            }
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdContactGroup", IdContactGroup),
                                                new SqlParameter("@IdContact", IdContact),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Phone", Phone),
                                                new SqlParameter("@ExtraInfo", ExtraInfo),
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@Tag", Tag),
                                                new SqlParameter("@IdEmailPreference",IdEmailPreference),
                                                new SqlParameter("@ACTIVE", String.IsNullOrEmpty(Active) ? null : Convert.ToBoolean(Active) ? "Y" : "N"),
                                                new SqlParameter("@ContactFlag", ContactFlag)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateContact", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateContact IdContact {0}", IdContact), ex));
            }
            return false;
        }
        #endregion

        #region Delete Contact / Contact Group
        public static bool DeleteContact(int IdContact)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContact", IdContact)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteContact", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteContact IdContact {0}", IdContact), ex));
            }
            return false;
        }
       

        public static bool DeleteContactGroup(int IdContactGroup, int IdAccount, int IdAccountGroup, string IdAgent)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContactGroup", IdContactGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAgent", IdAgent)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteContactGroup", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteContactGroup IdContactGroup {0}", IdContactGroup), ex));
            }
            return false;
        }
        #endregion


        #region ConvertToLead
        public static KeyValuePair<int, string> ConvertContactToLead(string AuthenticationToken, int IdContact)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdContact", IdContact)
                                            };
            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_ConvertContactToLead", parameters, "Lead");
                int idlead = Convert.ToInt32(ds.Tables[0].Rows[0]["IdLead"]);
                return new KeyValuePair<int, string>(idlead, idlead > -1 ? "" : Convert.ToString(ds.Tables[0].Rows[0]["ErrorMessage"]));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ConvertContactToLead AuthenticationToken {0}", AuthenticationToken), ex));
            }
            return new KeyValuePair<int, string>(-1, "DB Error");
        }
        #endregion

        public static List<Contact> GetChildContacts(int IdContact)
        {
            List<Contact> childContacts = new List<Contact>();
            if (IdContact > 0)
            {
                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                    new SqlParameter("@IdParentContact", IdContact )
                                                };
                try
                {
                    DataSet contacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactByParentContactId", parameters, "ChildContacts");
                    if (contacts != null)
                    {
                        childContacts.AddRange(from DataRow record in contacts.Tables[0].Rows select new Contact(record));
                    }
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("LeadConteroller GetChildContacts  IdContact={0}", IdContact), ex));
                }
            }

            return childContacts;
        }
        public static List<string> GetPredefinedTagValues(int IdAccount, int IdAccountGroup)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter( "@IdAccountGroup", IdAccountGroup)
                                        };
            try
            {
                DataSet tags = DbHelperSQL.RunProcedure("usp_CRM_GetPredefinedTags", parameters, "Tags");
                if (tags.Tables.Count > 0)
                {
                    DataRowCollection rows = tags.Tables[0].Rows;
                    //the id is unique identifier we should have one contact
                    if (rows.Count > 0)
                    {
                        DataRow record = rows[0];
                        
                        return Convert.ToString(Convert.ToString(record["PredefinedTags"])).Split(new Char [] {','}, StringSplitOptions.RemoveEmptyEntries).ToList() ;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetPredefinedTagValues {0}", IdAccount), ex));
            }
            return new List<string>();

        }

        public static List<Contact> GetShowingAgents(int IdAccount, int IdAccountGroup)
        {
            List<Contact> contacts = new List<Contact>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                            
                                            };
            try
            {
                DataSet agentContacts = DbHelperSQL.RunProcedure("usp_Listing_GetShowingAgents", parameters, "Contacts");
                if (agentContacts != null)
                {
                    contacts.AddRange(from DataRow record in agentContacts.Tables[0].Rows select new Contact(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetShowingAgents for {0} Error ", IdAccount), ex));

            }
            return contacts;
        }

        public static List<KeyValuePair<string, int>> GetContactTagsCount(int IdAccount, int IdAccountGroup, string IdAgent = null)
        {
            List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent" ,IdAgent), //What is this parameter
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAccount", IdAccount)
                                           };


            try
            {
                DataSet tagCount = DbHelperSQL.RunProcedure("usp_Report_GetContactTagCount", parameters, "TagCount");
                if (tagCount != null)
                {
                    result.AddRange(from DataRow record in tagCount.Tables[0].Rows select (new KeyValuePair<string, int>(Convert.ToString(record["Tag"]), Convert.ToInt32(record["Contacts"]))));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ContactController GetContacTags  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
            }

            return result;
        }

        public static List<KeyValuePair<string, int>> GetContactTags(int IdAccount, int IdAccountGroup, string IdAgent = null)
        {
            List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAgent", IdAgent)
                                           };


            try
            {
                string strSqlProcedureLog = "usp_CRM_GetContactTags " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException("start getting tags " + strSqlProcedureLog));

                DataSet tags = DbHelperSQL.RunProcedure("usp_CRM_GetContactTags", parameters, "Tags");
                //ExceptionLogger.LogException(new CRMException("end getting tags "));

                if (tags != null)
                {
                    result.AddRange(from DataRow record in tags.Tables[0].Rows select new KeyValuePair<string, int>(Convert.ToString(record["Tag"]), Convert.ToInt32(record["Count"])));
                    result = result.Where(S => !string.IsNullOrWhiteSpace(S.Key)).Distinct().ToList();
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ContactController GetContacTags  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
            }

            return result;
        }

        internal static bool TagContacts(string AuthenticationToken, string IdContacts, string Tag)
        {
            
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdContacts", IdContacts),                                                
                                                new SqlParameter("@Tag", Tag)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_BatchUpdateContactTag", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("TagContacts IdContactws [{0}] - tag {1}", IdContacts, Tag), ex));
            }
            return false;
        }
        internal static bool RemoveContactsTag(string IdAgent, int IdAccount, int IdAccountGroup, string Tag)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@Tag", Tag)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Remove_ContactTag", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("RemoveContactsTag agent [{0}] - tag {1}", IdAgent, Tag), ex));
            }
            return false;
        }
    }
}