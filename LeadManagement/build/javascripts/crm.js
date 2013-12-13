
$(document).ready(function () {
    $("#btnLogin").click(function () {
        if ($("#frm_login").validationEngine("validate") == false) return false;
        else {
            var url = "/build/pages/ajax/auth.aspx?user=" + $('#username').val() + "&pwd=" + $('#password').val();
            $.get(url, function (data) {
                if (data != "error") {
                    window.location.href = "/build/pages/dashboard/dashboard.aspx";
                }
                else {
                    alert("User doesn't exist");
                }
            });
        }


    });
});