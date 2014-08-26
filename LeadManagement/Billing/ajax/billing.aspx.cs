using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Billing.ajax
{
    public  class Billing : System.Web.UI.Page
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            ProcessActionResult result = new ProcessActionResult();
            bool success = false;
            try
            {
                List<BillingItem> items = (List<BillingItem>)new JavaScriptSerializer().Deserialize(Request["params"], typeof(List<BillingItem>));
                foreach(BillingItem billing in items)
                {
                    List<KeyValuePair<string, string>> urls = new List<KeyValuePair<string, string>>();
                    SqlParameter[] parameters = new SqlParameter[]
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
                        DataSet serviceurls = DbHelperSQL.RunProcedure("usp_GTS_Billing_AppendContractTerms", parameters, "ServiceUrls");
                        if (serviceurls != null)
                        {
                            DataRow record = serviceurls.Tables[0].Rows[0];
                            urls.Add(new KeyValuePair<string, string>("FileServiceUrl",
                                                                      record["FileServiceUrl"].ToString()));
                        }

                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(String.Format("Billing  usp_GTS_Billing_AppendContractTerms  for item[{0}]", LeadManagementHelper.Serialize(billing)), ex));
                        //TODO: what do we do here - so, I am saving something and its not saved - should I rollback all the changes?
                        success = true;
                    }
                }
                result = new ProcessActionResult() { Status = success, Message = success? "Billing items saved successfully" : "Saved with some error and what are the errors is a big secret" };

            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Deserializing error", ex));
                result = new ProcessActionResult() { Status = false, Message = "Processing Parameters Error" };
            }

            //we will return serialized result 

            if (!Response.IsClientConnected) return;
            string returnValue = LeadManagementHelper.Serialize(result);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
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

    }
}