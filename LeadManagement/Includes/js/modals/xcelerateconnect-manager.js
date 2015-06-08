define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var xcelerateConnectManager = {};

    xcelerateConnectManager.Show = function (settings, callback) {
        var modalDefaults = $.extend({}, {
            idlistings: [],
            lead: null,
            searchin: "address",
            xcelerateConnectAdminUrl: "",
            idlead: ""
        },
        settings);



        var modalCallback = function (formData, modalComplete) {
            console.log(formData.submittype);
            if (formData.submittype == "sendlink") {
                console.log(formData);
                api.xcelerateConnectSendLink(formData, function (result) {
                    console.log(result);
                    UIManager.promptResult(result, "Send lead XcelerateConnect link ", null);
                });
            } else {
                $("#lblLead").validationEngine('hide');
                $("#lblConnectedListings").validationEngine('hide');
                var ids = [];
                var connectedListings = $("[data-section='connectedlistings'] ");
                $.each(connectedListings.find(".tagsinput > span"), function (i, listing) {
                    var idListing = $(listing).data("id");
                    ids.push($(listing).data("id"));
                });

                if (ids.length == 0) {
                    $("#lblConnectedListings").validationEngine('showPrompt', 'Please select listings to recommend to selected lead', 'load');
                    return;
                }
                var params = $.extend({}, formData, { IdListings: ids.join(",") });

                api.xcelerateConnect(params, function (data) {
                    modalComplete(data);
                    if (callback) callback(data);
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
                    console.log("modaldefaults");
                    console.log(modalDefaults);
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


    function loadModal(leads, modalDefaults, modalCallback) {

        var modal = UIManager.loadModal('modal-xcelerate-connect', { leads: leads, xcelerateConnectAdminUrl: modalDefaults.xcelerateConnectAdminUrl }, modalDefaults, modalCallback);
        modal.find(".uniform").uniform();
        if (!modal.loaded) {
            modal.find(".tagsinput").html("").sortable({ forcePlaceholderSize: true }).disableSelection();
            modal.on("click", ".btn-search", function () {
                $(".search-listing").find(".form-group").html('');
                var value = $("[name='searchlisting']").val();

                var searchin = $("#searchin").val();
                if (searchin == "") {
                    searchin = "address";
                }
                var suggestedListings = modal.find("[data-section='suggestedlistings'] .tagsinput");
                if (value) {
                    if (searchin == "address") {
                        api.getListings({ keyword: value }, function (response) {
                            var listings = response.Data.listings;


                            if (listings.length == 0) {
                                $(".js-nolisting").attr("visible", true);
                            } else {
                                $(".js-nolisting").attr("visible", false);
                                var listingdata = "";
                                $.each(listings, function (ind, listing) {
                                    //listingdata += ("<li class='listing' data-idlisting='" + listing.IdListing + "'  data-mlsid='" + listing.IdMLS + "'><a>" + listing.AddressDisplay + "</a></li>");
                                    suggestedListings.append(listingEle(listing));
                                });
                                if (listingdata.length > 0) {
                                    $(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                                };
                            }

                        });
                    } else {
                        api.getListingByMLSId({ idmls: value, pipeline: "1" }, function (data) {
                            if (data.Status) {
                                var listing = data.Data.listing;
                                if (listing) {
                                    //var listingdata = ("<li class='listing' data-idlisting='" + listing.IdListing + "'  data-mlsid='" + listing.IdMLS + "'><a>" + listing.AddressDisplay + "</a></li>");
                                    //$(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                                    suggestedListings.append(listingEle(listing));
                                    $(".js-nolisting").attr("visible", false);
                                }
                                else {
                                    $(".js-nolisting").attr("visible", true);
                                }
                            } else {
                                $(".js-nolisting").attr("visible", true);
                            }
                        });
                    }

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

