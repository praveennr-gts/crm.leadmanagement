define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            if (typeof (options.isMobile) == "undefined") {
                options.isMobile = false;
            }
            this.$el.html(UIManager.getTemplate({ template: "listingmanager", data: options }));

            UIManager.formatView(this);
                    
            var myListings = $("#myListings table").dataTable({
                "bJQueryUI": false,
                "bAutoWidth": false,
                "bLengthChange": false,
                "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "sEmptyTable": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>"
                },
                "sPaginationType": "full_numbers",
                "sDom": "<\"table-header\">t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "fnServerData": function (sSource, aoData, fnCallback) {
                    api.getListings(function (result) {
                        fnCallback({ "aaData": result });
                    });
                },
                "aoColumns": [
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "IdListing", "sWidth": "150px" },
                    { "mData": "PropertyThumbnail", "sWidth": "84px" },
                    { "mData": "Address" },
                    { "mData": "AddrZip", "sWidth": "100px" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [0, 2, 4] },
                    { "bSortable": false, "aTargets": [0, 2, 3] },
                    { "sClass": "center", "aTargets": [2] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    $('td:eq(0)', nRow).html('<input type="checkbox" class="icheck" id="' + aData.IdListing + '">');
                    if ($('td', nRow).length == 2) {
                        $('td:eq(1)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank">' + aData.Address + '</a>');
                    } else {
                        if (aData.PropertyThumbnail == "") {
                            $('td:eq(2)', nRow).html('<div class="no-image"><i class="icon-picture icon-4x"></i></div>');
                        } else {
                            $('td:eq(2)', nRow).html('<img src="' + aData.PropertyThumbnail + '" class="thumb">');
                        }
                        $('td:eq(3)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank">' + aData.Address + '</a>');
                        $('td:eq(4)', nRow).html(aData.AddrZip);
                    }
                }
            });

            $("#myListings .table-header").append("<button class='btn btn-gold' style='margin:15px 0px;'><i class='icon-filter'></i> Filter Listings</button>")

            var onResize = function () { UIManager.resizeTables(myListings, [1, 2, 4]); };
            $(window).bind("resize", onResize);
            onResize();

            return this;
        }
    });

});