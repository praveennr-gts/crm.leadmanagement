define(["uimanager", "api", "config", "search-listings"], function (UIManager, api, config) {
    var xcelerateConnectManager = {};
    var recommendedListings = [];
    xcelerateConnectManager.Show = function (settings) {
        var modalDefaults = $.extend({}, {
            idlistings: [],
            lead: null,
            searchin: "address",
            xcelerateConnectAdminUrl: ""
        },
        settings);

        var modalCallback = function (formData, modalComplete) {
            if (formData.submittype == "sendlink") {
                api.xcelerateConnectSendLink({ idlead: modalDefaults.lead.IdLead }, function (result) {
                    UIManager.promptResult(result, "Send lead XcelerateConnect link ", null);
                });
            }
        };

        if (modalDefaults.lead) {
            var idlead = modalDefaults.lead.IdLead;
            var token = modalDefaults.lead["RecommendedLeadToken"];
            if (token) {
                api.getUtilityServiceContext({}, function (context) {

                    var url = context.XcelerateConnectUrl + "?token=" + token + "&ref=" + context.Token;
                    modalDefaults = $.extend({}, modalDefaults, { xcelerateConnectAdminUrl: url, idlead: idlead });

                    getRecommendedListings(token, function (listings) {

                        recommendedListings = $.extend(true, [],
                        listings.map(function (l) {
                            return l.IdListing;
                        }));
                        loadModal(modalDefaults, modalCallback);
                    });
                });
            } else {
                loadModal($.extend({}, modalDefaults, { idlead: idlead }), modalCallback);
            }

        }

    };

    function getRecommendedListings(token, callback) {
        var spinnerTarget = $("#recommendedListings");
        var spinnerEle = $("<i class='icon-spinner icon-spin'></i>");
        api.getRecommendedListings({ RecommendedLeadToken: token }, function (response) {
            if (response.Status) {
                if (callback) callback(response.Data.recommendedListings);
                if (response.Data.recommendedListings) {
                    
                    $("#recommendedListings").html(UIManager.getTemplate({
                        path: "misc/",
                        template: "recommendedlistings",
                        data: {
                            listings: response.Data.recommendedListings,
                            count: response.Data.recommendedListings.length,
                            wrappedExpired: function() {
                                return function(text, render) {
                                    if (render(text) === "true") return "<span class='label label-gray'>Expired</span>";
                                    else return '';
                                };
                            }
                        }
                    }));
                }
            }
        }, spinnerTarget, spinnerEle);
    }

    function loadModal(modalDefaults, modalCallback) {

        var modal = UIManager.loadModal('modal-xcelerate-connect', { xcelerateConnectAdminUrl: modalDefaults.xcelerateConnectAdminUrl }, modalDefaults, modalCallback);
        modal.find(".uniform").uniform();

        if (!modal.loaded) {

            $("#listings").searchListings({
                validateListingRenderStatusCallback: function (listing) {
                    return (recommendedListings.length > 0 && $.inArray(listing.IdListing, recommendedListings) > -1);
                },
                listingSelectCallback: function (selectedListings) {
                    var ids = selectedListings.map(function (ele) {
                        return ele.IdListing;
                    });
                    var params = $.extend({}, { IdListings: ids.join(","), idlead: modalDefaults.lead.IdLead });
                    api.xcelerateConnect(params, function (data) {
                        UIManager.promptResult(data, "Xcelerate Connect");
                        if (!modalDefaults.lead["RecommendedLeadToken"]) {
                            modalDefaults.lead["RecommendedLeadToken"] = data.Data.RecommendedLeadToken;
                            api.getUtilityServiceContext({}, function (context) {
                                var url = context.XcelerateConnectUrl + "?token=" + token + "&ref=" + context.Token;
                                var aViewWebsite = modal.find("a.view-website");
                                aViewWebsite.removeClass("disabled").prop('href', url);
                                modal.find(".btn.view-website").removeClass("disabled");
                            });
                        }
                        var token = modalDefaults.lead["RecommendedLeadToken"] || data.Data.RecommendedLeadToken;
                        getRecommendedListings(token, function (listings) {
                            recommendedListings = $.extend(true, [],
                                    listings.map(function (l) {
                                        return l.IdListing;
                                    }));
                        });
                    });
                }
            });

        } else {
            $("#listings").data('searchListings').clearSearch();
        }

        modal.modal("show");
    };


    return xcelerateConnectManager;
});

