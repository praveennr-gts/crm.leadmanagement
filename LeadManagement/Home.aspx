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
                            <select class="chzn-select" name="accounts">
                                <option value=""></option>
                                <option value="Aero blue">Aero blue</option>
                                <option value="Air Force blue (RAF)">Air Force blue (RAF)</option>
                                <option value="Air Force blue (USAF)">Air Force blue (USAF)</option>
                                <option value="Air superiority blue">Air superiority blue</option>
                                <option value="Alabama Crimson">Alabama Crimson</option>
                                <option value="Alice blue">Alice blue</option>
                                <option value="Alizarin crimson">Alizarin crimson</option>
                                <option value="Alloy orange">Alloy orange</option>
                                <option value="Almond">Almond</option>
                                <option value="Amaranth">Amaranth</option>
                                <option value="Amazon">Amazon</option>
                                <option value="Amber">Amber</option>
                                <option value="SAE/ECE Amber (color)">SAE/ECE Amber (color)</option>
                                <option value="American rose">American rose</option>
                                <option value="Amethyst">Amethyst</option>
                                <option value="Android Green">Android Green</option>
                                <option value="Anti-flash white">Anti-flash white</option>
                                <option value="Antique brass">Antique brass</option>
                                <option value="Antique bronze">Antique bronze</option>
                                <option value="Antique fuchsia ">Antique fuchsia </option>
                            </select>
                        </div>
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-user"></i>
                        </span>
                        <input type="text" placeholder="username" id="username" class="validate[required] text-input" data-prompt-position="topLeft" data-errormessage-value-missing="Username is required!" />
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-key"></i>
                        </span>
                        <input type="password" placeholder="password" id="password" class="validate[required] text-input" data-prompt-position="topLeft" data-errormessage-value-missing="Password is required!" />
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

<script>
$(document).ready(function () {

    $("#btnLogin").click(function () {
        if ($("#frm_login").validationEngine("validate") == false) return false;
        else {
            var url = "/Includes/ajax/auth.aspx?user=" + $('#username').val() + "&pwd=" + $('#password').val();
            $.get(url, function (data) {
                if (data != "error") {
                    window.location.href = "/dashboard.aspx";
                }
                else {
                    alert("User doesn't exist");
                }
            });
        }
    });

});
</script>


</asp:Content>



