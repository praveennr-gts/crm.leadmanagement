<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="LeadManagement.Home"  MasterPageFile="Site.Master" %>

<asp:Content runat="server" ContentPlaceHolderID="MainContent">

  <div class="col-md-4 col-md-offset-4">
    <div class="padded">
        <div class="login box" style="margin-top: 80px;">

            <div class="box-header">
                <span class="title">Login</span>
            </div>

            <div class="box-content padded">
                <form id="frm_login" class="form-horizontal fill-up">
                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-home"></i>
                        </span>
                        <div id="mulAccounts">
                            <select class="chzn-select" name="account" data-prompt-position="topLeft" data-errormessage-value-missing="Account is required!">
                                <%=sp_AccountList %>
                            </select>
                        </div>
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-user"></i>
                        </span>
                        <input type="text" placeholder="username" name="username" class="validate[required] text-input" data-prompt-position="topLeft" data-errormessage-value-missing="Username is required!" />
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-key"></i>
                        </span>
                        <input type="password" placeholder="password" name="password" class="validate[required] text-input" data-prompt-position="topLeft" data-errormessage-value-missing="Password is required!" />
                    </div>

                    <div>
                        <a class="btn btn-blue btn-block" id="btnLogin">
                            Login <i class="icon-signin"></i>
                        </a>
                    </div>
                </form>
            </div>
        </div>
    </div>

</div>

<script type="text/javascript">
    $(document).ready(function () {
        $("#btnLogin").click(function () {
            if ($("#frm_login").validationEngine("validate")) {
                var data = $("#frm_login").serializeObject();
                $.post("/Includes/ajax/auth.aspx",
                    data,
                    function (result) {
                        console.log(result);
                        console.log(result.success);
                        if (result.success)
                            window.location = "/Dashboard.aspx";
                        else
                            Growl.error({
                                title: "Login Error",
                                text: "User authentication failed. Please retry."
                            });
                    },
                    "json"
                );
            }
        });

    });
</script>


</asp:Content>



