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
                var rawdata = rawData["ArrayOfResidentialSaleListingDetail"] || rawData["ArrayOfResidentialRentalListingDetail"];
                buildRawXmlList(rawdata, $("#listingDetailsCrest").find(".box-content"), "list", true);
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
    listingdetailview.getListingSeller = function () {
        var rawData = api.getViewCache("rawData");
        try {
            if (rawData["ArrayOfSeller"]["Seller"]) {
                $("#listingSellerData").show();
                var sellers = [];
                $.each(rawData["ArrayOfSeller"]["Seller"], function (ind, ele) {
                    var arrParts = [];
                    var sellerType = ele["SellerType"];
                    if (sellerType == "Person") {
                        arrParts.push(ele["SellerName"]["FirstName"] + " " + ele["SellerName"]["LastName"]);
                    } else {
                        arrParts.push(ele["BusinessEntityName"]);
                    }
                    arrParts.push(ele["PhoneNumber"]);
                    arrParts.push(ele["Email"]);
                    arrParts = arrParts.filter(function (ele) {
                        return ele != "" && ele != null && typeof (ele) != "undefined";
                    });
                    if (arrParts.length > 0) {
                        sellers.push({ seller: arrParts });
                    }
                });
                return sellers;

            }
        } catch (ex) {
            //console.log(ex);

        }
        return null;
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
            "dateavailablefrom": "",
            "dateavailableto": "",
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