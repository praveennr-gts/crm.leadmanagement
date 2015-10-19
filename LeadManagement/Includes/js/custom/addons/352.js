define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //LISTINGMANAGER
    var listingmanagerview = {};
    listingmanagerview.init = function () {
        initListingFilter();
    };
    var leaddetailview = {};
    leaddetailview.init = function () {
        initListingFilter();
    };
    var campaigndetailview = {};
    campaigndetailview.init = function () {
        initListingFilter();
    };
    var campaignmanagerview = {};
    campaignmanagerview.init = function () {
        initListingFilter();
    };
    var listingdetailview = {};
    listingdetailview.displayListingDetailCREST = function () {
        var rawData = api.getViewCache("rawData");
        try {

            if (rawData) {
                $("#listingDetailsCrest").show();
                buildRawXmlList(rawData["ArrayOfResidentialSaleListingDetail"], $("#listingDetailsCrest").find(".box-content"), "list", true);
                $('#list').data('sapling').expand();
            }
        } catch (ex) {
            //console.log(ex);
            return null;
        }
    };
    listingdetailview.isSellerDataDefined = function () {
        var rawData = api.getViewCache("rawData");
        try {
            if (rawData["ArrayOfSeller"]["Seller"]) {
                return true;
            }
        } catch (ex) {
            //console.log(ex);
            return false;
        }
        return false;
    };
    listingdetailview.displayListingSeller = function() {
        var rawData = api.getViewCache("rawData");
        try {
            if (rawData["ArrayOfSeller"]["Seller"]) {

                (function filter(obj) {
                    $.each(obj, function(key, value) {
                        if (value === "" || value === null) {
                            delete obj[key];
                        } else if (Object.prototype.toString.call(value) === '[object Object]') {
                            filter(value);
                        } else if ($.isArray(value)) {
                            $.each(value, function(k, v) { filter(v); });
                        }
                    });
                })(rawData["ArrayOfSeller"]["Seller"]); //remove all null or empty properties
                console.log("seller is defined");
                $("#listingSellerData").show();
                buildRawXmlList(rawData["ArrayOfSeller"], $("#listingSellerData"), "sellerlist", true);
                $('#sellerlist').data('sapling').expand();
            }
        } catch(ex) {
            //console.log(ex);
            return null;
        }
    };
    function initListingFilter() {
        api.setViewCache("curSymbol", "€");
        console.log("here");
        api.setViewCache("filterDefaults", {
            "lifestyle": "",
            "propertytype": "",
            "petpolicy": "",
            "beds": "0|0+",
            "baths": "0|0+",
            "keyword": "",
            "si": "other",
            "channel": "",
            "location": "",
            "pricemin": "0|€0",
            "pricemax": "999000000|€Max",
            "sizemin": "0|0 sq.ft.",
            "sizemax": "999000000|Max sq.ft.",
            "openhouse": "",
            "datasourcetype": "",
            "customfilters": "",
            "tcounty": "",
            "dateavailable": "",
            "owner": "",
            "rentalterms": ""
        });
    };
    function buildRawXmlList(jsonObj, container, id, isRootNode) {
        //var buildRawXmlList = $.proxy(this.buildRawXmlList, this);

        var cont = $('<ul/>');
        if (isRootNode) {
            cont.attr("id", id);
        }
        $.each(jsonObj, function (key, value) {
            var el = $('<li/>');

            if (jsonObj[key] !== null && typeof (jsonObj[key]) == "object") {
                el.html(key);
                el.append(buildRawXmlList(value, el, false));
            } else {
                el.html(key + " = " + value);
            }
            cont.append(el);
        });
        container.append(cont);
        $('#' + id).sapling({ multiexpand: true });
    };
    //END LISTINGMANAGER
    return {
        listingmanagerview: listingmanagerview,
        leaddetailview: leaddetailview,
        campaigndetailview: campaigndetailview,
        campaignmanagerview: campaignmanagerview,
        listingdetailview: listingdetailview
    };
});