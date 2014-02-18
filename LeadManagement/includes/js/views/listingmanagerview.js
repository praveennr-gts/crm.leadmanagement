define(["uimanager", "api", "backbone"], function (UIManager, api) {

    var selectedListingIds = [];
    var leads = [];
    var listingsLookup = [];
    var templates = [{ id: "1", name: "Default"}];

    function loadRowData(nRow, aData) {
        var checked = "";

        var found = $.grep(selectedListingIds, function (e) { return e == aData.IdListing; });

        if (found.length > 0) {
            checked = " checked ";
        }

        $('td:eq(0)', nRow).html('<input type="checkbox" ' + checked + ' class="icheck" id="' + aData.IdListing + '" data-address="' + aData.Address + '"/>');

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
                        listingsLookup = result;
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
                    loadRowData(nRow, aData);
                }
            });

            $("#myListings .table-header").append("<button class='btn btn-gold' style='margin:15px 0px;'><i class='icon-filter'></i> Filter Listings</button>")

            var onResize = function () { UIManager.resizeTables(myListings, [1, 2, 4]); };
            $(window).bind("resize", onResize);
            onResize();

            this.initWizzard();
            UIManager.formatView(this);

            return this;
        },
        events: {
            "click .icheck": "toggleCheck",
            "click #btn_drip": "dripEmailWizzard",
            "click #btn_checkAll": "toggleCheckAll"
        },
        popoverHide: function (e) {
            console.log("change");
        },
        initWizzard: function () {
            var options = {};

            api.getLeads({ "mode": 0 }, function (result) {
                leads = result;
                var context = { "leads": leads, templates: templates };
                UIManager.loadWizard("wizard-listing-picker", context);
            });
        },

        dripEmailWizzard: function (e) {
            if (selectedListingIds.length == 0) return;
            console.log("resetting");

            var wizardModal = UIManager.getWizard("wizard-listing-picker"); ;

            wizardModal.on("submit", function (wizard) {
                var form = $(".wizard-modal form");
                var data = form.serializeObject();
                $.each(data, function (key, value) {
                    if (typeof (value) == "object")
                        value = value.join(",");
                });
                console.log(data.idlistings);
                var idlistings = [];
                $.each(selectedListingIds, function (ind, ele) {
                    idlistings.push(ele.id);
                });

                data = $.extend(data, { "idlistings": idlistings.join(",") });
                api.emailLeads(data, function (result) {
                    if (result.Status) {
                        wizard.submitSuccess();
                        wizard.hideButtons();
                        wizard.updateProgressBar(0);
                    } else {
                        wizard.submitFailure();
                        wizard.hideButtons();
                    }
                    UIManager.promptResult(result, "drip email");

                    wizardModal.reset();

                    //TODO: clear all input //reset form

                    wizard.hide();
                });
            });


            $.each(wizardModal.cards, function (ind, card) {

                card.on("validate", function (card) {
                    var select = card.el.find("select");
                    var label = card.el.find("label");
                    var values = select.val();
                    if (values == null) {
                        card.wizard.errorPopover($(label), "Please " + card.title);
                        return false;
                    }
                    return true;
                });
            });

            wizardModal.on("reset", function (wizard) {
                $.each(wizard.cards, function (ind, card) {
                    card.el.find("label").popover("hide");
                });

                $("#confirm").html();
                wizard.el.deserializeJSON({ idleads: "", idtemplates: "1" });
                wizard.el.find(".chzn-select").trigger("change");
                $.uniform.update();

            });

            wizardModal.cards["confirm"].on("selected", function (card) {
                var selectedLeadIds = $("select[name='idleads']").val();
                //TODO: uncomment for multiselect and coment the following after that line
                //var selectedLeads = $.grep(leads, function (lead) { return ($.inArray(lead.IdLead.toString(), selectedLeadIds) > -1); });
                var selectedLeads = $.grep(leads, function (lead) { return (lead.IdLead.toString() == selectedLeadIds); });
                console.log(selectedLeads);
                var selectedTemplateIds = $("select[name='idtemplates']").val();
                var selectedTemplates = $.grep(templates, function (template) { return ($.inArray(template.id, selectedTemplateIds) > -1); });
                console.log(selectedTemplates);
                var selectedListings = $.grep(listingsLookup, function (listing) { return ($.inArray(listing.IdListing, selectedListingIds) > -1); });
                console.log(selectedListings);

                $("#confirm").html(UIManager.getTemplate({ path: "misc/", template: "confirmselected", data: { "listings": selectedListings, "leads": selectedLeads, "templates": selectedTemplates} }));
            });


            wizardModal.show();

        },
        toggleCheckAll: function (e) {
            var eleCheck = e.target;
            selectedListingIds = [];
            if (eleCheck.checked) {
                $.each(listingsLookup, function (ind, ele) {
                    //console.log({ "id": ele.IdListing, "address": ele.Address });
                    selectedListingIds.push(ele.IdListing);
                });
                $(".sel-counter").html(selectedListingIds.length);
                $(".action-nav-button").removeClass("btn-disabled");
                $(".icheck").attr('checked', 'checked');
            }
            else {
                //reset an array
                $(".sel-counter").html(selectedListingIds.length);
                $(".action-nav-button").addClass("btn-disabled");
                $(".icheck").removeAttr('checked');
            }

        },
        toggleCheck: function (e) {
            var eleCheck = e.target;
            var address = $(e.target).data("address");
            var id = eleCheck.id;

            if (eleCheck.checked) {
                selectedListingIds.push(id);
                $(".sel-counter").html(selectedListingIds.length);
                $(".action-nav-button").removeClass("btn-disabled");
            } else {
                selectedListingIds = $.grep(selectedListingIds, function (value) {
                    return value != id;
                });
                $(".sel-counter").html(selectedListingIds.length);
                if (selectedListingIds.length == 0) {
                    $(".action-nav-button").addClass("btn-disabled");
                }
            }

        }
    });


});