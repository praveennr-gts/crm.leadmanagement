<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="LeadManagement.Home"%>

<!doctype html>
<html>
<head>
  <meta name="viewport" content="width=device-width, maximum-scale=1, initial-scale=1, user-scalable=0">
  <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Open+Sans:400,600,800">
  <meta charset="utf-8">
  <!-- Always force latest IE rendering engine or request Chrome Frame -->
  <meta content="IE=edge,chrome=1" http-equiv="X-UA-Compatible">
  <!-- Use title if it's in the page YAML frontmatter -->
  <title>Gabriels Lead Management System</title>
  <link href="Includes/stylesheets/application.css" media="screen" rel="stylesheet" type="text/css" />
  <link href="Includes/stylesheets/crm.css" media="screen" rel="stylesheet" type="text/css" />
  <script src="Includes/javascripts/application.js" type="text/javascript"></script>
  <script src="Includes/javascripts/crm.js" type="text/javascript"></script>
  <script src="Includes/javascripts/handlebars-v1.3.0.js" type="text/javascript"></script>
</head>

<body>
<nav class="navbar navbar-default navbar-inverse navbar-static-top" role="navigation">
    <!-- Brand and toggle get grouped for better mobile display -->
    <div class="navbar-header">
        <a class="navbar-brand" href="#">Lead Management</a>   
    </div>
</nav>

<div class="container">

<div class="col-md-4 col-md-offset-4">
    <div class="padded">
        <div class="login box" style="margin-top: 80px;">

            <div class="box-header">
                <span class="title">Login</span>
            </div>

            <div class="box-content padded">
                <form id="frm_login" class="separate-sections">
                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-home"></i>
                        </span>
                        <div id="mulAccounts">
                            <select class="chzn-select" id="account" name="account"class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Account is required!">
                             </select>
                        </div>
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-user"></i>
                        </span>
                        <input type="text" placeholder="username" name="username" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Username is required!" />
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-key"></i>
                        </span>
                        <input type="password" placeholder="password" name="password" id="txtPassword" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Password is required!" />
                    </div>

                    <div class="div-group">
                        <input type="checkbox" class="icheck" name="remember" />
                        <label for="remember">Remember me</label>
                    </div>

                    <div class="div-group">
                        <a class="btn btn-blue btn-block" id="btnLogin">
                            Login <i class="icon-signin"></i>
                        </a>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>

</div>

<script type="text/javascript">

    $(document).ready(function () {
        //get account groups
        api.getAccounts(function (result) {
            if (result.length > 0) {
                for (var i = 0; i < result.length; i++) {
                    var opt = new Option(result[i].Value, result[i].Key);
                    if (i == 0) {
                        opt.selected = true;
                    }
                    $('#account').append(opt);
                }

                $("#account").trigger("change");

            }
        });

        //check cookie
        if ($.cookie('cookie')) {
            var value = JSON.parse($.cookie("cookie"));
            $("select[name='account']").val(value[0]);
            $("input[name='username']").val(value[1]);
            $("input[name='remember']").iCheck("check");
        }

        $("#btnLogin").click(function () {
            if ($("#frm_login").validationEngine("validate")) {
                var formData = $("#frm_login").serializeObject();
                api.loginUser(formData, function (result) {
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
                });

            }
        });

        $("#txtPassword").keyup(function (event) {
            if (event.which == 13) {
                $("#btnLogin").click();
            }
        });

    });

</script>

</body>
</html>