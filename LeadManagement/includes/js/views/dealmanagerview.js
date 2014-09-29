define(["uimanager", "api", "mobile", "config", "modals/deal-manager", "backbone"], function (UIManager, api, mobile, config, dealManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click .commission": "navigateToDetail",
            "click #btnAdd": "addDeal"
        },

        renderBrowser: function (options) {
            var startDate = getTodayDate("yyyy-mm-dd");

            this.$el.html(UIManager.getTemplate({ template: "dealmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myDeals table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getDeals({}, function (result) {
                        api.setViewCache("dealsLookup", result);
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "LeadName" },
                    { "data": "DisplayAddress" },
                    { "data": "DealSide", "width": "80px" },
                    { "data": null, "width": "150px" },
                    { "data": "DateCreated" },
                    { "data": "ContractPrice" },
                    { "data": "IdDeal", "width": "70px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [6] },
                    { "className": "center", "targets": [6] }
                ],
                "rowCallback": function (nRow, aData) {
                    var agents = [];
                    if (aData.NameAgentList !== "") agents.push(aData.NameAgentList);
                    if (aData.NameAgentBuy !== "") agents.push(aData.NameAgentBuy);
                    if (agents.length == 0) agents = "";
                    else agents = agents.join(", ");
                    $('td:eq(3)', nRow).html(agents);
                    $('td:eq(5)', nRow).html(formatMoney(aData.ContractPrice, 0, "", ",", "$")); //format with no decimal digits
                    var actionhtml = "<button class='tip btn btn-blue commission' title='Edit' data-id='" + aData.IdDeal + "'><i class='icon-edit'></i></button>";
                    $('td:eq(6)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myDeals .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');


            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(1).search(this.value).draw();
            });

            $("body").on("focusin", ".formatMoney", function () {
                $(this).val($(this).val().replace(/\D/g, ''));
            });
            $("body").on("focusout", ".formatMoney", function () {
                $(this).val(formatMoney($(this).val(), 0, ""));
            });

            //Add Deal Modal UI
            $("body").on("click", ".btn-search", function () {
                var value = $(".address").val();

                if (value) {

                    api.getListings({ keyword: value }, function (listings) {
                        if (listings.length == 0) $(".search-listing").find(".form-group").html("<p>No matching listings found.</p>").end().show();
                        else {
                            var listingdata = "";
                            $.each(listings, function (ind, listing) {
                                listingdata += ("<li class='listing' data-idlisting='" + listing.IdListing + "' data-mlsid='" + listing.IdMLS + "' data-listingprice='" + listing.PriceUnformatted + "'  data-thumb='" + listing.PropertyThumbnail + "' ><a>" + listing.AddressDisplay + "</a></li>");
                            });
                            if (listingdata.length > 0) {
                                $(".add-listing").find("input").val("").end().hide();
                                $(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                            }
                        }
                    });
                }
            });

            $("body").on("click", ".listing", function () {
                $(".address").val($(this).text());
                $(".search-listing").find(".form-group").empty().end().hide();

                $("input[name=IdListing]").val($(this).data("idlisting"));
                $("input[name=DisplayAddress]").val($(this).text());
                $("input[name=PropertyThumbnail]").val($(this).data("thumb"));
                $("input[name=ListingPrice]").val($(this).data("listingprice"));
                $("input[name=MLSId]").val($(this).data("mlsid"));
            });

            $("body").on("click", ".btn-new", function () {
                $(".address").val("");
                $("input[name=IdListing]").val("");
                $("input[name=PropertyThumbnail]").val("");
                $("input[name=DisplayAddress]").val("");
                $("input[name=ListingPrice]").val("");
                $("input[name=MLSId]").val("");
                $(".search-listing").find(".form-group").empty().end().hide();
                $(".add-listing").show();
            });
            //End of Add Deal Modal UI
        },

        renderMobile: function (options) {
            var startDate = getTodayDate("yyyy-mm-dd");

            this.$el.html(UIManager.getTemplate({ template: "dealmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myDeals table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getDeals({}, function (result) {
                        api.setViewCache("dealsLookup", result);
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "LeadName" },
                    { "data": "DisplayAddress" },
                    { "data": "IdDeal", "width": "80px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2] }
                ],
                "rowCallback": function (nRow, aData) {
                    var actionhtml = "<button class='tip btn btn-blue commission' title='Edit' data-id='" + aData.IdDeal + "'><i class='icon-edit'></i></button>";
                    $('td:eq(2)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myDeals .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(1).search(this.value).draw();
            });

            $("body").on("focusin", ".formatMoney", function () {
                $(this).val($(this).val().replace(/\D/g, ''));
            });
            $("body").on("focusout", ".formatMoney", function () {
                $(this).val(formatMoney($(this).val(), 0, ""));
            });

            //Add Deal Modal UI
            $("body").on("click", ".btn-search", function () {
                var value = $(".address").val();

                if (value) {

                    api.getListings({ keyword: value }, function (listings) {
                        if (listings.length == 0) $(".search-listing").find(".form-group").html("<p>No matching listings found.</p>").end().show();
                        else {
                            var listingdata = "";
                            $.each(listings, function (ind, listing) {
                                listingdata += ("<li class='listing' data-idlisting='" + listing.IdListing + "' data-mlsid='" + listing.IdMLS + "' data-listingprice='" + listing.PriceUnformatted + "'  data-thumb='" + listing.PropertyThumbnail + "' ><a>" + listing.AddressDisplay + "</a></li>");
                            });
                            if (listingdata.length > 0) {
                                $(".add-listing").find("input").val("").end().hide();
                                $(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                            }
                        }
                    });
                }
            });

            $("body").on("click", ".listing", function () {
                $(".address").val($(this).text());
                $(".search-listing").find(".form-group").empty().end().hide();

                $("input[name=IdListing]").val($(this).data("idlisting"));
                $("input[name=DisplayAddress]").val($(this).text());
                $("input[name=PropertyThumbnail]").val($(this).data("thumb"));
                $("input[name=ListingPrice]").val($(this).data("listingprice"));
                $("input[name=MLSId]").val($(this).data("mlsid"));
            });

            $("body").on("click", ".btn-new", function () {
                $(".address").val("");
                $("input[name=IdListing]").val("");
                $("input[name=PropertyThumbnail]").val("");
                $("input[name=DisplayAddress]").val("");
                $("input[name=ListingPrice]").val("");
                $("input[name=MLSId]").val("");
                $(".search-listing").find(".form-group").empty().end().hide();
                $(".add-listing").show();
            });
            //End of Add Deal Modal UI
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("DealDetail", { id: id });
        },

        addDeal: function () {
            dealManager.addDeal();
        }


    });
});