define(["uimanager", "api", "backbone"], function (UIManager, api) {

    var selectedListings = [];
    function loadRowData(nRow, aData) {
        var checked = "";
        if (selectedListings.length > 0) {

            if ($.inArray(aData.IdListing, selectedListings) > -1) {
                checked = " checked ";
            }
        }
        $('td:eq(0)', nRow).html('<input type="checkbox" ' + checked + ' class="icheck" id="' + aData.IdListing + '" />');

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



    return Backbone.View.extend({
        el: "#mainContentView",


        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "listingmanager", data: options }));

            UIManager.formatView(this);
            $('#myListings tr').click(function () {
                $(this).toggleClass('row_selected');
            });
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
                        console.log("in getlistings");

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
                    loadRowData(nRow, aData);
                }
            });

            $("#myListings .table-header").append("<button class='btn btn-gold' style='margin:15px 0px;'><i class='icon-filter'></i> Filter Listings</button>")

            var onResize = function () { UIManager.resizeTables(myListings, [1, 2, 4]); };
            $(window).bind("resize", onResize);
            onResize();

            this.initDripEmail();
            UIManager.formatView(this);

            return this;
        },
        events: {
            "click .icheck": "toggleCheck",
            "click #btn_drip": "dripEmail"
        },
        initDripEmail: function () {
            api.getLeads({ "mode": 0 }, function (result) {
                var context = { "title": "Email", "leads": result };
                UIManager.loadModal('wizard-listing-picker', context);
            });
        },
        dripEmail: function (e) {
            var ele = e.target;
            console.log($(ele).closest(".action-nav-button"));
            console.log($(ele).closest(".action-nav-button").hasClass("btn-disabled"));
            if ($(ele).hasClass("btn-disabled")) return;
            //why it doesnt check the class I am not sure
            //i can check the array of selected idlistings 
            var modal = null;
            modal = UIManager.getModal(
                        "wizard-listing-picker",
                        { "idlistings": selectedListings.join(",") },
                        function (formData, modalComplete) {
                            api.emailLeads(formData, function (result) {
                                modalComplete(result);
                            });
                        });

            //modal.modal("show");
            modal.wizzard.show();
        },
        toggleCheck: function (e) {

            var eleCheck = e.target;
            var id = eleCheck.id;
            var selCount = parseInt($(".sel-counter").html());
            if (eleCheck.checked) {
                //increment the counters - more than one button may be there so 
                //using class 
                $(".sel-counter").html(selCount + 1);
                selectedListings[selectedListings.length] = id;
                if (selCount == 1) {
                    $(".action-nav-button").removeClass("btn-disabled");
                }
            } else {
                $(".sel-counter").html(selCount - 1);
                selectedListings = $.grep(selectedListings, function (value) {
                    return value != id;
                });
                if (selCount == 1) {
                    $(".action-nav-button").addClass("btn-disabled");

                }
            }
            //trying to see if we can get to the data table settings to mofidy the data
            // var myTable = $("#myLeads table").dataTable();

            //console.log($(myTable).DataTable.settings[0].aoData);

            //            $.each($(myTable).DataTable.settings[0].aoData, function (ind, data) {
            //                if (data._aData.IdListing == id) {
            //                    data._aData.checked = eleCheck.checked;
            //                    return;
            //                }

            // });


        }
    });


});