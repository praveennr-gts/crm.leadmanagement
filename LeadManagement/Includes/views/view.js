var app = app || {};

var UtilityManager = new function () {    
    this.formatView = function (view) {
        view.$(".chzn-select").select2();
        view.$('.icheck').iCheck({
            checkboxClass: 'icheckbox_flat-aero',
            radioClass: 'iradio_flat-aero'
        });
    };
}

var NavigationManager = new function () {
    this.navigateTo = function (view) {
        window.location = "/" + view;
    }
}

app.HomeView = Backbone.View.extend({
    el: "#mainContentView",

    initialization: function () {
    },

    render: function () {
        this.$el.html($.fn.getTemplateAjax({ template: "Home" }));

        UtilityManager.formatView(this);

        //get account groups
        api.getAccounts(function (result) {
            for (var i = 0; i < result.length; i++)
                this.$('#account').append(new Option(result[i].Value, result[i].Key));

            this.$("#account").trigger("change");
        });

        //check cookie
        if ($.cookie('cookie')) {
            var cookie = JSON.parse($.cookie("cookie"));
            this.$("form").deserializeJSON(cookie);
            $("input[name='remember']").iCheck("check");
        }

        return this;
    },

    events: {
        "click #btnLogin": "processLogin",
        "keyup #txtPassword": "enterDetect"
    },

    processLogin: function () {
        if ($("#frm_login").validationEngine("validate")) {
            var formData = $("#frm_login").serializeObject();
            api.loginUser(formData, function (result) {
                if (result.success) {
                    //save cookie
                    //possible refactor into localstorage //Add StorageManager Class
                    if ($("input[name='remember']").is(':checked')) {
                        var cookie = this.$("form").serializeObject();
                        $.cookie("cookie", JSON.stringify(cookie));
                    } else {
                        $.removeCookie('cookie');
                    }

                    NavigationManager.navigateTo("Dashboard");
                } else {
                    Growl.error({
                        title: "Login Error",
                        text: "User authentication failed. Please retry."
                    });
                }
            });

        }
    },

    enterDetect: function (e) {
        if (e.which == 13) this.processLogin();
    }
});