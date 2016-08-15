define(["uimanager", "addonmanager", "mustache", "api", "modals/drip-email-new", "backbone"], function (UIManager, AddonManager, Mustache, api, dripEmail) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;

            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("selectedListingIds", []);
                api.setViewCache("leads", null);
                api.setViewCache("listingsLookup", []);
                me.wizardDripEmail = null;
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
            "click #btn_add": "addNewListing",
            "click .icheck": "toggleCheck",
            "click .checkRow": "toggleCheckRow",
            "click #btn_drip": "dripEmailWizard",
            "click #btn_checkAll": "toggleCheckAll",
            "click .btn-listing-detail,.btn-listing-marketing": "navigateToDetail"
        },


        renderBrowser: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "pocketlistingmanager", data: options }));
            UIManager.formatView(this);

            $('#myListings tr').click(function () {
                $(this).toggleClass('row_selected');
            });

            var loadRowData = $.proxy(this.loadRowData, this);
            var loadCallback = $.proxy(function (result, callback) {
                this.clearListingSelections();
                api.setViewCache("listingsLookup", result);
                callback({ "data": result });
            }, this);

            var myListings = $("#myListings table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "initComplete": function (settings) {
                    api.getViewCache("addon").enableMarketingButton();
                },
                "ajax": function (data, callback) {
                    api.getPocketListings({}, function (response) {
                        if (response.Status) {
                            var result = response.Data.listings;
                            loadCallback(result, callback);
                        }
                    });
                },
                "columns": [
                    { "data": null, "width": "40px" },
                    { "data": "PropertyThumbnail", "width": "84px" },
                    { "data": "AddrCity" },
                    { "data": null, "width": "230px" },
                    { "data": "DecodePropertyType", "width": "150px" },
                    { "data": "Price", "width": "150px" },
                    { "data": "Bedroom", "width": "70px" },
                    { "data": "BathsFull", "width": "80px" },
                    { "data": "Category", "width": "100px" },
                    { "data": null, "width": "100px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1, 2, 8,9] },
                    { "className": "center", "targets": [8, 9] }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData, options.isMobile);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myListings .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>').addClass("clearfix");

            UIManager.formatView(this);
            $("#tableFilter").on('keyup', 'input', function () {
                myListings.column(2).search(this.value).draw();
            });

        },

        renderMobile: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "pocketlistingmanager", data: options }));
            UIManager.formatView(this);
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
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "initComplete": function (settings) {

                },
                "dom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getPocketListings({}, function (response) {
                        if (response.Status) {
                            var result = response.Data.listings;
                            loadCallback(result, callback);
                        }

                    });
                },
                "columns": [
                    { "data": null, "width": "40px" },
                    { "data": "AddressDisplay" },
                    { "data": "Category" },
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
            var allowUpdate = (aData["AllowUpdate"] == 'Y');
            var checked = "";
            var idPocketListing = aData.IdListing + "-pocket";
            var match = $.grep(api.getViewCache("selectedListingIds"), function (e) { return e == aData.IdListing; });
            if (match.length > 0) {
                checked = " checked ";
            }

            $('td:eq(0)', nRow).html('<input type="checkbox" ' + checked + ' class="icheck" id="' + aData.IdListing + '" data-address="' + aData.AddressDisplay + '"/>');
            var contactInfo = [];
            var actionhtml = "";
            if (isMobile) {
                $(nRow).addClass("checkRow");

                contactInfo.push(aData.ContactName);
                contactInfo.push(aData.ContactEmail);
                contactInfo.push(aData.ContactPhone);
                $('td:eq(2)', nRow).html(contactInfo.join());
                //TODO: ask Brian should we disable the details button if allowUpdate = false?
                actionhtml = "<button class='tip btn btn-blue btn-listing-detail' title='Details' data-id='" + aData.IdListing + "'><i class='icon-book'></i></button>";
                $('td:eq(3)', nRow).html(actionhtml);
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            } else {

                if ($('td', nRow).length == 2) {
                    $('td:eq(1)', nRow).html('<a style="text-decoration:underline" class="text-info" href="' + aData.SeoURL + '" >' + aData.AddressDisplay + '</a>');
                }
                else {

                    if (aData.PropertyThumbnail === "") {
                        $('td:eq(1)', nRow).html('<div class="no-image"><i class="icon-picture icon-4x"></i></div>');
                    } else {
                        $('td:eq(1)', nRow).html("<img  src='" + aData.PropertyThumbnail + "' class='thumb'>");
                    }
                    //$('td:eq(2)', nRow).html('<a style="text-decoration:underline" class="text-info btn-listing-detail" data-id="' + aData.IdListing + '" href="javascript:void(0);">' + aData.AddressDisplay + '</a>');

                    contactInfo.push(aData.ContactName);
                    contactInfo.push(aData.ContactEmail);
                    contactInfo.push(aData.ContactPhone); //should we format?

                    contactInfo = contactInfo.filter(function (c) {
                        return c !== null && c !== '' && typeof (c) !== "undefined";
                    });
                    $('td:eq(3)', nRow).html(contactInfo.join(", ") || "N/A");
                    $('td:eq(4)', nRow).html(aData.DecodePropertyType);
                    $('td:eq(5)', nRow).html(aData.Price);
                    $('td:eq(6)', nRow).html(aData.Bedroom);
                    $('td:eq(7)', nRow).html(aData.BathsFull);

                    var detailUrl = "/ListingDetail/" + aData.IdListing + "-pocket" + "?referer=" + location.pathname.replace('/', '');
                    //TODO: ask Brian should we disable the details button if allowUpdate = false? and use Details instead of Edit tip?
                    var title = allowUpdate ? "Edit" : "Details";
                    var icon = allowUpdate ? "icon-edit" : "icon-book";

                    actionhtml = "<a href='" + detailUrl + "' class='tip btn btn-blue btn-listing-marketing' title='Marketing' data-id='" + idPocketListing + "'><i class='icon-bullhorn'></i></a> ";
                    actionhtml += " <button class='tip btn btn-gold btn-listing-detail' title='" + title + "' data-id='" + aData.IdListing + "'><i class='" + icon + "'></i></button>";

                    $('td:eq(9)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                }

            }
        },
        dripEmailWizard: function () {
            if (api.getViewCache("selectedListingIds").length === 0) return;

            var listingsLookup = api.getViewCache("listingsLookup");
            var selectedListingIds = api.getViewCache("selectedListingIds");
            var selectedListings = $.grep(listingsLookup, function (listing) { return ($.inArray(listing.IdListing, selectedListingIds) > -1); });

            var defaults = {
                selectedListings: selectedListings,
                listingType: "PocketListing",
                type: EmailTemplateTypeEnum.LISTINGS
            };
            //we will add more options maybe cards configuration title and so on 
            if (!this.wizardDripEmail) this.wizardDripEmail = new dripEmail(defaults);
            //do we need to pass callback?
            this.wizardDripEmail.showWizard({ selectedListings: selectedListings }, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        },
        clearListingSelections: function () {
            $(".icheck").prop('checked', false);
            $(".icheck").iCheck('update');
            api.setViewCache("selectedListingIds", []);
            this.updateCount();
        },
        toggleCheckAll: function (e) {
            var eleCheck = e.currentTarget;
            api.setViewCache("selectedListingIds", []);
            if (eleCheck.checked) {
                $.each(api.getViewCache("listingsLookup"), function (ind, ele) {
                    api.getViewCache("selectedListingIds").push(ele.IdListing);
                });
                $("#myListings .icheck").prop('checked', true);
            }
            else
                $("#myListings .icheck").prop('checked', false);

            $("#myListings .icheck").iCheck('update');
            this.updateCount();
        },

        toggleCheck: function (e) {
            var eleCheck = e.currentTarget;
            var id = eleCheck.id;

            eleCheck.checked ? api.getViewCache("selectedListingIds").push(id) :
                api.setViewCache("selectedListingIds", $.grep(api.getViewCache("selectedListingIds"), function (value) {
                    return value != id;
                }));
            this.updateCount();
            e.stopPropagation();
        },

        toggleCheckRow: function (e) {
            var nRow = $(e.currentTarget).closest("tr")[0];
            var eleCheck = $(nRow).find(".icheck");
            eleCheck.trigger("click");
        },

        updateCount: function () {
            $(".sel-counter").html(api.getViewCache("selectedListingIds").length);
            if (api.getViewCache("selectedListingIds").length > 0) {
                $(".action-nav-button").removeClass("btn-disabled");
                $(".sel-counter").removeClass("label-default").addClass("label-success");
            } else {
                $(".action-nav-button").addClass("btn-disabled");
                $(".sel-counter").addClass("label-default").removeClass("label-success");
            }
        },

        navigateToDetail: function (e) {
            var id = String($(e.currentTarget).closest(".btn").data("id")); //really??? it returns number and brakes on indexOf - wow...
            console.log(id);
            if (id.indexOf("pocket") > -1) {
                UIManager.navigateTo("ListingDetail", { id: id, referer: location.pathname.replace('/', '') });
            } else {
                UIManager.navigateTo("PocketListingDetail", { id: id, referer: "pocketlistingmanager" });
            }
        },
        addNewListing: function () {
            UIManager.navigateTo("PocketListingDetail", { id: -1, referer: "pocketlistingmanager" });
        }
    });


});