define(["config", "api", "uimanager"], function (config, api, UIManager) {

    var leadmanagerview = {};
    //LEADMANAGER
    leadmanagerview.sortDefaultByLeadStatus = function () {
        $("#myLeads table").DataTable().order([10, 'asc']).draw();
    };
    //END LEADMANAGER
    //LEADDETAIL
    var leaddetailview = {};
    leaddetailview.addLeadListingAssociation = function () {
        console.log(api.getViewCache("idLead"));
        var lead = api.getViewCache("leadContext");
        var idlead = api.getViewCache("idLead");
        var modal = UIManager.loadModal('modal-associate-listings',
            {},
            { idlead: idlead,
                address: "",
                IdListing: "",
                PropertyThumbnail: "",
                Channel: "",
                DisplayAddress: "",
                ListingPrice: "",
                Message: "",
                Beds: "",
                Baths: ""
            },
            function (formData, modalComplete) {
                var params = {};
                var titleparts = [];
                var title;
                titleparts.push(formData["DisplayAddress"]);
                if (formData["ListingPrice"]) {
                    titleparts.push(formatMoney(formData["ListingPrice"], 0, ".",",","$"));
                }
                var bedbathsparts = [];
                if (formData["Beds"]) {
                    bedbathsparts.push(formData["Beds"] + " BD ");
                }
                if (formData["Baths"]) {
                    bedbathsparts.push(formData["Baths"] + " BA ");
                }
                title = titleparts.join(" ") + bedbathsparts.join(" / ");


                params = $.extend({}, { title: title }, formData);
                //console.log(params);
                api.addLeadListingAssociation(params, function (data) {
                    if (data.Status) {
                        $("body").trigger("loadLeadData.addon");
                    }
                    modalComplete(data);
                    //will we display associated with the lead listings - contacted listings should we reload if so we must pass callback....
                });
            });

        if (!modal.loaded) {
            modal.on("click", ".btn-search", function () {
                var value = $(".address").val();

                if (value) {

                    api.getListings({ keyword: value }, function (response) {
                        if (response.Status) {
                            var listings = response.Data.listings;
                            if (listings.length == 0) $(".search-listing").find(".form-group").html("<p>No matching listings found.</p>").end().show();
                            else {
                                var listingdata = "";
                                $.each(listings, function (ind, listing) {
                                    listingdata += ("<li class='listing' data-beds='" + listing.Bedroom + "'data-baths='" + listing.BathsFull + "' data-idlisting='" + listing.IdListing + "' data-channel='" + listing.Channel + "'  data-thumbnail='" + listing.PropertyThumbnail + "' data-listingprice='" + listing.PriceUnformatted + "'><a>" + listing.AddressDisplay + "</a></li>");
                                });
                                if (listingdata.length > 0) {
                                    $(".add-listing").find("input").val("").end().hide();
                                    $(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                                }
                            }
                        }

                    });
                }
            });

            modal.on("click", ".listing", function () {
                $(".address").val($(this).text());
                $(".search-listing").find(".form-group").empty().end().hide();
                $("input[name=IdListing]").val($(this).data("idlisting"));
                $("input[name=PropertyThumbnail]").val($(this).data("thumbnail"));
                $("input[name=DisplayAddress]").val($(this).text());
                $("input[name=ListingPrice]").val($(this).data("listingprice"));
                $("input[name=Channel]").val($(this).data("channel"));
                $("input[name=Beds]").val($(this).data("beds"));
                $("input[name=Baths]").val($(this).data("baths"));
            });
        }
        modal.modal("show");

    };
    //END LEADDETAIL
    return {
        leadmanagerview: leadmanagerview,
        leaddetailview: leaddetailview
    };
});