define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var dealManager = {};
    var loaded = false;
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
        modalDefaults = $.extend({}, modalDefaults, settings);
        console.log("modal defaults");
        console.log(modalDefaults);
        var loadModal = function (leads) {
            var modal = UIManager.loadModal('modal-add-deal', { leads: leads }, modalDefaults, modalCallback);

            modal.find(".form_datetime").datetimepicker({
                format: "m/d/yyyy",
                autoclose: true,
                startView: "month",
                minView: "month",
                maxView: "month",
                todayBtn: true,
                minuteStep: 15,
                startDate: getTodayDate("yyyy-mm-dd"),
                pickerPosition: "bottom-left"
            });

            if (api.getViewCache("view") == "listingdetailview") {
                modal.find(".current-listing").hide();
                modal.find(".add-listing").addClass("for-listing").show().find(".col-lg-6").hide();
            } else {
                modal.find(".search-listing").find(".form-group").empty().end().hide();
                modal.find(".add-listing").find("input").val("").end().hide();
            }



            modal.modal("show");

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

                $("input[name=IdListing]").val($(this).data("idlisting"));
                $("input[name=DisplayAddress]").val($(this).text());
                $("input[name=ListingPrice]").val($(this).data("listingprice"));
                $("input[name=MLSId]").val($(this).data("mlsid"));
            });

            modal.on("click", ".btn-new", function () {
                $(".address").val("");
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


            loaded = true;
            return modal;
        };

        var modal;

        if (modalDefaults.idlead && modalDefaults.leadName) {
            console.log("loading only one lead");
            modal = loadModal([{ IdLead: modalDefaults.idlead, Name: modalDefaults.leadName}]);
            return modal;
        } else {

            if (!loaded) {
                //if (api.getViewCache("leads")) {
                //    modal = loadModal(api.getViewCache("leads"));
                //} else {
                    api.getLeads({ "mode": 0 }, function (result) {
                        api.setViewCache("leads", result);
                        modal = loadModal(result);
                    });
                //}
            } else {
                modal = UIManager.getModal('modal-add-deal', modalDefaults, modalCallback);
                modal.find(".search-listing").find(".form-group").empty().end().hide();
                modal.find(".add-listing").find("input").val("").end().hide();
                modal.modal("show");
            }
        }
    };

    return dealManager;
});
