define(["config","api"], function (config, api) {
    var AddonManager = {};

    var defaultAddon = {

        dashboardview: {

            init: function () {
            },
            loadTab: function (tab) {
            }
        },
        leadmanagerview: {

            init: function () {
            },
            sortDefaultByLeadStatus: function () {
            }
        },
        leaddetailview: {

            init: function () {
            },
            toggleActivityButton: function () {
            },
            associateLeadListings: function () {
            }
        },
        templatemanagerview: {
            init: function () {
            },
            setDefaultTemplateGroup: function () {
            }
        },
        pocketlistingmanagerview: {

            getPocketListings: function (data, callback) {
                //console.log("calling default getPocketListings");
                api.getPocketListings({}, function (response) {
                    callback(response);
                });
            }
        },
        contactmanagerview: {
            init: function () {
            },
            setDefaultGroup: function () {
            }
        }
    };

    AddonManager.getAddon = function (view, options, callback) {
        var addon = defaultAddon[view];

        if (options.isMobile) {
            callback(addon);
        } else {
            var viewName = view.substr(0, view.indexOf("view"));
            var idWebsite = options.UserDetail.IdWebsite;

            if (idWebsite) {
                require(["custom/addons/" + idWebsite], function (custom) {
                    $.extend(addon, custom[view]);
                    callback(addon);
                }, function (err) {
                    callback(addon);
                });
            }
        }
    };

    return AddonManager;
});