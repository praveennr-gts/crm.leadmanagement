<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="auth.aspx.cs" Inherits="LeadManagement.SSOAuth" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title></title>
    <link href="/includes/css/application.css" media="screen" rel="stylesheet" type="text/css" />
</head>
<body id="pageContent">
   
  <script src="/includes/js/application.min.js?v="<%= version %>" type="text/javascript"></script>
  <script src="/includes/js/custom/extension.js?v="<%= version %>"" type="text/javascript"></script>
    <% if (LoginSSO.IsValid)
       {%>
    <% if (ssoType == "toolkitcma")
       {%>
        <script Language="JavaScript" src="http://www.toolkitcma.com/signuplink/asu.js"></script>
        <form action="http://www.toolkitcma.com/signuplink/" method="POST" id="form_sso">
                <input type="hidden" name="login" value="<%= LoginSSO.Login %>" >
                <input type="hidden" name="cid" value="<%= LoginSSO.CompanyID %>">
                <input type="hidden" name="userid" value="<%= LoginSSO.UserID %>">
                <input type="hidden" name="firstname" value="<%= LoginSSO.FirstName %>">
                <input type="hidden" name="lastname" value="<%= LoginSSO.LastName %>">
                <input type="hidden" name="emailaddress" value="<%= LoginSSO.EmailAddress %>">
                <input type="hidden" name="officename" value="<%= LoginSSO.OfficeName %>">
                <input type="hidden" name="officeaddress" value="<%= LoginSSO.OfficeAddress1 %>">
                <input type="hidden" name="officecity" value="<%= LoginSSO.OfficeCity %>">
                <input type="hidden" name="officestate" value="<%= LoginSSO.OfficeState %>">
                <input type="hidden" name="officezip" value="<%= LoginSSO.OfficeZip %>">
                <input type="hidden" name="officephone" value="<%= LoginSSO.OfficePhone %>">
                <input type="hidden" name="officefax" value="<%= LoginSSO.OfficeFax %>">
                <input type="hidden" name="cellphonemobile" value="<%= LoginSSO.CellPhoneMobile %>">
                <input type="hidden" name="agent_photo" value="<%= LoginSSO.AgentPhoto %>">
        </form>
        
    <% }
       else if (ssoType == "xpressdocs")
       {%>
        <form name="Xpressdocslink" action="https://www.Xpressdocs.com/next/default_link.php" method="post" id="form_sso">
            <input type="hidden" name="company" value="<%= LoginSSO.CompanyID %>">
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
            <input type="hidden" name="headshot_url" value="<%= LoginSSO.AgentPhoto %>">
            </form>   
       <% }%>
       
       <script type="text/javascript">
           $(document).ready(function () {
               $("#form_sso").submit();
           });
       </script>
        <% } else { // invalid login data or not found%> 
       
       
       <div class="row">
          <div class="col-md-6">

            <div class="box">
              <div class="box-header">
                <span class="title"><i class="icon-warning-sign"></i> There was a problem logging you to <%=ssoTypeDisplay%>. Please, submit your name, email, office name to our technical support team.</span>
              </div>

              <div class="box-content">

     
                <form class="form-horizontal fill-up" id="frmFillup">
                    <input type="hidden" name="ssotype" value="<%=ssoTypeDisplay%>"/>
                    <div class="padded">
                    <div class="form-group">
                        <label class="control-label col-lg-2">Name</label>
                        <div class="col-lg-10">
                            <input type="text" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="First Name is required!" name="name" />
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="control-label col-lg-2">Email</label>
                        <div class="col-lg-10">
                        <input type="text" class="validate[required]" data-prompt-position="topLeft"  data-errormessage-value-missing="Email is required!" name="email">
                        </div>
                    </div>

                    <div class="form-group">
                        <label class="control-label col-lg-2">Office Name</label>
                        <div class="col-lg-10">
                        <input type="text" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Office Name is required!" name = "officename">
                        </div>
                    </div>
                        <div class="form-group">
                        <label class="control-label col-lg-2">Comments</label>
                        <div class="col-lg-10">
                            <textarea placeholder="Comments" rows="6" name="comments"></textarea>
                        </div>
                    </div>

                    </div>
                    <div class="form-actions" style="padding-right:10px;">
                    <button type="button" class="btn btn-blue email">Submit</button>
                    <button type="button" class="btn btn-default">Cancel</button>
                    </div>
                </form>

              </div>
            </div>

          </div>
        </div>
    
       <script type="text/javascript">
           $(document).ready(function () {
               $(".email").on("click", saveFillup);
               $("input[type=text]").on("click", function () {
                   $("#frmFillup").validationEngine('hide');
               });
           });
           function saveFillup() {
                    
               if($('#frmFillup').validationEngine("validate")) {
                   var params = { name: $("input[name = 'name']").val(),
                       email: $("input[name = 'email']").val(),
                       officename: $("input[name = 'officename']").val(),
                       ssotype: $("input[name = 'ssotype']").val(),
                       comments: $("[name = 'comments']").val()
                   };
                   
                   $.ajax({
                       url: "<%=url %>",
                       type: 'POST',
                       data: { "action": "SendSSOLoginData",  "params": JSON.stringify(params) },
                       dataType: 'json',
                       success: function (response) {
                           if (response.Status)
                                Growl.success({ title: "<%=ssoTypeDisplay%> Login", text: "<%=ssoTypeDisplay%> login support request has been successfully sent to our tech team. " });
                           else 
                               Growl.error({ title: "<%=ssoTypeDisplay%> Login", text: "<%=ssoTypeDisplay%> login support request has been successfully sent to our tech team. " });
                       }
                   }).error(function (err, ajaxOptions, thrownError) {
                       console.log(err);
                   });
               }
                    
           }
       </script>
        <% } %>
        
</body>
</html>
