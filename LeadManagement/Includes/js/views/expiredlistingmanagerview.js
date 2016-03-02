define(["uimanager", "addonmanager", "mustache", "api", "backbone"], function (UIManager, AddonManager, Mustache, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;

            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                me.render(options);
            });

        },

        render: function (options) {
            ///TODO: Brian this is easy test in browswer for select settings - remove after done
            //config.isMobile = false;
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }

            return this;
        },

        events: {
            "click .btn-listing-detail": "navigateToDetail",
            "click .listingDetail": "navigateToDetail",
            "click #btn_search": "showSearchedListings"
        },

        showSearchedListings: function () {
            $("#myListings table").DataTable().ajax.reload();
        },

        renderBrowser: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "expiredlistingmanager", data: options }));

            //UIManager.formatView(this);


            var loadRowData = $.proxy(this.loadRowData, this);
            var loadCallback = $.proxy(function (result, callback) {
                callback({ "data": result });
            }, this);

            var myListings = $("#myListings table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> Please type listing address and click search...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    var address = $("#addressDisplay").val();
                    
                    var top = $("#myListings .table-header").outerHeight();
                    var height = $("#myListings table").outerHeight();
                    $("<div class='overlay'><i class='icon-spinner icon-spin'></i></div>").css({ height: height, top: top }).appendTo($("#myListings table"));

                    api.getExpiredListings({ addressDisplay: address }, function (response) {
                        if (response.Status) {
                            var result = response.Data.listings;
                            loadCallback(result, callback);
                            $("#myListings").find(".overlay").remove();
                        }

                    });
                },
                "columns": [
                    { "data": "PropertyThumbnail", "width": "100px" },
                    { "data": "AddrDisplay" },
                    { "data": "Price", "width": "150px" },
                    { "data": "Bedroom", "width": "70px" },
                    { "data": "BathsFull", "width": "80px" },
                    { "data": null, "width": "70px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1, 5] },
                    { "className": "center", "targets": [5] }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData, options.isMobile);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myListings .table-header").addClass("clearfix").append("<div><label>Address Search:</label><input type='text' id='addressDisplay'/></div><div><button class='btn btn-gold' id='btn_search'><i class='icon-filter'></i> Search</button></div>");

            var onResize = function () { UIManager.resizeTables(myListings, [2, 3, 4]); };
            $(window).bind("resize", onResize);

            UIManager.formatView(this);
        },

        renderMobile: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "expiredlistingmanager", data: options }));

            //UIManager.formatView(this);
            $('#myListings tr').click(function () {
                $(this).toggleClass('row_selected');
            });

            var loadRowData = $.proxy(this.loadRowData, this);
            var loadCallback = $.proxy(function (result, callback) {
                api.setViewCache("listingsLookup", result);
                this.clearListingSelections();
                callback({ "data": result });
            }, this);


            var myListings = $("#myListings table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span>Please type listing address and click search...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getExpiredListings(filters, function (response) {
                        if (response.Status) {
                            var result = response.Data.listings;
                            loadCallback(result, callback);
                        }
                    });
                },
                "columns": [
                    { "data": "AddrDisplay" },
                    { "data": null, "width": "70px" }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData, options.isMobile);
                }
            });
            $("#myListings .table-header").addClass("clearfix");

            //this.initTools();
            UIManager.formatView(this);
        },

        loadRowData: function (nRow, aData, isMobile) {
            if (isMobile) {
                $(nRow).addClass("checkRow");
                $('td:eq(1)', nRow).html(aData.AddrDisplay);
                var actionhtml = "<button class='tip btn btn-blue btn-listing-detail' title='Details' data-id='" + aData.IdListing + "'><i class='icon-book'></i></button>";
                $('td:eq(2)', nRow).html(actionhtml);
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            } else {

                if ($('td', nRow).length == 2) {
                    $('td:eq(1)', nRow).html(aData.AddrDisplay);
                }
                else {

                    if (aData.PropertyThumbnail === "") {
                        $('td:eq(0)', nRow).html('<div class="no-image"><i class="icon-picture icon-4x"></i></div>');
                    } else {
                        $('td:eq(0)', nRow).html('<img src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=160&H=120&ImageUrl=' + aData.PropertyThumbnail + '" class="thumb">');
                    }
                    $('td:eq(1)', nRow).html(aData.AddrDisplay + '<span class="label label-warning" style="margin-left:10px">Expired</span>');
                    $('td:eq(2)', nRow).html(aData.Price);
                    $('td:eq(3)', nRow).html(aData.Bedroom);
                    $('td:eq(4)', nRow).html(aData.BathsFull);
                    var detailUrl = "/ListingDetail/" + aData.IdListing + "-expired" + "?referer=" + location.pathname.replace('/', '');

                    var actionhtml = "<a href='" + detailUrl + "' class='tip btn btn-blue btn-listing-detail' title='Details' data-id='" + aData.IdListing + "'><i class='icon-book'></i></a>";
                    $('td:eq(5)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                }

            }
        },


        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest(".btn-listing-detail").data("id");
            UIManager.navigateTo("ListingDetail", { id: id + "-expired", referer: location.pathname.replace('/', '') });
        }
    });


});