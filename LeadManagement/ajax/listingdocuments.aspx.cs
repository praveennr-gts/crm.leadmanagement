using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using Template = Gabriels.CRM.LeadManagement.Template;

namespace LeadManagement.Includes.ajax
{
    public class listingDocuments : BaseAjaxPage
    {

        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region ViewAll
                case PageAction.ViewAll:
                    {
                        string idlisting = ActionParameters.GetString("idlisting");                        
                        List<ListingDocument> listingDocuments = curLoginUser.GetListingDocuments(idlisting);
                        actionResult = new ProcessActionResult { Status = true, Data = new { listingDocuments = listingDocuments.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Delete, Add, Update
                case PageAction.AddListingDocument:
                case PageAction.UpdateListingDocument:
                case PageAction.DeleteListingDocument:
                    {

                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                        
                    }
                #endregion
             
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);

        }
        

    }


}





