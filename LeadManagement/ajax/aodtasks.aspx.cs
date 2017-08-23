using System;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using System.Linq;
namespace LeadManagement.Includes.ajax
{
    public class aodtasks : BaseAjaxPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            String returnValue = "";
            ProcessActionResult actionResult;
            switch (Action)
            {
               

                        

               
            
              

                
                    
            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}