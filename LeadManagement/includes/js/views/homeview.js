define(["uimanager", "api", "mobile", "backbone"], function (UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var data = api.persistLogin();

            if (data)
                this.processLogin(data);
            else
                this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "home", data: options }));

            api.getAccounts(function (result) {
                for (var i = 0; i < result.length; i++)
                    this.$('#account').append(new Option(result[i].Value, result[i].Key));

                this.$("form").deserializeJSON(api.loadData('authData') || {});

                $.uniform.update();
            });

            UIManager.formatView(this);

            return this;
        },

        events: {
            "click #btnLogin": "onLoginClicked",
            "keyup #txtPassword": "enterDetect",
            "click #btnSignup": "navigateToSignup"
        },
        navigateToSignup: function () {
            console.log("sending user to signup page");
            UIManager.navigateTo("signup");
        },
        onLoginClicked: function () {
            if (this.$("form").validationEngine("validate")) {
                var formData = this.$("form").serializeObject();
                formData.saveData = ($("input[name='remember']").is(':checked'));
                this.processLogin(formData);
            }
        },

        processLogin: function (data) {
            api.loginUser(data, function (result) {
                if (result.success) {
                    api.getUserDetail(function () {
                        UIManager.navigateTo("Dashboard");
                        mobile.registerPushNotification();
                    });
                } else {
                    Growl.error({
                        title: "Login Error",
                        text: "User authentication failed. Please retry."
                    });
                }
            });
        },

        enterDetect: function (e) {
            if (e.which == 13) this.onLoginClicked();
        }
    });
});