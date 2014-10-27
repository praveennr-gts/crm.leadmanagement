define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var dealManager = {};
    var loaded = false;
    var dealStatus = [{ Value: 10, Key: "Under Contract" }, { Value: 20, Key: "Closed"}];
    dealManager.editDeal = function (IdDeal, settings, callback) {

        var modalCallback = function (formData, modalComplete) {
            var params = $.extend({ IdDeal: IdDeal }, formData);
            console.log(params);
            api.updateDeal(params, function (data) {
                modalComplete(data);
                if (callback) callback(data);
            });
        };
        var modalDefaults = {
            DisplayAddress: "",
            address: "",
            IdListing: "",
            PropertyThumbnail: "",
            ListingPrice: "",
            MLSId: "",
            idlead: "",
            ContractPrice: "",
            datecreated: ""
        };
        modalDefaults = $.extend({ title: "Edit Deal" }, modalDefaults, settings);



        if (modalDefaults.idlead && modalDefaults.leadName) {
            loadModal([{ IdLead: modalDefaults.idlead, Name: modalDefaults.leadName}], settings, modalDefaults, modalCallback);
        } else {
            api.getLeads({ "mode": 0 }, function (result) {
                loadModal(result, settings, modalDefaults, modalCallback);
            });
        }


    };

    dealManager.addDeal = function (settings, callback) {

        var modalCallback = function (formData, modalComplete) {
            api.addDeal(formData, function (data) {
                modalComplete(data);
                if (callback) callback(data);
            });
        };
        var modalDefaults = {
            DisplayAddress: "",
            address: "",
            IdListing: "",
            PropertyThumbnail: "",
            ListingPrice: "",
            MLSId: "",
            idlead: "",
            ContractPrice: "",
            datecreated: ""
        };
        modalDefaults = $.extend({ title: "Add Deal" }, modalDefaults, settings);

        
        if (modalDefaults.idlead && modalDefaults.leadName) {
            loadModal([{ IdLead: modalDefaults.idlead, Name: modalDefaults.leadName}], settings, modalDefaults, modalCallback);
        } else {
            api.getLeads({ "mode": 0 }, function (result) {
                loadModal(result, settings, modalDefaults, modalCallback);
            });
        }


    };
    function loadModal(leads, settings, modalDefaults, modalCallback) {
        var modal = UIManager.loadModal('modal-add-deal', { leads: leads, status: dealStatus }, modalDefaults, modalCallback);

            if (!modal.loaded) {
                modal.on("click", ".btn-search", function () {
                    var value = $(".address").val();

                    if (value) {

                        api.getListings({ keyword: value }, function (listings) {
                            if (listings.length == 0) $(".search-listing").find(".form-group").html("<p>No matching listings found.</p>").end().show();
                            else {
                                var listingdata = "";
                                $.each(listings, function (ind, listing) {
                                    listingdata += ("<li class='listing' data-idlisting='" + listing.IdListing + "' data-mlsid='" + listing.IdMLS + "' data-listingprice='" + listing.PriceUnformatted + "'><a>" + listing.AddressDisplay + "</a></li>");
                                });
                                if (listingdata.length > 0) {
                                    $(".add-listing").find("input").val("").end().hide();
                                    $(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                                }
                            }
                        });
                    }
                });

                modal.on("click", ".listing", function () {
                    $(".address").val($(this).text());
                    $(".search-listing").find(".form-group").empty().end().hide();


                    $("input[name=IdListing]").removeAttr('disabled');
                    $("input[name=DisplayAddress]").removeAttr('disabled');
                    $("input[name=ListingPrice]").removeAttr('disabled');
                    $("input[name=MLSId]").removeAttr('disabled');

                    $("input[name=IdListing]").val($(this).data("idlisting"));
                    $("input[name=DisplayAddress]").val($(this).text());
                    $("input[name=ListingPrice]").val($(this).data("listingprice"));
                    $("input[name=MLSId]").val($(this).data("mlsid"));
                });

                modal.on("click", ".btn-new", function () {
                    $(".address").val("");

                    $("input[name=IdListing]").removeAttr('disabled');
                    $("input[name=DisplayAddress]").removeAttr('disabled');
                    $("input[name=ListingPrice]").removeAttr('disabled');
                    $("input[name=MLSId]").removeAttr('disabled');

                    $("input[name=IdListing]").val("");
                    $("input[name=DisplayAddress]").val("");
                    $("input[name=ListingPrice]").val("");
                    $("input[name=MLSId]").val("");
                    $(".search-listing").find(".form-group").empty().end().hide();
                    $(".add-listing").show();
                });

                modal.on("focusin", ".formatMoney", function () {
                    $(this).val($(this).val().replace(/\D/g, ''));
                });

                modal.on("focusout", ".formatMoney", function () {
                    $(this).val(formatMoney($(this).val(), 0, ""));
                });


            }

            if (settings.source == "listingdetailview") {
                modal.find(".current-listing").hide();
                modal.find(".add-listing").addClass("for-listing").show().find(".col-lg-6").hide();
                
            } else if (settings.source == "dealdetailview") {
                
                modal.find(".add-listing").show();

                $("input[name=IdListing]").attr('disabled', 'disabled');
                $("input[name=DisplayAddress]").attr('disabled', 'disabled');
                $("input[name=ListingPrice]").attr('disabled', 'disabled');
                $("input[name=MLSId]").attr('disabled', 'disabled');
                
            } else {
                modal.find(".search-listing").find(".form-group").empty().end().hide();
                modal.find(".add-listing").find("input").val("").end().hide();
            }

            modal.modal("show");
        };

    return dealManager;
});

