define(["uimanager", "api", "mobile", "backbone"], function (UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
                       
            var data = api.persistLogin();

            if (data){
                this.processLogin(data);                
                //make sure we check remember me
            }   
            else
                this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "home", data: options }));
            //TODO: ask Brian to use host (that includes port number if its not 80) or hostname 
            
            var hostname = (options.isMobile) ? "" : window.location.hostname;
           
            api.getAccounts(hostname, function (response) {
                if (response.Status) {
                    var result = response.Data.accounts;
                    for (var i = 0; i < result.length; i++)
                        this.$('#account').append(new Option(result[i].Value, result[i].Key));
                    this.$("form").deserializeJSON(api.loadData('authData') || {});

                    $.uniform.update();
                }

            });

            UIManager.formatView(this);
            console.log(api.loadData('authData'));
            if (api.loadData('authData')) {
                //check the box
                this.$(".icheck").iCheck("check");
            }
            return this;
        },

        events: {
            "click #btnLogin": "onLoginClicked",
            "keyup #txtPassword": "enterDetect",
            "click #btnSignup": "navigateToSignup",
            "click #btnForgetPassword": "showForgotPwdModal"
        },

        showForgotPwdModal: function () {
            var modal = UIManager.loadModal('modal-forgot-password',
                    {},
                    {},
                    function (formData) {
                        api.forgotPassword(formData, function (result) {
                            if (result.success) {
                                Growl.success({
                                    title: "Success",
                                    text: "New password has been sent to your email."
                                });
                            } else {
                                Growl.error({
                                    title: "Error",
                                    text: result.message
                                });
                            }
                            modal.modal('hide');
                        });
                    });

            modal.modal("show");
        },

        navigateToSignup: function () {

            UIManager.navigateTo("signup");
        },
        onLoginClicked: function () {
            var loginForm = this.$("form");
            if (loginForm.validationEngine("validate")) {
                var formData = loginForm.serializeObject();
                formData.saveData = ($("input[name='remember']").is(':checked'));
                this.processLogin(formData);
            }
        },

        processLogin: function (data) {

            var loginCallback = function (result) {
                if (result.success) {
                    api.getUserDetail(function () {
                        if ($.urlParam('redirectUrl')) {
                            window.location = $.urlParam('redirectUrl');
                        } else {
                            UIManager.navigateTo("dashboard");
                        }
                        mobile.registerPushNotification();                      
                    });
                } else {
                    Growl.error({
                        title: "Login Error",
                        text: "User authentication failed. Please retry."
                    });
                    // prevent persistent login bug
                    if (this.$("form").length == 0)
                        UIManager.navigateTo("home");
                }
            };

            api.loginUser(data, loginCallback);




        },
        enterDetect: function (e) {
            if (e.which == 13) this.onLoginClicked();
        }
    });
});