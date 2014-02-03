define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "Home", data: options }));

            UIManager.formatView(this);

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

                        UIManager.navigateTo("Dashboard");
                       
                    } else {
                        Growl.error({
                            title: "Login Error",
                            text: "User authentication failed. Please retry."
                        });
                    }
                });

                //if you call UIManager.navigateTo("Dashboard"); here it works
                

                
                    
               


            }
        },

        enterDetect: function (e) {
            if (e.which == 13) this.processLogin();
        }
    });
});