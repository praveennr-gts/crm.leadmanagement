<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NotificationConfirmations.aspx.cs" Inherits="LeadManagement.NotificationConfirmations" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>New Lead Confirmation</title>
 </head>
<body>
    <form id="form1">
     <div class="clearfix" style="width:570px">
         <div style="color:<%=(IdLead>0)? "green" : "red" %>">
            <% = ((IdLead>0) ? "Success confirming new lead" : "Error confirming new lead. The lead may be claimed by other user.") %> 
         </div>
         <%if (LoginStatus){
               if(IdLead > 0)
               {%>
                   Click to go to <a href='/LeadDetail/<%=IdLead%>'>Lead Detail</a> or <a href = "/Home">Home</a> Page.
               <%}else{%>
                   Click to go to <a href = "/Home">Home</a> Page
               <%}%>

           <%}else
           {%>
               Click to go to <a href = "/Home">Home</a> Page
           <%}%>

     </div>
    </form>

</body>
</html>



