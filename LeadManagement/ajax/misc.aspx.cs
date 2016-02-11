using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.Includes.ajax
{
    //public class Element
    //{
    //   public int IdElement { get; set; }
    //   public string ElementValue { get; set; }
    //   public Element(int ElemId, string ElemVal)
    //   {
    //      IdElement = ElemId;
    //      ElementValue = ElemVal;
    //   }
    //}
    public  class Misc : BasePage
    {
      
        protected void Page_Load(object Sender, EventArgs E)
        {
            string returnValue = "";

           #region PageAction
            PageAction pageAction = PageAction.Login;
            try
            {
                if (HttpContext.Current.Request["action"] != null)
                {
                    pageAction = (PageAction)Enum.Parse(typeof(PageAction), HttpContext.Current.Request["action"], true);
                }
                else
                {
                    pageAction = PageAction.Login;
                }
            }
            catch (Exception ex)
            {
                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
            }
            #endregion
           try
           {
               switch (pageAction)
               {
                   case PageAction.GetAccounts:
                       {
                           string hostName = ActionParameters.GetString("hostname");
                           List<KeyValuePair<int, string>> accounts = LeadManagementHelper.GetActiveAccountGroups(hostName);
                           ProcessActionResult resultAction = new ProcessActionResult
                                                                  {
                                                                      Status = true,
                                                                      Data = new {accounts = accounts.ToArray()}
                                                                  };
                           returnValue = LeadManagementHelper.Serialize(resultAction);
                           break;
                       }
                   //case PageAction.Test:
                   //    {
                   //        List<Element> tablevalues = new List<Element>();
                   //        tablevalues.Add(new Element(3,"test3"));
                   //        tablevalues.Add(new Element(4, "test4"));
                   //        DataTable temptable = ConvertToDataTable<Element>(tablevalues);
                   //        SqlParameter customParam = new SqlParameter("@TempTable", temptable)
                   //                                       {SqlDbType = SqlDbType.Structured};

                   //        List<SqlParameter> parameters = new List<SqlParameter>();
                   //        parameters.Add(customParam);
                          
                   //        try
                   //        {
                   //            int rowsAffected = 0;
                   //            DbHelperSQL.RunProcedure("InsertElementValue", parameters.ToArray(), out rowsAffected);
                   //            ProcessActionResult resultAction = new ProcessActionResult
                   //            {
                   //                Status = true,
                   //                Data = new { rowsAffected = rowsAffected }
                   //            };
                   //            returnValue = LeadManagementHelper.Serialize(resultAction);
                             
                   //        }
                   //        catch (Exception ex)
                   //        {
                   //            ExceptionLogger.LogException(new CRMException("problema", ex));
                   //            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
                   //            {
                   //                Status = true,
                   //                Data = new { problem = "the error" }
                   //            });
                   //        }
                           
                   //        break;
                   //    }

                       
               }
           }
           catch(Exception ex)
           {
               HandleError((int)HttpStatusCode.InternalServerError, "Error Getting Account");
           }

            

            Response.Write(returnValue);

        }
    }
}