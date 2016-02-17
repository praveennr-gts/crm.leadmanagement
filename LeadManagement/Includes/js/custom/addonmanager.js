define(["config", "api"], function (config, api) {
    var AddonManager = {};

    var defaultAddon = {
        dealdetailview: {
            init: function () {
            }
        },
        dealmanagerview: {
            init: function () {
            },
            getCustomContent: function (aData) {
                return aData.DealSide;
            }
        },
        dashboardview: {
            init: function () {
            },
            loadTab: function (tab) {
            },
            getFollowUps: function () {
            }
        },
        campaignmanagerview: {
            init: function () {
                api.setViewCache("curSymbol", "$");
            }
        },
        campaigndetailview: {
            init: function () {
                api.setViewCache("curSymbol", "$");
            }
        },
        offlinelistingmanagerview: {
            init: function (id) {
                api.setViewCache("offlinetype", "offline");
            },
            getListingsByFlag: function (filters, callback) {
                api.getOfflineListings(filters, callback);
            }
        },
        leadmanagerview: {

            init: function (options) {
            },
            setDefaultFilterByLeadType: function () {
            },
            sortDefaultByLeadStatus: function () {
            }
        },
        leaddetailview: {
            init: function () {
                api.setViewCache("curSymbol", "$");
            },
            displayReferralPercentage: function (boolDisplayFlag, referralPercentage) {
                //do nothing
            }
        },
        templatemanagerview: {
            init: function () {
            },
            setDefaultTemplateGroup: function () {
            },
            setDefaultSharedFilter: function () {
            },
            showAddTemplateButton: function (isAdminMode) {
                return true;
            }
        },
        reportmanagerview: {
            initDates: function () {
            }
        },
        contactmanagerview: {
            init: function () {
            },
            setDefaultGroup: function () {
            }
        },
        listingmanagerview: {
            init: function () {
                api.setViewCache("curSymbol", "$");
            },
            loadDefaultFilter: function () {
                return;
            }
        },

        listingdetailview: {
            init: function (id) {
                api.setViewCache("curSymbol", "$");
            },
            parseRawData: function () {
                return null;
            },

            getListingSeller: function () {
                return null;
            },
            getListingRawDateAvailable: function () {
                return null;
            },
            displayListingDetailCREST: function () {
                return null;
            },
            getPropertyWebsiteSettings: function (isAdmin, isListingAgent) {
                return (isAdmin || isListingAgent) && config.enablePropertyWebsite;
            },
            overridePrintBrochureSettings: function (isAdmin) {
                return false;
            }
        },
        pocketlistingdetailview: {
            init: function () {
                api.setViewCache("enableMapLookup", true);
            },
            getContactInfo: function (contactInfo) {
                return {};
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