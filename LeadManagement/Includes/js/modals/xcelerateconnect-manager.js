define(["uimanager", "api", "config", "search-listings"], function (UIManager, api, config) {
    var xcelerateConnectManager = {};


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
                console.log(formData);
                api.xcelerateConnectSendLink(formData, function (result) {
                    console.log(result);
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
                    loadModal([modalDefaults.lead], modalDefaults, modalCallback);
                });
            } else {
                loadModal([modalDefaults.lead], $.extend({}, modalDefaults, { idlead: idlead }), modalCallback);
            }

        } else {
            api.getLeads({ "mode": 0 }, function (result) {
                loadModal(result.Data.leads, modalDefaults, modalCallback);
            });
        }

    };
    function getRecommendedListings(token) {
        var spinnerTarget = $("#recommendedListings");
        var spinnerEle = $("<i class='icon-spinner icon-spin'></i>");
        api.getRecommendedListings({ RecommendedLeadToken: token }, function (response) {
            if (response.Status && response.Data.recommendedListings.length > 0) {
                $("#recommendedListings").html(UIManager.getTemplate({ path: "misc/", template: "recommendedlistings",
                    data: { listings: response.Data.recommendedListings,
                            wrappedExpired: function () {
                                    return function (text, render) {
                                        if (render(text) === "true") return "<span class='label label-gray'>Expired</span>";
                                        else return '';
                                    };
                                }    } 
                }));
            }
        }, spinnerTarget, spinnerEle);
    }

    function loadModal(leads, modalDefaults, modalCallback) {

        var modal = UIManager.loadModal('modal-xcelerate-connect', { leads: leads, xcelerateConnectAdminUrl: modalDefaults.xcelerateConnectAdminUrl }, modalDefaults, modalCallback);
        modal.find(".uniform").uniform();

        if (!modal.loaded) {

            if (modalDefaults.lead && modalDefaults.lead.RecommendedLeadToken != "") {
                getRecommendedListings(modalDefaults.lead.RecommendedLeadToken);
            }

            $('.flipover').on("click", function (e) {
                $(".flip").find('.card').toggleClass('flipped');
                if ($(this).html() == "View All") {
                    $(this).html("Add Listing");
                    if (modalDefaults.lead && modalDefaults.lead.RecommendedLeadToken) {
                        getRecommendedListings(modalDefaults.lead.RecommendedLeadToken);
                    }
                } else {
                    $(this).html("View All");
                }
            });

            $("#listings").searchListings({ listingSelectCallback: function (selectedListings) {
                var ids = selectedListings.map(function (ele) {
                    return ele.IdListing;
                });
                var params = $.extend({}, { IdListings: ids.join(","), idlead: modalDefaults.lead.IdLead });
                console.log(params);
                api.xcelerateConnect(params, function (data) {
                    UIManager.promptResult(data, "Xcelerate Connect");
                });
            }
            });
            modal.on("click", ".add", function (e) {
                $("#lblConnectedListings").validationEngine('hide');
                var ele = $(this);
                var connectedListings = modal.find("[data-section='connectedlistings'] .tagsinput");
                ele.removeClass("add").addClass("remove").find("i").removeClass("icon-circle-arrow-right").addClass("icon-remove-sign").end().parent(".tag").appendTo(connectedListings);
            });
            modal.on("click", ".remove", function (e) {
                var ele = $(e.currentTarget).parent();
                ele.remove();
            });

        } else {
            $("#listings").data('searchListings').clearSearch();
        }
        //initializing
        modal.find(".tagsinput").html("");
        modal.find("[name='searchlisting']").val("");
        $(".search-listing").find(".form-group").html("");
        if (modalDefaults["idlistings"].length) {
            $.each(modalDefaults["idlistings"], function (ind, id) {
                api.getListing({ idlisting: id }, function (data) {
                    if (data.Status) {
                        var listing = data.Data.listing;
                        var sectionListings = modal.find("[data-section='suggestedlistings'] .tagsinput");
                        sectionListings.append(listingEle(listing));
                    }
                });
            });

        }
        modal.on("change", "select[name='idlead']", function (e) {
            $("#lblLead").validationEngine('hide');
        });
        modal.modal("show");
    };

    function listingEle(listing) {


        var remove = $("<a/>");
        remove.addClass("add");

        remove.html(" <span><i class='icon-circle-arrow-right'></i></span>");

        var ele = $("<span/>").data("id", listing.IdListing);
        ele.addClass("tag");
        var address = (listing.AddressFormatted ? listing.AddressFormatted : listing.AddressDisplay);
        var displayValue = listing.IdMLS + ": " + address;
        ele.html(displayValue);
        ele.append(remove);
        return ele;
    };

    return xcelerateConnectManager;
});

