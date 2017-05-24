define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var dealManager = {};
    var loaded = false;
    var dealStatus = api.getDealStatus();
    var dealType = [{ "Key": "Sales", "Value": 10 }, { "Key": "Rentals", "Value": 20}];
    dealManager.editDeal = function (IdDeal, settings, callback) {

        var modalCallback = function (formData, modalComplete) {
            formData["DisplayAddress"] = formData["DisplayAddress"] || formData.address;
            var params = $.extend({ IdDeal: IdDeal }, formData);
            api.updateDeal(params, function (data) {
                console.log(params);
                modalComplete(data);
                if (callback) callback(data);
            });
        };

        var modalDefaults = api.getViewCache("dealDefaults") || { Channel: "Sales",
            DisplayAddress: "",
            address: "",
            IdListing: "",
            PropertyThumbnail: "",
            ListingPrice: "",
            MLSId: "",
            idlead: "",
            leadName: "",
            leadmode: 0,
            ContractPrice: "",
            ClosingDate: ""
        };
        modalDefaults = $.extend({ title: "Edit Deal", mode:"edit" }, modalDefaults, settings);
        console.log(modalDefaults);
        loadModal(settings, modalDefaults, modalCallback);


    };

    dealManager.addDeal = function (settings, callback) {

        var modalCallback = function (formData, modalComplete) {
            formData.DisplayAddress = formData.DisplayAddress || formData.address;

            api.appendRecordLookup($.extend({}, formData, { "Title": formData.DisplayAddress, "thumbnail": formData.PropertyThumbnail }));
            
            api.addDeal($.extend({}, formData), function (data) {
                modalComplete(data);
                if (callback) callback(data);
            });

        };
        var modalDefaults = api.getViewCache("dealDefaults") || {
            Channel: "sales",
            DisplayAddress: "",
            address: "",
            IdListing: "",
            PropertyThumbnail: "",
            ListingPrice: "",
            MLSId: "",
            idlead: "",
            leadName: "",
            leadmode: 0,
            ContractPrice: "",
            ClosingDate: ""
        };
        modalDefaults = $.extend({ title: "Add Deal" }, modalDefaults, settings);
        loadModal(settings, modalDefaults, function (formData, modalComplete) {

            if (formData["IdListing"]) {
                modalCallback(formData, modalComplete);
            } else {
                api.getUserDetail(function (user) {
                    var parts = [];
                    parts.push(user.IdWebsite);
                    parts.push("l");
                    parts.push("manual");
                    parts.push(formData["MLSId"]);
                    parts.push((new Date()).valueOf());

                    formData["IdListing"] = parts.join("-");
                    modalCallback(formData, modalComplete);
                });
            }
        });

    };

    function loadModal(settings, modalDefaults, modalCallback) {
        var modal = UIManager.loadModal('modal-add-deal', { status: dealStatus, type: dealType, editMode: (modalDefaults.mode=="edit") }, modalDefaults, modalCallback);
        modal.find(".uniform").uniform();
        if (!modal.loaded) {
            $('.form_datetime').datetimepicker('setStartDate', null);

            modal.on("click", ".btn-search", function () {
                var value = modal.find(".address").val();

                if (value) {

                    api.getListings({ keyword: value }, function (response) {
                        if (response.Status) {
                            var listings = response.Data.listings;
                            if (listings.length == 0) modal.find(".search-listing").find(".form-group").html("<p>No matching listings found.</p>").end().show();
                            else {
                                var listingdata = "";
                                $.each(listings, function (ind, listing) {
                                    var displayDealListing = listing.AddressDisplay;
                                    console.log(config.enableGTS);
                                    if (config.enableGTS) {
                                        displayDealListing = listing.Address;
                                    }
                                    var propThumb = listing.PropertyThumbnail;
                                    if (listing.Photos.length > 0) {
                                        propThumb = listing.Photos[0].Value;
                                    }
                                    listingdata += ("<li class='listing' data-thumb='" + propThumb + "' data-idlisting='" + listing.IdListing + "' data-channel='" + listing.Channel + "'  data-mlsid='" + listing.IdMLS + "' data-listingprice='" + listing.PriceUnformatted + "'><a>" + displayDealListing + "</a></li>");
                                });
                                if (listingdata.length > 0) {
                                    modal.find(".add-listing").find("input").val("").end().hide();
                                    modal.find(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                                }
                            }
                        }

                    });
                }
            });

            modal.on("click", ".listing", function () {
                modal.find(".address").val($(this).text());
                modal.find(".search-listing").find(".form-group").empty().end().hide();

                modal.find("select[name=Channel]").removeAttr('disabled');
                modal.find("input[name=IdListing]").removeAttr('disabled');
                modal.find("input[name=DisplayAddress]").removeAttr('disabled');
                modal.find("input[name=ListingPrice]").removeAttr('disabled');
                modal.find("input[name=MLSId]").removeAttr('disabled');
                modal.find("input[name=PropertyThumbnail]").removeAttr('disabled');

                modal.find("select[name=Channel]").val($(this).data("channel"));
                $.uniform.update();

                modal.find("input[name=IdListing]").val($(this).data("idlisting"));
                modal.find("input[name=DisplayAddress]").val($(this).text());
                modal.find("input[name=ListingPrice]").val($(this).data("listingprice"));
                modal.find("input[name=MLSId]").val($(this).data("mlsid"));
                modal.find("input[name=PropertyThumbnail]").val($(this).data("thumb"));
            });

            modal.on("click", ".btn-new", function () {
                modal.find(".address").val("");

                modal.find("select[name=Channel]").removeAttr('disabled');
                modal.find("input[name=IdListing]").removeAttr('disabled');
                modal.find("input[name=DisplayAddress]").removeAttr('disabled');
                modal.find("input[name=ListingPrice]").removeAttr('disabled');
                modal.find("input[name=MLSId]").removeAttr('disabled');
                modal.find("input[name=PropertyThumbnail]").removeAttr('disabled');

                modal.find("select[name=Channel]").val("Sales");
                $.uniform.update();
                modal.find("input[name=IdListing]").val("");
                modal.find("input[name=DisplayAddress]").val("");
                modal.find("input[name=ListingPrice]").val("");
                modal.find("input[name=MLSId]").val("");
                modal.find("input[name=PropertyThumbnail]").val("");
                modal.find(".search-listing").find(".form-group").empty().end().hide();
                modal.find(".add-listing").show();
            });

            modal.on("focusin", ".formatMoney", function () {
                $(this).val($(this).val().replace(/\D/g, ''));
            });

            modal.on("focusout", ".formatMoney", function () {
                $(this).val(formatMoney($(this).val(), 0, ""));
            });



            var ajaxSource = function (request, response) {

                api.lookupLeadService({ match: request.term, mode: modalDefaults.leadmode }, function (returndata) {
                    if (returndata.Status) {
                        response($.map(returndata.Data.leads, function (item) {
                            return {
                                label: item.Name,
                                value: item.Name,
                                id: item.IdLead
                            };
                        }));
                    }

                }, $("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
            };

            //$('.autocomplete-lead').val();
            modal.find(".autocomplete-lead").one("keydown", function () {

                modal.find(".autocomplete-lead").autocomplete({
                    source: ajaxSource,
                    minLength: 3,
                    select: function (e, ui) {
                        $(this).val(ui.item.value);
                        api.setViewCache("IdLead", ui.item.id);
                        modal.find("input[name=idlead]").val(ui.item.id);
                        return false;
                    },
                    appendTo: "#suggestBox",
                    response: function (event, ui) {
                        // ui.content is the array that's about to be sent to the response callback.
                        if (ui.content.length === 0) {
                            modal.find("#empty-message").text("No leads found");
                        } else {
                            modal.find("#empty-message").empty();
                        }
                    }
                });

                modal.find(".autocomplete-lead").one("autocompletesearch", function () {
                    modal.find(".autocomplete-lead").autocomplete("option", "source", ajaxSource);
                });


            });


        }

        modal.find("#empty-message").empty();

        modal.find("#empty-message-listings").empty();
        if (settings.source == "listingdetailview") {
            modal.find(".current-listing").hide();
            modal.find(".add-listing").addClass("for-listing").show().find(".col-lg-6").hide();
        } else if (settings.source == "dealdetailview") {

            modal.find(".add-listing").show();

            modal.find("select[name=Channel]").attr('disabled', 'disabled');
            modal.find("input[name=IdListing]").attr('disabled', 'disabled');
            modal.find("input[name=DisplayAddress]").attr('disabled', 'disabled');
            //modal.find("input[name=ListingPrice]").attr('disabled', 'disabled');
            modal.find("input[name=MLSId]").attr('disabled', 'disabled');
            modal.find("input[name=PropertyThumbnail]").attr('disabled', 'disabled');
        } else {
            modal.find(".search-listing").find(".form-group").empty().end().hide();
            modal.find(".add-listing").find("input").val("").end().hide();
        }

        modal.modal("show");
    };

    return dealManager;
});

