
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