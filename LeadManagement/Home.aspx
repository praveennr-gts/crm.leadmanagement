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
                        <input type="password" placeholder="password" name="password" id="txtPassword" class="validate[required] text-input" data-prompt-position="topLeft" data-errormessage-value-missing="Password is required!" />
                    </div>

                    <div>
                        <input type="checkbox" class="icheck" name="remember" />
                        <label for="remember">Remember me</label>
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

        //check cookie
        if ($.cookie('cookie')) {
            var value = JSON.parse($.cookie("cookie"));
            $("select[name='account']").val(value[0]);
            $("input[name='username']").val(value[1]);
            $("input[name='remember']").iCheck("check");
        }

        $("#btnLogin").click(function () {
            if ($("#frm_login").validationEngine("validate")) {

                var data = $("#frm_login").serializeObject();
                var posting = $.post("/Includes/ajax/auth.aspx",
                    data,
                    function (result) {
                        if (result.success) {
                            //save cookie
                            if ($("input[name='remember']").is(':checked')) {
                                var cookie = new Array();
                                cookie[0] = $("select[name='account']").val();
                                cookie[1] = $("input[name='username']").val();
                                $.cookie("cookie", JSON.stringify(cookie));
                            } else {
                                $.removeCookie('cookie');
                            }
                            window.location = "/Dashboard.aspx";
                        } else {
                            Growl.error({
                                title: "Login Error",
                                text: "User authentication failed. Please retry."
                            });
                        }
                    },
                    "json"
                );

            }
        });

        $("#txtPassword").keyup(function (event) {
            if (event.which == 13) {
                $("#btnLogin").click();
            }
        });

    });

</script>


</asp:Content>



