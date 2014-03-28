using System;
using System.Collections.Generic;

using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax{
   
    public class Contacts : BaseAjaxPage{
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
                {
                    case PageAction.ViewAll:
                        {
                            List<Contact> contacts = curLoginUser.GetContacts();
                            returnValue = LeadManagementHelper.Serialize(contacts.ToArray());
                            
                            break;

                        }

                }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
        
    }
}