(function ($) {
    $.searchListings = function (element, options) {

        var plugin = this;
        var $element = $(element);
        var defaults = {
            submitText: "Submit",
            multiselect: false,
            maxheight: 560,
            renderSelectText: "ADD LISTING",
            renderSelectedText: "ADDED",
            listingSelectCallback: function (listings) { },
            validateListingRenderStatusCallback: function (listing) { return false; }
        };

        var sourcelistings = [];

        plugin.settings = {};
        plugin.init = function () {

            plugin.settings = $.extend({}, defaults, options);

            var buttonSubmit = plugin.settings.multiselect ? '<button type="button" class="btn btn-blue btn-submit-listings js-submit-listings">' + plugin.settings.submitText + '</button>' : '';

            var html = '<div class="search-form js-search-form" style="display: block;">' +
                '<div>' +
                    '<input type="text" name="keyword" id="keyword" placeholder="Search by address or MLS Id">' +
            /*'<div class="uniform-wrapper"><select class="uniform" name="searchin"  id="searchin">' +
            '<option value="address">Address</option>' +
            '<option value="idmls">MLS Id</option>' +
            '</select></div>' +*/
                    '<button type="button" class="btn btn-blue js-search-listing">Search</button>' +
                '</div>' +
                '<ul class="js-listing-results listing-results" style="display: block;max-height: ' + plugin.settings.maxheight + 'px;"></ul>' +
                buttonSubmit +
             '</div>';

            $element.append(html);
            //$element.find(".uniform").uniform();
            $element.find(".js-listing-results").hide();
            $element.find(".js-submit-listings").hide();

            $element.on("click", ".js-submit-listings", function (e) {
                var selectedListings = plugin.getSelectedListings();
                if (typeof plugin.settings.listingSelectCallback == "function" && plugin.settings.multiselect) {
                    plugin.settings.listingSelectCallback.call(this, selectedListings);
                    plugin.clearSearch();
                }
            });
            $element.on("click", ".js-btn-add", function (e) {
                $(this).text(plugin.settings.renderSelectedText);
                $element.find(".js-submit-listings").removeClass("disabled");
                var ele = $(this).closest(".js-select-listing");
                ele.addClass("active").addClass("disabled");
                if (typeof plugin.settings.listingSelectCallback == "function" && !plugin.settings.multiselect) {
                    plugin.settings.listingSelectCallback.call(this, plugin.getSelectedListings());
                }
            });
            $element.on("click", ".js-search-listing", function () {
                var value = $element.find("[name='keyword']").val();
                sourcelistings = [];

                require(["api"], function (api) {
                    var params = { keyword: value };
                    var callback = function (data) {
                        console.log(data);
                        var listingsHtml = '';

                        if (data.Status && data.listings.length > 0) {
                            $.each(data.listings, function (ind, ele) {
                                var disabled = false;
                                if (typeof plugin.settings.validateListingRenderStatusCallback == "function") {
                                    disabled = plugin.settings.validateListingRenderStatusCallback.call(this, ele);
                                    if (typeof disabled !== "boolean") {
                                        disabled = false;
                                    }
                                }

                                sourcelistings.push(ele);
                                var renderClass = disabled ? "js-select-listing select-listing clearfix active disabled" : "js-select-listing select-listing clearfix";
                                var renderLabelText = disabled ? plugin.settings.renderSelectedText : plugin.settings.renderSelectText;

                                listingsHtml += '<li data-id="' + ele.IdListing + '" data-ind="' + ind + '" class="' + renderClass + '">' +
                                                '<img class="thumb" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=120&H=86&Option=P&ImageUrl=' + ele.PropertyThumbnail + '" ></img>' +
                                                '<div class="listing-details">' +
                                                    '<div>' + ele.AddressDisplay + '</div>' +
                                                    '<div>Price: ' + ele.Price + '</div>' +
                                                '</div>' +
                                                '<div class="btn-wrapper"><span class="label label-green js-btn-add">' + renderLabelText + '</span></div>' +
                                            '</li>';

                            });
                            $element.find('.js-listing-results').empty().show().html(listingsHtml);
                            $element.find(".js-submit-listings").show();
                            $element.find(".js-submit-listings").addClass("disabled");
                        } else {
                            sourcelistings = [];
                            $element.find('.js-listing-results').empty().show().html('<p>No results</p>');
                        }
                    };
                    //The logic is to try to match an exact mls search if listing is not found it will try to call address search...
                    api.getListingByMLSId({ idmls: params["keyword"], pipeline: 1 }, function (response) {
                        if (response.Status && response.Data.listing) {
                            callback({ Status: response.Status, listings: [response.Data.listing] });
                        } else {
                            api.getListings({ keyword: params["keyword"] }, function (responseListings) {
                                if (responseListings.Status) {
                                    callback({ Status: responseListings.Status, listings: responseListings.Data.listings });
                                } else {
                                    callback({ Status: false, listings: null });
                                }
                            });
                        }
                    });
                });

            });

        };
        plugin.getSelectedListings = function () {
            var selectedListings = [];
            $.each($element.find(".js-listing-results > li.active"), function (i, ele) {
                var ind = $(ele).data("ind");
                selectedListings.push(sourcelistings[ind]);
            });
            return selectedListings;
        };
        plugin.clearSearch = function () {
            $element.find('.js-listing-results').empty().hide();
            $element.find('#keyword').val('');
            $element.find(".js-submit-listings").hide();
        };
        plugin.destroy = function () {
            $element.removeData();
        };
        plugin.init();
    };

    $.fn.searchListings = function (options) {
        return this.each(function () {
            var searchListings = $(this).data('searchListings');
            if (searchListings === undefined || searchListings === null) {
                var plugin = new $.searchListings(this, options);
                $(this).addClass("search-listings");
                $(this).data('searchListings', plugin);
            }
        });
    };

} (jQuery));