using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class TemplateController
    {
        #region Move EmailTemplate Group
        public static bool MoveEmailTemplateGroup(string IdEmailTemplates, int IdEmailTemplateGroup)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdEmailTemplateGroup", IdEmailTemplateGroup),
                                                new SqlParameter("@IdEmailTemplates", IdEmailTemplates)
                                                
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_MoveEmailTemplateGroup", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update EmailTemplate IdEmailTemplates {0} Move to Group {1} ", IdEmailTemplates, IdEmailTemplateGroup), ex));
            }
            return false;
        }
        #endregion
        #region Get Template Listing Sections
        public static List<TemplateListingSection> GetEmailTemplateListingSection()
        {
            List<TemplateListingSection> templateListingSection = new List<TemplateListingSection>();
            SqlParameter[] parameters = new SqlParameter[] { };

            try
            {
                DataSet sections = DbHelperSQL.RunProcedure("usp_Listing_GetEmailTemplateListingSection", parameters, "Templates");
                if (sections != null && sections.Tables.Count > 0)
                {
                    templateListingSection.AddRange(from DataRow record in sections.Tables[0].Rows select new TemplateListingSection(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("CRM User GetEmailTemplateListingSection for {0} Error ", ex));

            }
            return templateListingSection;
        }
        #endregion
        #region Get Templates and Template Groups
        [RequiresAuthentication]
        public static List<Template> GetTemplates(int IdType = 20)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;            
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            List<Template> templates = new List<Template>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdEmailTemplateType", IdType)
                                            };
            try
            {
                //string strSqlProcedureLog = "usp_CRM_GetEmailTemplates " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException("start getting contacts " + strSqlProcedureLog));

                DataSet tblTemplates = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplates", parameters, "Templates");
                if (tblTemplates != null)
                {
                    templates.AddRange(from DataRow record in tblTemplates.Tables[0].Rows select new Template(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM User Retrieving templates for {0} Error ", IdAccount), ex));

            }
            return templates;

        }
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetEmailTemplateGroups()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;           
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            List<KeyValuePair<string, int>> templateGroups = new List<KeyValuePair<string, int>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAgent", IdAgent)
                                            };
            try
            {
                DataSet tblTemplates = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplateGroup", parameters, "Templates");
                if (tblTemplates != null)
                {
                    templateGroups.AddRange(from DataRow record in tblTemplates.Tables[0].Rows 
                                            select new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt32(record["IdEmailTemplateGroup"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM User Retrieving template groups for {0} Error ", IdAccount), ex));

            }
            return templateGroups;

        }

        #endregion

        #region AddTemplate
        [RequiresAuthentication]
        public static int AddTemplate(string Name, 
            int IdEmailTemplateGroup, 
            string DefaultCC,
            string DefaultBCC, 
            string IsShared, 
            string UseTemplateStudio, 
            string Subject, 
            string Body, 
            int IdEmailTemplateType, 
            int? NoOfPages,  
            string IdListing = null)
        {
           
            var currentUser = AuthenticationManager.CurrentUser;
            //int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : "";
            int  IdAppUser = currentUser.IdAppUser;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@IdEmailTemplateGroup", IdEmailTemplateGroup),
                                                new SqlParameter("@IdEmailTemplateType", IdEmailTemplateType),
                                                new SqlParameter("@DefaultCC", DefaultCC),
                                                new SqlParameter("@DefaultBCC", DefaultBCC),
                                                new SqlParameter("@IsShared", IsShared),
                                                new SqlParameter("@useTemplateStudio", UseTemplateStudio ),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@NoOfPages", NoOfPages),
                                                new SqlParameter("@IdAppuser", IdAppUser)
                                                
                                            };

            try
            {
                ExceptionLogger.LogException(new CRMException("usp_CRM_CreateEmailTemplates " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DataSet newTemplate = DbHelperSQL.RunProcedure("usp_CRM_CreateEmailTemplates", parameters, "Template");
                if (newTemplate != null)
                {
                    DataRow row = newTemplate.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdEmailTemplate"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddTemplate IdAccount {0} ", IdAccount), ex));

            }
            return -1;
        }
        #endregion

        #region Get Template by ID, Get Notification Template by IdNotificationType (for reassing, support, sign up notifications), ListingSearchType
        [RequiresAuthentication]
        public static Template GetTemplate(int ID)
        {
            var currentUser = AuthenticationManager.CurrentUser;            
            string AuthenticationToken = currentUser.Token;
           
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdEmailTemplate", ID),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                        };
            try
            {
                DataSet templates = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplateById", parameters, "Template");
                if (templates.Tables.Count > 0)
                {
                    DataRowCollection rows = templates.Tables[0].Rows;
                    //the id is unique identifier we should have one contact
                    if (rows.Count > 0)
                    {
                        DataRow record = rows[0];
                        return new Template(record);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetTemplate {0}", ID), ex));
            }
            return null;
        }

       public static Template GetNotificationTemplate(int IdNotificationType)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdNotificationType", IdNotificationType)
                                            };
            try
            {
                DataSet templates = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplate_Notification", parameters, "Template");
                if (templates.Tables.Count > 0)
                {
                    DataRowCollection rows = templates.Tables[0].Rows;
                    //the id is unique identifier we should have one contact
                    if (rows.Count > 0)
                    {
                        DataRow record = rows[0];
                        return new Template(record);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM User Retrieving notificationtemplates  Notification Type - {0} Error ",IdNotificationType), ex));

            }
            return null;
        }
        #endregion


        #region Update Template
        [RequiresAuthentication]
        public static bool UpdateTemplate(
                                            int ID, 
                                            string Name, 
                                            int? IdEmailTemplateGroup, 
                                            string DefaultCC, 
                                            string DefaultBCC,
                                            string DefaultFrom,
                                            string IsShared,
                                            string Subject, 
                                            string Body)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdEmailTemplate", ID),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@IdEmailTemplateGroup", IdEmailTemplateGroup),
                                                new SqlParameter("@DefaultCC", DefaultCC),
                                                new SqlParameter("@DefaultBCC", DefaultBCC),
                                                new SqlParameter("@DefaultFrom", DefaultFrom),
                                                new SqlParameter("@IsShared", IsShared),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@Body", Body)
                                              };

            string strSqlProcedureLog = "usp_CRM_UpdateEmailTemplates " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("start getting contacts " + strSqlProcedureLog));

            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateEmailTemplates", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateTemplate IdTemplate {0}", ID), ex));
            }
            return false;
        }
        #endregion

        #region Delete Template
        public static bool DeleteTemplate(int IdEmailTemplate)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdEmailTemplate", IdEmailTemplate)};
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteEmailTemplate", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Delete Template {0} ", IdEmailTemplate), ex));
            }
            return false;
            
        }
        #endregion

        public static List<string> GetEmailTemplateTokens(int IdAccount, int IdAccountGroup)
        {
            List<string> tokens = new List<string>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               
                                            };
            try
            {
                DataSet templatetokens = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplateToken", parameters, "TemplateTokens");
                if (templatetokens.Tables.Count > 0)
                {
                    DataRowCollection rows = templatetokens.Tables[0].Rows;
                    //the id is unique identifier we should have one contact
                    if (rows.Count > 0)
                    {
                       tokens.AddRange(from DataRow record in rows select record["Token"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM User Retrieving tokens for {0} Error ", IdAccount), ex));

            }
            return tokens;
        }

        #region EventTemplateAssociation
        [RequiresAuthentication]
        public static bool AddEventTemplateAssociation(int IdEventType, int IdEmailTemplate)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdEventType", IdEventType),
                                                new SqlParameter("@IdEmailTemplate", IdEmailTemplate)
                                              };
                try
                {
                    int rowsAffected = 0;
                    DbHelperSQL.RunProcedure("usp_CRM_CreateEventTemplateAssociation", parameters, out rowsAffected);
                    return (rowsAffected > 0);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("AddEventTemplateAssociation IdEventType {0}", IdEventType), ex));
                }
                return false;
            }
        [RequiresAuthentication]
        public static List<EventTemplateAssociation> GetEventTemplateAssociations()
        {
            
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

            List<EventTemplateAssociation> templates = new List<EventTemplateAssociation>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet eventAssociations = DbHelperSQL.RunProcedure("usp_CRM_GetEventTemplateAssociation", parameters, "eventassociations");
                if (eventAssociations != null)
                {
                    templates.AddRange(from DataRow record in eventAssociations.Tables[0].Rows select new EventTemplateAssociation(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM User Retrieving templates for {0} Error ", IdAccount), ex));

            }
            return templates;

        }

        #endregion

        [RequiresAuthentication]
        public static List<Theme> GetThemes(string Section)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            List<Theme> themes = new List<Theme>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@Section", Section),
                                            };
            try
            {
                DataSet themeDS = DbHelperSQL.RunProcedure("usp_CRM_GetTemplateStudioTheme", parameters, "TemplateTokens");
                if (themeDS.Tables.Count > 0)
                {
                    DataRowCollection rows = themeDS.Tables[0].Rows;                   
                    if (rows.Count > 0)
                    {
                        themes.AddRange(from DataRow record in rows select new Theme(record));
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM User Retrieving themes for {0} Error ", IdAccount), ex));

            }
            return themes;
        }


    }
}