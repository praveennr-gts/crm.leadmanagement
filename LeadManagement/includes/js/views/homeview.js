define(["uimanager", "api", "mobile", "backbone"], function (UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "home", data: options }));

            //get account groups
            api.getAccounts(function (result) {
                for (var i = 0; i < result.length; i++)
                    this.$('#account').append(new Option(result[i].Value, result[i].Key));

                this.$("#account").trigger("change");
            });

            //check cookie
            var cookie = api.loadData('cookie');
            if (cookie)
                this.$("form").deserializeJSON(cookie);

            UIManager.formatView(this);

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
                        var cookie = ($("input[name='remember']").is(':checked')) ? (this.$("form").serializeObject()) : null;
                        api.saveData('cookie', cookie);
                        api.getUserDetail(function () { UIManager.navigateTo("Dashboard"); });
                        mobile.updatePushNotification(true);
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
});