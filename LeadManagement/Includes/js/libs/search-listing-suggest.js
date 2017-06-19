//questions and notes
//we can move the api call to add record lookup here...
//adding new listing - 
//user adds a new listing -  if he removes the listing from the selected list he will have to re-enter it again
//or we keep the lookup for new listings just added by user and add them to suggest?
//how do we save them all if these are all new listings multiple selected

(function ($) {
    $.searchListingSuggest = function (element, options) {

        var plugin = this;
        var $element = $(element);       
        var listingLookup = [];
        var defaults = {
            listings: [],
            allowAddNew:false
        };
        
        plugin.settings = {};
        plugin.init = function () {
            plugin.settings = $.extend({}, defaults, options);
            
            require(["api"], function (api) {
                var suggestContainer = $('<div class="row"></div>').uniqueId();
                var id = suggestContainer.attr("id");                
                
                $element.append(suggestContainer);

                var addNewButton = plugin.settings.allowAddNew ? '<div class="col-sm-3">'+
                                        '<div class="form-group">'+
                                            '<label style="padding:0 5px">New</label>'+
                                            '<button class="btn btn-blue btn-new"><i class="icon-plus"></i></button>'+
                                        '</div>'+
                                    '</div>' : "";

                var addNewFields = plugin.settings.allowAddNew ?
                    '<form><div class="row add-listing">' +
                            '<div class="col-lg-6">' +
                                '<div class="form-group">' +
                                    '<label class="err-address">Address:</label>' +
                                    '<input type="text" name="DisplayAddress"  />' +
                                '</div>' +
                            '</div>' +
                            '<div class="col-lg-6">' +
                                '<div class="form-group">' +
                                    '<label>Channel:</label>' +
                                    '<select name="Channel" class="uniform">' +
                                        '<option value="sales">Sales</option>' +
                                        '<option value="rentals">Rentals</option>' +
                                    '</select>' +
                                '</div>' +
                            '</div>' +
                            '<div class="col-lg-6">' +
                                '<div class="form-group">' +
                                    '<label>Listing Price: ($)</label>' +
                                    '<input type="text" name="ListingPrice" />' +
                                '</div>' +
                            '</div>' +
                            '<div class="col-lg-6">' +
                                '<div class="form-group">' +
                                    '<label class="err-mlsid">MLS ID:</label>' +
                                    '<input type="text" name="MLSId"  />' +
                                '</div>' +
                            '</div>' +
                     //'</div><div class="row">' +
                     '<div class="col-sm-3">'+
                                        '<div class="form-group">'+
                                            '<a href="javascript:void(0)" class="btn btn-blue btn-save">Save New Listing</a>'+
                                        '</div>'+
                     //               '</div>'+
                     '</div></form>' : "";


                var html = '<div class="col-lg-12">' +
                                '<label>Listing:</label>' +
                                '<div class="selected-listings js-selected-listings"><ul></ul></div>' +
                                '<div class="row">' +
                                    '<div class="col-lg-9">' +
                                        '<div class="form-group">' +
                                            '<input type="hidden" name="IdListing" />' +
                                            '<input type="text" class="autocomplete-listing address" value="" name="Address" allowdefault="false" placeholder="Type at least 3 letters to lookup address" /><span id="loader" />' +
                                            '<div class="suggestBox" id="suggestBox_' + id + '"></div>' + //important - jquery suggest doesn't work with class reference
                                            '<div class="empty-message"></div>' +
                                        '</div>' +
                                    '</div>' + 
                                   addNewButton + 
                                '</div>' +
                            '</div>';

                suggestContainer.append(html);

                if (plugin.settings.allowAddNew)
                    $element.append(addNewFields);

                plugin.showSelectedListings();
                $(".uniform").uniform();

                var ajaxListingsSource = function (request, response) {
                    api.getCompanyListings({ keyword: request.term, maxRecords: 10 }, function (returndata) {
                        if (returndata.Status) {
                            //remove already selected
                            var selectedIds = plugin.settings.listings.map(function (l) { return l.id; });
                            returndata.Data.listings = $.grep(returndata.Data.listings, function (listing) {
                                return $.inArray(listing.IdListing, selectedIds) < 0;
                            });

                            listingLookup = $.map(returndata.Data.listings, function (item) {
                                return {
                                    Channel: item.Channel,
                                    ListingPrice: item.PriceUnformatted,
                                    IdMLS: item.IdMLS,
                                    Thumbnail: item.PropertyThumbnail,
                                    IdListing: item.IdListing,
                                    title: item.AddressDisplay
                                };
                            });

                            response($.map(returndata.Data.listings, function (item) {

                                return {
                                    label: item.AddressDisplay,
                                    value: item.AddressDisplay,
                                    id: item.IdListing
                                };
                            }));
                        }

                    }, $element.find("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
                };
                $element.find(".autocomplete-listing").one("keydown.searchListingSuggestEvent", function () {
                    $element.find(".autocomplete-listing").autocomplete({
                        source: ajaxListingsSource,
                        minLength: 3,
                        select: function (e, ui) {
                            //$(".js-selected-listings > ul").append("<li><a href='#' class='remove js-remove' data-listingid=" + ui.item.id + "></a>" + ui.item.value + "</li>");
                            var listing = listingLookup.filter(function (l) {
                                return l.IdListing == ui.item.id;
                            })[0];
                            api.appendRecordLookup($.extend({}, listing));
                            plugin.settings.listings.push({ id: ui.item.id, value: ui.item.value });
                            plugin.showSelectedListings();
                            $(this).val("");
                            return false;
                        },
                        appendTo: "#suggestBox_" + id,
                        response: function (event, ui) {
                            // ui.content is the array that's about to be sent to the response callback.
                            if (ui.content.length === 0) {
                                $element.find(".empty-message").text("No listings found");
                            } else {
                                $element.find(".empty-message").empty();
                            }
                        }
                    });

                    $element.find(".autocomplete-listing").one("autocompletesearch", function () {
                        $element.find(".autocomplete-listing").autocomplete("option", "source", ajaxListingsSource);
                    });

                });             

                $element.on("click.searchListingSuggestEvent", ".btn-save", function (e) {
                    console.log("here")
                    var form = $element.find("form");
                    var formData = form.serializeObject();
                    var isValid = true;
                    if (!formData["DisplayAddress"] && formData["DisplayAddress"] == "") {
                        $element.find(".err-address").validationEngine('showPrompt', 'Please add listing address.', 'load');
                        isValid = false;
                    }
                    if (!formData["MLSId"] && formData["MLSId"] == "") {
                        $element.find(".err-mlsid").validationEngine('showPrompt', 'Please add IdMLS of the listing.', 'load');
                        isValid = false;
                    }
                    api.getUserDetail(function (user) {
                        //build propert listing id
                        var parts = [];
                        parts.push(user.IdWebsite);
                        parts.push("l");
                        parts.push("manual");
                        if (formData["MLSId"] && formData["MLSId"] != "")
                            parts.push(formData["MLSId"]);
                        parts.push((new Date()).valueOf());
                        formData["IdListing"] = parts.join("-");
                        if (isValid) {

                            //we need to add to listings and call the appendrecord...
                            api.appendRecordLookup($.extend({}, formData, {"thumbnail":"", "title": formData["DisplayAddress"] }));
                            plugin.settings.listings.push({ id: formData["IdListing"], value: formData["DisplayAddress"] });
                            plugin.showSelectedListings();
                        }
                    });
                    
                });
                

            });
           
            //the only unique id we need apart from the plugin container itself is for suggest box
            //jquery .uniqueId() and .removeUniqueId() methods 
            //https://api.jqueryui.com/uniqueId/

          
            $element.on("click.searchListingSuggestEvent", ".js-remove", function (e) {
                console.log($(e.currentTarget).data("listingid"));
                plugin.settings.listings = $.grep(plugin.settings.listings, function (ele) {
                    return ele.id != $(e.currentTarget).data("listingid");
                });
                plugin.showSelectedListings();
            });
            $element.on("click.searchListingSuggestEvent", ".btn-new", function (e) {
               
                    if ($(this).find("i").hasClass("icon-plus")) {
                        $element.find(".address").val("");

                        $element.find("select[name=Channel]").removeAttr('disabled');
                        $element.find("input[name=IdListing]").removeAttr('disabled');
                        $element.find("input[name=DisplayAddress]").removeAttr('disabled');
                        $element.find("input[name=ListingPrice]").removeAttr('disabled');
                        $element.find("input[name=MLSId]").removeAttr('disabled');

                        $element.find("select[name=Channel]").val("Sales");
                        $.uniform.update();
                        $element.find("input[name=IdListing]").val("");
                        $element.find("input[name=DisplayAddress]").val("");
                        $element.find("input[name=ListingPrice]").val("");
                        $element.find("input[name=MLSId]").val("");
                        $element.find("input[name=PropertyThumbnail]").val("");
                        $element.find(".search-listing").find(".form-group").empty().end().hide();
                        $element.find(".add-listing").show();
                        $(this).find("i").removeClass("icon-plus").addClass("icon-minus");
                    } else {
                        $element.find(".add-listing").find("input").val("").end().hide();
                        $element.find(".add-listing").find("select[name=Channel]").attr('disabled', 'disabled');
                        $element.find("input[name=IdListing]").attr('disabled', 'disabled');
                        $element.find("input[name=DisplayAddress]").attr('disabled', 'disabled');
                        $element.find("input[name=ListingPrice]").attr('disabled', 'disabled');
                        $element.find("input[name=MLSId]").attr('disabled', 'disabled');
                        $(this).find("i").removeClass("icon-minus").addClass("icon-plus");
                    }

                });
          
        };

        plugin.listings = function (listings) {
            plugin.settings.listings = $.extend(true, [], listings);
            plugin.showSelectedListings();
        };

        plugin.getSelectedListingIds = function () {
            return plugin.settings.listings.map(function (l) { return l.id }).join(',');
        };
       
        //show selected listings can be made internal function
        plugin.showSelectedListings = function () {
            var html = "";
            plugin.settings.listings.forEach(function (ele) {
                html += '<li><a class="remove js-remove" data-listingid="' + ele.id + '"></a>' + ele.value + '</li>';
            });
            $element.find(".js-selected-listings > ul").html(html);           
            $element.find("input[name=IdListing]").val(plugin.settings.listings.map(function (l) { return l.id }).join(','));
        };
      
        plugin.destroy = function () {
            $element.removeData();
            $element.off(".searchListingSuggestEvent");
            $element.html("");
        };
        plugin.init();
    };

    $.fn.searchListingSuggest = function (options) {
        return this.each(function () {
            
            var searchListingSuggest = $(this).data('searchListingSuggest');

            if (searchListingSuggest === undefined || searchListingSuggest === null) {
                var plugin = new $.searchListingSuggest(this, options);
                $(this).addClass("search-listing-suggest");
                $(this).data('searchListingSuggest', plugin);
            }
        });
    };

}(jQuery));