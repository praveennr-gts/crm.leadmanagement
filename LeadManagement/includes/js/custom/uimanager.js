define(["mustache", "api", "module"], function (Mustache, api, module) {
    var tplBaseUrl = module.config().tplBaseUrl;
    var isMobile = module.config().isMobile;
    var UIManager = {};
    var navHistory = [];

    UIManager.formatView = function (view) {
        view.$(".uniform").uniform();
        view.$(".chzn-select").select2();
        view.$('.icheck').iCheck({
            checkboxClass: 'icheckbox_flat-aero',
            radioClass: 'iradio_flat-aero'
        });
    };

    UIManager.setupNavbar = function (view, name) {

        $("#Logout").on("click", function () {
            api.logoutUser(function (result) {
                if (result.success) {
                    UIManager.navigateTo("Home");
                    navHistory = [];
                } else {
                    Growl.error({
                        title: "Logot Error",
                        text: "User Logout failed. Please retry."
                    });
                }
            });
        });

        $("#Profile").on("click", function () {
            api.getUserDetail(function (result) {
                var modal = UIManager.loadModal(
                    'modal-profile',
                    result,
                    { password: "" },
                    function (formData, modalComplete) {
                        if ($("#txtPassword").val().length > 0 && $("#txtPassword").val().length < 7) {
                            $("#txtPassword").validationEngine('showPrompt', '* Min 7 characters', 'load');
                            return;
                        }
                        api.updateProfile(formData, function (data) {
                            modalComplete(data);
                        });
                    });
                modal.modal("show");
            });
        });

        $(".primary-sidebar li a, #ios-footer .btn-group a.link").click(function () {
            var view = $(this).data("ref");
            UIManager.navigateTo(view);
        });

        if (isMobile)
            view.$(".show-browser").remove();
        else
            view.$(".show-mobile").remove();

        $(".primary-sidebar ul li a").each(function () {
            var a = $(this).data("ref");
            if (name == (a + "view")) { $(this).closest("li").addClass("active"); }
        });

        $("#ios-footer .btn-group a.link").each(function () {
            var a = $(this).data("ref");
            if (name == (a + "view")) { $(this).addClass("active"); }
        });

        UIManager.subview = view;
    };

    UIManager.masterView = null;
    UIManager.subview = null;

    UIManager.navigateTo = function (view) {
        if (isMobile) {
            view = view + "view";
            // required for mobile, as it is case sensitive.
            view = view.toLowerCase();
            var options;

            if (UIManager.masterView) {
                UIManager.subview.remove();
                options = { view: view, curUser: api.getUserName(), isMobile: true };
                UIManager.masterView.render(options);
                navHistory.push(options);
            }
            else {
                require(["./views/masterview"], function (View) {
                    options = { view: view, isMobile: true };
                    UIManager.masterView = new View(options);
                });
            }
        } else {
            window.location = "/" + view;
        }
    };

    UIManager.navigateToDetail = function (view, id) {
        if (isMobile) {
            view = view + "view";
            // required for mobile, as it is case sensitive.
            view = view.toLowerCase();

            UIManager.subview.remove();
            var options = { view: view, curUser: api.getUserName(), idLead: id, isMobile: true };
            UIManager.masterView.render(options);
            navHistory.push(options);
        } else {
            window.location = "/" + view + "/" + id;
        }
    };

    UIManager.navigateToLead = function (view, status) {
        if (isMobile) {
            view = view + "view";
            // required for mobile, as it is case sensitive.
            view = view.toLowerCase();

            UIManager.subview.remove();
            var options = { view: view, curUser: api.getUserName(), isMobile: true, status: status };
            UIManager.masterView.render(options);
            navHistory.push(options);
        }
        else {
            window.location = "/" + view + "#" + status;
        }
    };

    UIManager.navigateBack = function () {
        if (navHistory.length > 1) {
            var options = navHistory[navHistory.length - 2];

            if (options.view != "home") {
                navHistory.pop();
                UIManager.subview.remove();
                UIManager.masterView.render(options);
            }
        }
    };

    UIManager.openExternalUrl = function (url) {
        if (!isMobile) window.open(url, '_blank');
    };

    UIManager.resizeTables = function (target, arr) {

        for (var i = 0; i < arr.length; i++) {
            target.fnSetColumnVis(arr[i], ($(window).width() > 767));
        }

    };

    UIManager.getTemplate = function (params) {
        return getTemplateAjax(params);
    };

    var modals = {};


    // Load existing modals
    UIManager.getModal = function (name, defaults, callback) {
        //remove all event listener on .btn-once -- for reusable modal only.

        var modal = modals[name];
        if (modal) {
            modal.find(".btn-once").off();
            setupModal(modal, defaults, callback);
        }

        return modal;
    };

    // Load existing wizards
    UIManager.getWizard = function (name, defaults) {
        var wizardModal = modals[name];

        if (defaults) {
            console.log(wizardModal.el);
            wizardModal.el.deserializeJSON(defaults);
            wizardModal.el.find(".chzn-select").trigger("change");
            $.uniform.update();
        }

        return wizardModal;
    };
    // Load wizard from template and set it up
    UIManager.loadWizard = function (name, context, options) {

        var wizardModalHtml = getTemplateAjax({ template: name, data: context, path: "modals/" });
        var wizardModal = $(wizardModalHtml);

        $("body").append(wizardModal);

        wizardModal.find(".chzn-select").select2();
        wizardModal.find(".uniform").uniform();

        wizardModal = wizardModal.wizard(options);
        wizardModal.el.find("form").addClass("fill-up");
        modals[name] = wizardModal;

        return wizardModal;
    };

    // Load modal from template
    UIManager.loadModal = function (name, context, defaults, callback) {
        var modalHtml = getTemplateAjax({ template: name, data: context, path: "modals/" });
        var modal = $(modalHtml);

        if (name in modals)
            modals[name].remove();

        modals[name] = modal;
        $("body").append(modal);

        modal.find(".chzn-select").select2();
        modal.find(".uniform").uniform();

        modal.find("form").on("submit", function () {
            return false;
        });

        setupModal(modal, defaults, callback);

        return modal;
    };

    UIManager.promptResult = function (result, title, callback) {
        if (result.Status) {
            Growl.success({ title: "Success", text: title + " succeeded" });
            callback && callback(result);
        } else
            Growl.error({ title: "Error", text: title + " failed. Please retry." });
    };

    function setupModal(modal, defaults, callback) {
        if (defaults) {
            modal.deserializeJSON(defaults);
            modal.find(".chzn-select").trigger("change");
            $.uniform.update();
        }

        if (callback) {

            var form = modal.find("form:first");

            modal.off(".modalManager");

            modal.on("click.modalManager", "input,textarea", function () {
                $(this).validationEngine('hide');
            });

            modal.on("click.modalManager", ".btn-submit", function () {
                if (form.validationEngine("validate")) {
                    var data = form.serializeObject();

                    callback(data, function (result) {
                        UIManager.promptResult(result, modal.data("title"));
                        modal.modal('hide');
                    });
                }
            });
        }
    };

    var mustache_templates = {};

    var defaults = {
        path: "",
        extension: ".txt",
        callback: $.noop
    };

    function getTemplateAjax(params) {
        var options = $.extend({}, defaults, params);

        var template = mustache_templates[options.template];

        if (!template) {
            $.ajax({
                url: tplBaseUrl + options.path + options.template + options.extension,
                dataType: "text",
                async: false,
                success: function (data) {
                    mustache_templates[options.template] = template = data;
                }
            });
        };

        return Mustache.render(template, options.data);
    };

    return UIManager;
});