<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="LeadManagement.Home"  MasterPageFile="Site.Master" %>

<asp:Content runat="server" ContentPlaceHolderID="MainContent">
  <script src="Includes/javascripts/crm.js" type="text/javascript"></script>
    <form id ="frm_login">
      
  
<div class="col-md-4 col-md-offset-4">


  <div class="padded">
    <div class="login box" style="margin-top: 80px;">

      <div class="box-header">
        <span class="title">Login</span>
      </div>

      <div class="box-content padded">
        <form class="separate-sections">
          <div class="input-group addon-left">
            <span class="input-group-addon" href="#">
              <i class="icon-user"></i>
            </span>
              <input type="text" placeholder="username" id="username" class = "validate[required] text-input"/>
          </div>

          <div class="input-group addon-left">
            <span class="input-group-addon" href="#">
              <i class="icon-key"></i>
            </span>
            <input type="password" placeholder="password" id="password" class = "validate[required] text-input">
          </div>

          <div>
            <a class="btn btn-blue btn-block" id="btnLogin">
                Login <i class="icon-signin"></i>
            </a>
          </div>

        </form>
<%--
        <div>
          <a href="sign_up.html">        
              Don't have an account? <strong>Sign Up</strong>
          </a>
        </div>--%>
      </div>

    </div>

    <%--<div class="row">
      <div class="col-md-6">
        <a href="#" class="btn btn-facebook btn-block"><i class="icon-facebook-sign"></i> Facebook</a>
      </div>
      <div class="col-md-6">
        <a href="#" class="btn btn-twitter btn-block"><i class="icon-twitter"></i> Twitter</a>
      </div>
    </div>--%>
  </div>
</div>
</form>

</asp:Content>



