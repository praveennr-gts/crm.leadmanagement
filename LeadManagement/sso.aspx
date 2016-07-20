<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="sso.aspx.cs" Inherits="LeadManagement.SSO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title></title>
    <script src="/includes/js/libs/application-min.js" type="text/javascript"></script>
</head>
<body>
    <% if (LoginSSO != null)
       {%>
    <% if (ssoType == "toolkitcma")
       {%>
        <script Language="JavaScript" src="http://www.toolkitcma.com/signuplink/asu.js"></script>
        <form action="http://www.toolkitcma.com/signuplink/" method="POST" id="form_sso">
                <input type="hidden" name="login" value="<%= LoginSSO.Login %>" >
                <input type="hidden" name="cid" value="144">
                <input type="hidden" name="userid" value="<%= LoginSSO.UserID %>">
                <input type="hidden" name="firstname" value="<%= LoginSSO.FirstName %>">
                <input type="hidden" name="lastname" value="<%= LoginSSO.LastName %>">
                <input type="hidden" name="emailaddress" value="<%= LoginSSO.EmailAddress %>">
                <!--input type="hidden" name="officename" value="<%= LoginSSO.OfficeName %>">
                <input type="hidden" name="officeaddress" value="<%= LoginSSO.OfficeAddress1 %>">
                <input type="hidden" name="officecity" value="<%= LoginSSO.OfficeCity %>">
                <input type="hidden" name="officestate" value="<%= LoginSSO.OfficeState %>">
                <input type="hidden" name="officezip" value="<%= LoginSSO.OfficeZip %>">
                <input type="hidden" name="officephone" value="<%= LoginSSO.OfficePhone %>">
                <input type="hidden" name="officefax" value="<%= LoginSSO.OfficeFax %>">
                <input type="hidden" name="cellphonemobile" value="<%= LoginSSO.CellPhoneMobile %>">
                <input type="hidden" name="agent_photo" value="<%= LoginSSO.OfficeZip %>"-->
                <input type="submit" value="ToolkitCMA" name="tkcmaSubmit" onclick="this.disabled=true,this.form.submit();">
        </form>
        
    <% }
       else if (ssoType == "xpressdocs")
       {%>
        <form name="Xpressdocslink" action="https://www.Xpressdocs.com/next/default_link.php" method="post" id="form_sso">
            <input type="hidden" name="company" value="<%= LoginSSO.Company %>">
            <input type="hidden" name="officeid" value="<%= LoginSSO.OfficeID %>">
            <input type="hidden" name="userid" value="<%= LoginSSO.UId %>">
            <input type="hidden" name="usertype" value="<%= LoginSSO.UserType %>">
            <input type="hidden" name="firstname" value="<%= LoginSSO.FirstName %>">
            <input type="hidden" name="lastname" value="<%= LoginSSO.LastName %>">
            <input type="hidden" name="email" value="<%= LoginSSO.EmailAddress %>">
            <input type="hidden" name="directphone" value="<%= LoginSSO.CellPhoneMobile %>">
            <input type="hidden" name="officephone" value="<%= LoginSSO.OfficePhone %>">
            <input type="hidden" name="officename" value="<%= LoginSSO.OfficeName %>">
            <input type="hidden" name="officeaddress1" value="<%= LoginSSO.OfficeAddress1 %>">
            <input type="hidden" name="officecity" value="<%= LoginSSO.OfficeCity %>">
            <input type="hidden" name="officestate" value="<%= LoginSSO.OfficeState %>">
            <input type="hidden" name="officezip" value="<%= LoginSSO.OfficeZip %>">
            <input type="hidden" name="officecountry" value="<%= LoginSSO.OfficeCountry %>">
            </form>   
       <% }%>
       
       <script type="text/javascript">
           $(document).ready(function () {
               $("#form_sso").submit();
           });
        </script>
        <% }
       else
       {%>
        LOGIN ERROR! 
       <% } %>
</body>
</html>
