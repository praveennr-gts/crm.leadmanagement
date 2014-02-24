define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "signup", data: options }));
            UIManager.formatView(this);
            return this;
        },

        events: {
            "click #btnSignup": "processSignUp",
            "keyup #txtEmail": "enterDetect",
            "click #btnLogin": "navigateToHome"
        },
        navigateToHome: function () {
            UIManager.navigateTo('home');
        },

        processSignUp: function () {
            if (this.$("form").validationEngine("validate")) {
                var formData = this.$("form").serializeObject();
                var navigateToHome = $.proxy(this.navigateToHome, this);
                api.signUp(formData, function (result) {
                    if (result.success) {
                        Growl.success({
                            title: "Success",
                            text: "The login account info has been sent to your email."
                        });
                        setTimeout(navigateToHome, 1000);
                    } else {
                        Growl.error({
                            title: "SignUp Error",
                            text: result.message
                            //text: "User with name/email is not found. Please retry."
                            
                        });
                    }
                });
            }
        },

        enterDetect: function (e) {
            if (e.which == 13) this.processSignUp();
        }
    });
});