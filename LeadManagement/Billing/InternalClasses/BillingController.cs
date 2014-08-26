using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Script.Serialization;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.Billing
{
    public static class BillingController
    {
        public static bool AppendBillingItems(List<BillingItem> Items)
        {
            bool success = false;
            try
            {
                if (Items.Count > 0)
                {
                    SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdLead",Items[0].IdLead )
                                           };
                    try
                    {
                        int rowsAffected = 0;
                        DbHelperSQL.RunProcedure("usp_GTS_Billing_PurgeContractTerms", parameters, out rowsAffected);

                        foreach (BillingItem billing in Items)
                        {
                            parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdLead", billing.IdLead),
                                               new SqlParameter("@FieldName", billing.FieldName),
                                               new SqlParameter("@FieldLabel", billing.FieldLabel),
                                               new SqlParameter("@FieldValue", billing.FieldValue),
                                               new SqlParameter("@FeeSetup", billing.FeeSetup),
                                               new SqlParameter("@FeeMonthly", billing.FeeMonthly),
                                               new SqlParameter("@Note", billing.Note)
                                           };
                            try
                            {
                                rowsAffected = 0;
                                DbHelperSQL.RunProcedure("usp_GTS_Billing_AppendContractTerms", parameters, out rowsAffected);
                                success = (rowsAffected > 0);
                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("Billing  usp_GTS_Billing_AppendContractTerms  for item[{0}]", LeadManagementHelper.Serialize(billing)), ex));
                                //TODO: what do we do here - so, I am saving something and its not saved - should I rollback all the changes?
                                success = true;
                            }
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        success = false;
                    }
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Deserializing error", ex));
                success = false;
                
            }
            return success;
        }

        public static List<BillingItem> GetBillingTerms(int IdLead)
        {
            List<BillingItem> billingTerms = new List<BillingItem>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdLead", IdLead)
                                           };
            try
            {
                DataSet terms = DbHelperSQL.RunProcedure("usp_GTS_Billing_GetContractTerms", parameters, "terms");
                if (terms != null)
                {
                    billingTerms.AddRange(from DataRow record in terms.Tables[0].Rows select new BillingItem(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Retriving current billing terms error", ex));
            }
            return billingTerms;
        }
            
    }

    public class BillingItem
    {
        public int IdLead { get; set; }
        public string FieldName { get; set; }
        public string FieldLabel { get; set; }
        public string FieldValue { get; set; }
        public string FeeSetup { get; set; }
        public string FeeMonthly { get; set; }
        public string Note { get; set; }
        public BillingItem()
        {
            //used for serialization

        }
        public BillingItem(DataRow Record)
        {
            IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : 0;
            FieldName = (Record.Table.Columns.Contains("FieldName")) ? Convert.ToString(Record["FieldName"]) : "";
            FieldLabel = (Record.Table.Columns.Contains("FieldLabel")) ? Convert.ToString(Record["FieldLabel"]) : "";
            FieldValue = (Record.Table.Columns.Contains("FieldValue")) ? Convert.ToString(Record["FieldValue"]) : "";
            FeeSetup = (Record.Table.Columns.Contains("FeeSetup")) ? Convert.ToString(Record["FeeSetup"]) : "";
            FeeMonthly = (Record.Table.Columns.Contains("FeeMonthly")) ? Convert.ToString(Record["FeeMonthly"]) : "";
            Note = (Record.Table.Columns.Contains("FieldValue")) ? Convert.ToString(Record["Note"]) : "";

        }

    }
}
