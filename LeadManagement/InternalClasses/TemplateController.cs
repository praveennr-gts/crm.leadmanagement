using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class TemplateController
    {
        #region Get Templates
        public static List<Template> GetTemplates(int IdAccount, int IdAccountGroup, int IdType = 20)
        {

            List<Template> templates = new List<Template>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdEmailTemplateType", IdType)
                                            };
            try
            {
                DataSet tblTemplates = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplates", parameters, "Contacts");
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
        
        #endregion

        #region AddTemplate
        public static bool AddTemplate(int IdAccount, int IdAccountGroup, string Name, string DefaultCC,
            string DefaultBCC, string Subject, string Body, int IdTriggerEvent, string Active)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@DefaultCC", DefaultCC),
                                                new SqlParameter("@DefaultBCC", DefaultBCC),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@IdTriggerEvent", IdTriggerEvent)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_CreateEmailTemplates", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddTemplate IdAccount {0} ", IdAccount), ex));
            }
            return false;
        }
        #endregion

        #region Get Template by ID
        public static Template GetTemplate(int ID)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdEmailTemplate", ID)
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
        #endregion
       
        #region Update Template
        public static bool UpdateTemplate(int ID, 
                                            string Name, 
                                            string DefaultCC, 
                                            string DefaultBCC, 
                                            string Subject, 
                                            string Body,
                                            string IdTriggerEvent,
                                            string Active)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdEmailTemplate", ID),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@DefaultCC", DefaultCC),
                                                new SqlParameter("@DefaultBCC", DefaultBCC),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@IdTriggerEvent", IdTriggerEvent),
                                                new SqlParameter("@Active", Active)
                                              };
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
      
    }
}