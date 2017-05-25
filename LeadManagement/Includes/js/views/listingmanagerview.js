define(["uimanager", "addonmanager", "mustache", "api", "modals/filter-listings", "modals/drip-email-new", "modals/xcelerateconnect-manager", "backbone", "ckeditor-jquery"],
    function (UIManager, AddonManager, Mustache, api, filter, dripEmail, xcelerateConnect) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;

            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("selectedListingIds", []);
                api.setViewCache("leads", null);
                api.setViewCache("listingsLookup", []);
                api.setViewCache("filter", null);
                api.setViewCache("totalListingCount", 0);
                api.setViewCache("selectedMLSListings", []);
                api.setViewCache("agentListings", (options["id"] == "AgentListings"));
                api.setViewCache("companyListings", (options["id"] == "CompanyListings"));
                api.setViewCache("soldListings", (options["id"] == "SoldListings"));
                
                me.filter = null;
                me.wizardDripEmail = null;
                me.render(options);
            });

        },

        render: function (options) {
            ///TODO: Brian this is easy test in browswer for select settings - remove after done
            //options.isMobile = true;
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }

            if (api.getViewCache("addon").disableGenerateTemplateButton(options["id"])) {
                $("#btn_generateTemplate").parent().hide();
            }
            $("#btn_saveCampaign").hide();
            $("#btn_showAgentList").hide();
            api.getViewCache("addon").init();
            api.getViewCache("addon").loadDefaultFilter();
            this.loadLastFilter();
            return this;
        },

        events: {
            "click .icheck": "toggleCheck",
            "click .checkRow": "toggleCheckRow",
            /*"click #btn_drip": "dripEmailWizard",*/
            "click #btn_saveCampaign": "addLeadCampaign",
            "click #btn_checkAll": "toggleCheckAll",
            "click #btn_filter": "showFilterListingsWizard",
            "click .filter": "removeFilter",
            "click #btn_showAgentList": "showFilteredAgents",
            "click .btn-listing-detail": "navigateToDetail",
            "click .listingDetail": "navigateToDetail",
            "click #btn_generateTemplate": "generateTemplateHandler",
            "click #btn_xcelerate": "xcelerateConnect",
            "click #btn_clearLastSearchFilter": "removeAllFilters"
        },

        renderBrowser: function (options) {
            var adminMode = (options.UserDetail.UserType == "Broker");
            var enableXcelerateConnect = options.enableXcelerateConnect && !adminMode;

            options = $.extend({ }, options, {
                agentListings: api.getViewCache("agentListings") || api.getViewCache("soldListings"),
                companyListings: api.getViewCache("companyListings"),
                enableXcelerateConnect: enableXcelerateConnect
            });
            this.$el.html(UIManager.getTemplate({ template: "listingmanager", data: options }));
            console.log("render view completed");

            UIManager.formatView(this);
            $('#myListings tr').click(function() {
                $(this).toggleClass('row_selected');
            });

            var loadRowData = $.proxy(this.loadRowData, this);
            var loadCallback = $.proxy(function(result, callback) {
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
                "dom": "<\"table-header\">t<\"table-footer\"p>",
                "ajax": function (data, callback) {
                    var filters = $("#filters").data("filters");
                    var overlay = $("#myListings").find(".overlay");
                    var listingsCallback = function (response) {
                        if (response.Status) {
                            var result = response.Data.listings;
                            api.setViewCache("totalListingCount", response.Data.totalListingCount);
                            console.log("total count" + api.getViewCache("totalListingCount"));
                            if (overlay) overlay.remove();
                            api.setViewCache("listingsResult", result);
                            loadCallback(result, callback);
                        }
                    };


                    if (options["id"] == "AgentListings") {
                        api.getMyListings(filters, listingsCallback);
                    }
                    else if (options["id"] == "SoldListings") {
                        api.getSoldListings(filters, listingsCallback);
                    }
                    else if (options["id"] == "CompanyListings") {
                        api.getCompanyListings(filters, listingsCallback);
                    } else {
                        api.getListings(filters, listingsCallback);
                    }


                },
                "columns": [
                    { "data": null, "width": "40px" },
                    { "data": "PropertyThumbnail", "width": "84px" },
                    { "data": "IdMLS", "width": "84px" },
                    { "data": "AddressDisplay" },
                    { "data": "DecodePropertyType", "width": "150px" },
                    { "data": "Price", "width": "100px" },
                    { "data": "Bedroom", "width": "70px" },
                    { "data": "BathsFull", "width": "80px" },
                    { "data": "DateNewSource", "width": "80px" },
                    { "data": "CodeMarketStatus", "width": "80px" },
                    { "data": null, "width": "70px" }
                ],
                "columnDefs": [
                    { "type": "currency", "targets": [5] },
                    { "orderable": false, "targets": [1, 10] },
                    { "className": "center", "targets": [10] }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData, options.isMobile);
                },
                "footerCallback": function (tfoot, data, start, end, display) {
                    var totalListingCount = api.getViewCache("totalListingCount") || 0;
                    $("#lbl_count").html(totalListingCount);
                    var displayFooter = "Showing " + start + " to " + end + " of " + display.length + " matched listings.";
                    if (totalListingCount != display.length) {
                        displayFooter = "Showing " + start + " to " + end + " of " + totalListingCount + " matched listings. (Displaying up to 500)<br/><span style='font-size:0.9em'>* Narrow down filter criteria to display ALL matched listings</span>";
                    }

                    $(".dataTables_info").html(displayFooter);
                }

            });

            var filterButton = "";
           
            filterButton = "<div class='btn-group'>" +
                                    "<button class='btn btn-gold'  id='btn_filter'>" +
                                        "<i class='icon-filter'></i> Filter Listings" +
                                    "</button>" +
                                    "<button  class='btn btn-gold dropdown-toggle' data-toggle='dropdown' aria-haspopup='true' style='height:32px;'>" +
                                        "<span class='caret' ></span>" +
                                    "</button>" +
                                    "<ul class='dropdown-menu'>" +
                                        "<li><a id='btn_clearLastSearchFilter' href='#'>Clear Last Filters</a></li>" +
                                    "</ul>"+
                            "</div>";
    

            $("#myListings .table-header")
                .addClass("clearfix")
                .append(filterButton);

            $('.dropdown-toggle').dropdown();

            $("#myListings .table-header").append("<span id='filters'/>");
            $("#myListings .table-footer").prepend("<div class='dataTables_info' style='padding: 5px'></div>");


            $("#myListings table").DataTable().order([8, 'desc']).draw();
            UIManager.formatView(this);

            api.getViewCache("addon").hideActionColumn(options["id"], 10, myListings);
           
            var onResize = function () { UIManager.resizeTables(myListings, [1, 4, 5, 6, 7, 8, 9]); };
            $(window).bind("resize", onResize);

        },

        renderMobile: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "listingmanager", data: options }));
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
                "dom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    var filters = $("#filters").data("filters");
                    var overlay = $("#myListings").find(".overlay");
                    api.getListings(filters, function (response) {
                        if (response.Status) {
                            var result = response.Data.listings;
                            api.setViewCache("totalListingCount", response.Data.totalListingCount);
                            if (overlay) overlay.remove();
                            loadCallback(result, callback);
                        }
                    });
                },
                "columns": [
                    { "data": null, "width": "40px" },
                    { "data": "AddressDisplay" },
                    { "data": "IdMLS" },
                    { "data": null, "width": "70px" }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData, options.isMobile);
                }
            });

            $("#myListings .table-header").addClass("clearfix");
            //this.initTools();

            api.getViewCache("addon").hideActionColumn(options["id"], 4, myListings);
            UIManager.formatView(this);
        },

        xcelerateConnect: function () {
            //if (api.getViewCache("selectedListingIds").length === 0) return;
            xcelerateConnect.Show({ idlistings: api.getViewCache("selectedListingIds") });
        },
        loadRowData: function (nRow, aData, isMobile) {
            var checked = "";
            var marketStatus = { 1: "Available", 2: "Contract Pending", 4:"Sold", 16: "Under Contract" };
            var match = $.grep(api.getViewCache("selectedListingIds"), function (e) { return e == aData.IdListing; });
            if (match.length > 0) {
                checked = " checked ";
            }
            var addressDisplay = aData.AddressDisplay;
            if (aData.AgentDirectoryNames && aData.AgentDirectoryNames.length > 0) {
                addressDisplay += "<p><i class='icon-user'/> " + aData.AgentDirectoryNames.join(", ") + "</p>";
            }

            $('td:eq(0)', nRow).html('<input type="checkbox" ' + checked + ' class="icheck" id="' + aData.IdListing + '" data-address="' + addressDisplay + '"/>');

            if (isMobile) {
                $(nRow).addClass("checkRow");
                $('td:eq(2)', nRow).html(addressDisplay);
                var actionhtml = "<button class='tip btn btn-blue btn-listing-detail' title='Details' data-id='" + aData.IdListing + "'><i class='icon-book'></i></button>";
                $('td:eq(3)', nRow).html(actionhtml);
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            } else {
                if ($('td', nRow).length == 4) {
                    $('td:eq(1)', nRow).html(aData.IdMLS);
                    $('td:eq(2)', nRow).html(addressDisplay);
                    var actionhtml = "<button class='tip btn btn-blue btn-listing-detail' title='Details' data-id='" + aData.IdListing + "'><i class='icon-book'></i></button>";
                    $('td:eq(3)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                }
                else {
                    var detailUrl = "/ListingDetail/" + aData.IdListing + "?referer=" + location.pathname.replace('/', '');
                    if (aData.PropertyThumbnail === "") {
                        $('td:eq(1)', nRow).html('<div class="no-image"><i class="icon-picture icon-4x"></i></div>');
                    } else {
                        $('td:eq(1)', nRow).html("<a href='" + detailUrl + "' class='btn-listing-detail' title='Details' data-id='" + aData.IdListing + "'><img src='http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=160&H=120&Option=P&ImageUrl=" + encodeURIComponent(aData.PropertyThumbnail) + "' class='thumb'></a>");
                    }
                    //$('td:eq(2)', nRow).html('<a style="text-decoration:underline" class="text-info" href="' + aData.SeoURL + '" target="_blank">' + aData.AddressDisplay + '</a>');
                    $('td:eq(2)', nRow).html(aData.IdMLS);
                    $('td:eq(3)', nRow).html(addressDisplay);
                    $('td:eq(4)', nRow).html(aData.DecodePropertyType);
                    $('td:eq(5)', nRow).html(aData.Price);
                    $('td:eq(6)', nRow).html(aData.Bedroom);
                    $('td:eq(7)', nRow).html(aData.BathsFull);
                    $('td:eq(8)', nRow).html(aData.DateNewSource);
                    $('td:eq(9)', nRow).html(marketStatus[aData.CodeMarketStatus] || "");
                    
                    var actionhtml = "<a href='" + detailUrl + "' class='tip btn btn-blue btn-listing-detail' title='Details' data-id='" + aData.IdListing + "'><i class='icon-book'></i></a>";
                    $('td:eq(10)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                }

            }
        },
        generateTemplateHandler: function () {
            var generateTemplate = $.proxy(this.generateTemplate, this);
            api.getEmailTemplateListingSection(function (sections) {
                api.setViewCache("listingTemplateSections", sections);
                generateTemplate();
            });
        },

        generateTemplate: function () {

            var PipelineTypeEnum = { "ACTIVE": 1, "OFFLINE": 4 };

            /*var listingTemplateSections = [{ Key: "Listings", Value: "Listings", Type: PipelineTypeEnum.ACTIVE },

            { Key: "Open House", Value: "OpenHouse", Type: PipelineTypeEnum.ACTIVE },
            ...
            ];*/

            var listingTemplateSections = api.getViewCache("listingTemplateSections");

            var showListingTemplateSections = function (templateSection, reload, listingSectionsLookup) {

                var selected = $("[name=Template]").find("option:selected");
                sections = selected.data("sections") || "Listings";
                var selectedTemplateSections = [];

                if (sections) {
                    selectedTemplateSections = listingTemplateSections.filter(function (s) {
                        return $.inArray(s.Value, sections.split(",")) > -1;
                    });
                }
                $(".listingSection > option").hide();
                var temp = [];
                $.each(listingTemplateSections, function (i, templateS) {
                    var section = templateS.Value;
                    if ($.inArray(section, sections.split(",")) > -1) {
                        $(".listingSection option[value='" + section + "']").show();
                        temp.push(section);
                        $.uniform.update();
                    }
                });

                if (templateSection) {
                    $("#templateListings > tbody .listingSection").last().val(templateSection.val());
                    $.uniform.update();
                }

                if (reload) {
                    if (listingSectionsLookup) {
                        for (var key in listingSectionsLookup) {
                            if ($.inArray(listingSectionsLookup[key], temp) == -1) {
                                $(".listingSection[data-idlisting='" + key + "']").val(selectedTemplateSections[0].Value);
                            }
                        }
                        $(".listingSection").last().val(selectedTemplateSections[0].Value);
                    } else {
                        $(".listingSection").val(selectedTemplateSections[0].Value);
                    }
                    $.uniform.update();
                }


            };

            var getids = function () {
                var sections = {};
                var uniqueIds = [];
                $.each(listingTemplateSections, function (ind, templateSection) {
                    var ids = [];
                    var section = templateSection.Value;
                    $("#templateListings > tbody .listingSection").each(function () {
                        var listing = $(this);
                        var type = $(this).data("type");
                        var idListing = listing.data("idlisting");
                        if ($(this).val() == section) {
                            ids.push(idListing);
                            if (type != PipelineTypeEnum.OFFLINE) {
                                if (uniqueIds.indexOf(idListing) == -1)
                                    uniqueIds.push(idListing);
                            }
                        }
                        if (ids.length) sections[section] = ids.join(",");
                    });

                });
                sections["idlistings"] = uniqueIds.join("|");
                return sections;
            };

            var renderListingEle = function (listing) {
                listing["sections"] = api.getViewCache("listingTemplateSections");
                listing["DisplayTitle"] = listing.IdMLS + ": " + (listing.AddressFormatted ? listing.AddressFormatted : listing.AddrDisplay);
                var html = UIManager.getTemplate({ path: "misc/", template: "templatelisting", data: { listing: listing} });
                return html;
            };

            var lookupListings = function (mlsIds, templateSection) {
                var values = [];
                if (mlsIds.indexOf(",") > 0) {
                    values = mlsIds.split(",");
                } else
                    values.push(mlsIds);

                var type = 1;
                if (templateSection) {
                    type = templateSection.data("type");
                }

                $.each(values, function (ind, v) {

                    api.getListingByMLSId({ idmls: v, pipeline: type }, function (data) {
                        if (data.Status) {
                            var listing = data.Data.listing;
                            //TODO - QUESTION: now we allow duplicates because the same listing can end up in different sections?

                            $("#templateListings > tbody").append(renderListingEle(listing));
                            if (templateSection) {
                                showListingTemplateSections(templateSection, false);
                            } else {
                                showListingTemplateSections(null, true);
                            }
                            $(".uniform").uniform();

                        } else {
                            $("#mls").val('');
                        }
                    });


                });

            };

            api.getTemplates({ Type: EmailTemplateTypeEnum.LISTINGS }, function (response) {

                if (response.Status) {
                    var modal = UIManager.loadModal('modal-generate-template',
                        { "title": "Generate Listings Template", templates: response.Data.templates, sections: listingTemplateSections },
                        { Template: "", Name: "Active Listings - " + getTodayDate() }, function (formData, modalComplete) {
                            if (formData["Template"] == "") {
                                $("#Template").validationEngine('showPrompt', 'Please select template.', 'load');
                                return false;
                            }
                            var params = $.extend({}, getids(), formData);
                            api.generateTemplate(params, function (message) {
                                modalComplete(message);
                                if (message.Status) {
                                    setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: message.Data, referer:"templatemanager/listing_marketing" }); }, 700);
                                }
                            });
                        }, true);

                    modal.find("#templateListings > tbody").html("");

                    if (api.getViewCache("selectedListingIds").length) {
                        $.each(api.getViewCache("selectedListingIds"), function (ind, id) {
                            var listing = api.getViewCache("listingsResult").filter(function (ele) {
                                return ele["IdListing"] == id;
                            });
                            if (listing.length == 0) {
                                api.getListing({ idlisting: id }, function (data) {
                                    if (data.Status) {
                                        listing = data.Data.listing;
                                        $("#templateListings > tbody").append(renderListingEle(listing));
                                        $(".uniform").uniform();
                                        showListingTemplateSections(null, true);
                                    }
                                });
                            } else {
                                $("#templateListings > tbody").append(renderListingEle(listing[0]));
                                $(".uniform").uniform();
                                showListingTemplateSections(null, true);
                            }

                        });

                    } else {
                        showListingTemplateSections(null, true);
                    }

                    if (!modal.loaded) {
                        modal.find("[name='Template']").on("change", function () {
                            $("#Template").validationEngine('hide');
                            var selected = $(this).find("option:selected");
                            modal.find("[name='Name']").val(selected.text() + " - " + getTodayDate());
                            var associatedListingTemplateLookup = null;

                            //if we select template and listings are selected we pass lookup for the listings-template association that already was choosen
                            if (selected.data("sections") != "" && $("#templateListings > tbody .listingSection").length > 0) {
                                associatedListingTemplateLookup = {};
                                $.each($(".listingSection"), function (i, s) {
                                    if ($(s).data("idlisting")) {
                                        associatedListingTemplateLookup[$(s).data("idlisting")] = $(s).val();
                                    }
                                });
                                showListingTemplateSections(null, true, associatedListingTemplateLookup);
                            } else {
                                showListingTemplateSections(null, true, null);
                            }

                        });
                        modal.on("click", ".btn-add-listing", function () {
                            var section = $("#addNewListing .listingSection").find("option:selected");
                            lookupListings($("#mls").val(), section);
                            $('#templateListings > tfoot .listingSection').val(section);
                            $("#mls").val("");
                            $.uniform.update();
                        });
                        modal.on("keypress", "#mls", function (e) {
                            if (e.which == 13 || e.keyCode == 13) {
                                var section = $("#addNewListing .listingSection").find("option:selected");
                                lookupListings(this.value, section);
                                $('#templateListings > tfoot .listingSection').val(section);
                                $("#mls").val("");
                                $.uniform.update();
                                e.preventDefault();
                                return false;
                            }
                        });
                        modal.on("click", ".remove", function (e) {
                            var ele = $(e.currentTarget).parents("tr");
                            ele.remove();
                        });

                        modal.on("click", ".btn-preview", function () {
                            var form = modal.find("form:first").serializeObject();
                            if (form["Template"] == "") {
                                $("#Template").validationEngine('showPrompt', 'Please select template.', 'load');
                                return false;
                            }
                            var data = $.extend({}, getids(), form);

                            api.previewGeneratedTemplate(data, $(".btn-preview > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (previewResponse) {
                                console.log(previewResponse);
                                if (previewResponse.Status) {
                                    var previewWindow = window.open("", 'Previewer', "width=800, height=900, scrollbars=yes");
                                    previewWindow.document.body.innerHTML = previewResponse.Data.html;
                                }

                            });
                        });

                    }

                    modal.find(".tagsinput").html("").sortable({ forcePlaceholderSize: true }).disableSelection();
                    modal.find("#mls").val("");
                    modal.modal("show");
                }

            });
        },

        filterCallback: function (selectedFilters) {
            //console.log($.extend({}, { sourcecode: 'in filter callback 1' }, selectedFilters));
            var formDataFilters = {};
            var displayFilters = {};

            var top = $("#myListings .table-header").outerHeight();
            var height = $("#myListings table").outerHeight();
            var overlay = $("#myListings").find(".overlay");

            if (overlay.length == 0) {
                $("<div class='overlay'><i class='icon-spinner icon-spin'></i></div>").css({ height: height, top: top }).appendTo($("#myListings table"));
            }

            if (selectedFilters["location"]) {
                try {
                    selectedFilters["location"] = typeof (selectedFilters["location"]) == "string" ? JSON.parse(selectedFilters["location"]) : selectedFilters["location"];
                } catch (ex) {
                    selectedFilters["location"] = "";
                }
            }

            //console.log($.extend({}, { sourcecode: 'in filter callback 2' }, selectedFilters));

            api.saveSessionData("selectedFilters", $.extend({}, selectedFilters));
            for (var key in selectedFilters) {

                var arrKeyValues = [];
                var arrKeyNames = [];


                if (typeof selectedFilters[key] == "object") {
                    //for multiselect 
                    $.each(selectedFilters[key], function (ind, o) {
                        arrKeyValues.push(o.split("|")[0]);
                        if (key == "areas") {
                            arrKeyNames.push(o.split("|")[1].split(":")[0]);
                        } else {
                            arrKeyNames.push(o.split("|")[1]);
                        }

                    });
                    formDataFilters[key] = arrKeyValues.join(",");
                    displayFilters[key] = arrKeyNames.join(";");


                } else {

                    if (selectedFilters[key].indexOf("|") > 0) {
                        formDataFilters[key] = selectedFilters[key].split("|")[0];
                        if (key == "areas") {
                            displayFilters[key] = selectedFilters[key].split("|")[1].split(":")[0];
                        }
                        else {
                            displayFilters[key] = selectedFilters[key].split("|")[1];
                        }

                    }
                    else {
                        //keyword  doesnt have the value|display value 
                        formDataFilters[key] = selectedFilters[key];
                        if (key != "si") {
                            displayFilters[key] = selectedFilters[key];
                        }

                    }
                }
            }
            //console.log($.extend({}, { sourcecode: 'in filter callback 3' }, selectedFilters));
            $("#filters").data("filters", formDataFilters); //preserve in span
            $("#filters").data("selectedfilters", selectedFilters);
            $("#filters").data("displayfilters", displayFilters);
            $("#filters").html("");

            $("#saveCampaignFilters").html("");
            var display = [];

            for (key in displayFilters) {

                if ((displayFilters[key] !== "" &&
                    displayFilters[key] !== (api.getViewCache("curSymbol") + "0") &&
                    displayFilters[key] !== (api.getViewCache("curSymbol") + "Max") &&
                    displayFilters[key] !== "0+" &&
                    displayFilters[key] !== "0 sq.ft." &&
                    displayFilters[key] !== "Max sq.ft." &&
                    displayFilters[key] !== "0 sq.m." &&
                    displayFilters[key] !== "Max sq.m.") ||
                    (displayFilters[key] == (api.getViewCache("curSymbol") + "0") && key.toUpperCase() == "PRICEMAX")) {

                    var ele = $("<a/>").data("filter", key).addClass("filter label label-blue").attr("href", "javascript:void(0)").html("<i class='icon-remove'></i>");

                    var dKey = key.toUpperCase();
                    if (dKey == "DATASOURCETYPE") dKey = "LISTINGS";
                    if (dKey == "TCOUNTY") dKey = "COUNTY";
                    ele.append($('<span>' + dKey + ":" + displayFilters[key] + '</span>'));
                    $("#filters").append(ele);

                    display.push(dKey + ":" + displayFilters[key]);
                }
            }
            $("#filters").data("display", display);
            //custom filters that will not be a campaign
            //CUSTOMFILTERS, OWNER, DATEAVAILABLE, AGENT - these will not save a campaign
            var temp = $.extend([], display);
            var nonCustom = temp.filter(function (ele) {
                return ele.indexOf("CUSTOMFILTERS") == -1 &&
                    ele.indexOf("AGENT") == -1 &&
                        ele.indexOf("OWNER") == -1 &&
                            ele.indexOf("DATEAVAILABLEFROM") == -1 &&
                                ele.indexOf("DATEAVAILABLETO") == -1 &&
                              ele.indexOf("RENTALTERMS") == -1;
            });

            //console.log(nonCustom);
            if (nonCustom.length == 0) {
                $("#btn_saveCampaign").hide();
            } else {
                $("#btn_saveCampaign").show(); //show campaign button only if other than custom filters selected as well
            }


            //api.saveSessionData("selectedFilters", selectedFilters);
            api.setViewCache("selectedFilters", selectedFilters);

            var oTable = $("#myListings table").DataTable();
            setTimeout(function () {
                //$("#myListings").find(".overlay").remove();
                oTable.ajax.reload();
            }, 500);

        },
        loadLastFilter: function () {
            //console.log("loading last saved filters");
            var recentFilters = api.loadSessionData("selectedFilters");
            //console.log($.extend({}, { sourcecode: 'loading last filters' }, recentFilters));
            if (recentFilters != null) {
                console.log(recentFilters);

                this.filter = new filter("Filter Listings", recentFilters, $("#filters"), $("<div/>").append("<i class='icon-spinner icon-spin'></i><span> Loading Filters...</span>"));
                this.filterCallback(recentFilters);
            }
        },

        showFilterListingsWizard: function () {
            var pageFilters = api.getViewCache("selectedFilters") || {};
            if (!this.filter) this.filter = new filter("Filter Listings", pageFilters, $("#filters"), $("<div/>").append("<i class='icon-spinner icon-spin'></i><span> Loading Filters...</span>"));
            this.filter.showModal(this.filterCallback, pageFilters);
        },

        removeAllFilters: function (e) {
            if (this.filter) {
                this.filter.removeAll(this.filterCallback);
            }
        },

        removeFilter: function (e) {
            var filterkey = $(e.currentTarget).closest(".filter").data("filter");
            //console.log(filterkey);
            this.filter.remove(filterkey, this.filterCallback);
        },

        showFilteredAgents: function () {
            var modal = UIManager.loadModal(
                "modal-generate-agents",
                {},
                {},
                function (formData, modalComplete) {
                    //TODO: what happens with the savecontactgroup button...
                    modal.modal("hide");
                });

            if (!modal.loaded) {
                var downloadAgents = $.proxy(this.downloadAgents, this);
                modal.on("click", "#btn_download", function () {
                    downloadAgents();
                });
                modal.modal("show");
            }

            this.getFilteredAgents(modal);
        },
        getFilteredAgents: function (modal) {
            var filters = $("#filters").data("filters");
            api.filteredAgents(filters, function (result) {
                if (response.Status) {
                    var agents = response.Data.filteredAgents || [];
                    var template = "#tpl_filtered_agents";
                    var html = Mustache.render($(template).html(), { Agent: agents });
                    modal.find("#filteredAgents").html(html);
                }

            });
        },
        downloadAgents: function () {
            var filters = $("#filters").data("filters");
            $("<iframe/>").attr({
                src: api.filteredAgentsToCSV(filters),
                style: "visibility:hidden;display:none"
            }).appendTo('body');
        },
        addLeadCampaign: function () {
            var filters = $("#filters").data("selectedfilters");
            var params = $("#filters").data("filters");
            var displayFilters = $("#filters").data("displayfilters");
            var display = $("#filters").data("display");
            console.log(displayFilters);
            var arrCampaignNameParts = [];
            if (typeof (displayFilters.keyword) != "undefined" && displayFilters.keyword != "")
                arrCampaignNameParts.push("Keyword:" + displayFilters.keyword.toUpperCase());
            if (typeof (displayFilters["areas"]) != "undefined" && displayFilters["areas"] !== "")
                arrCampaignNameParts.push(displayFilters.areas);
            if (typeof (displayFilters.location) != "undefined" && displayFilters.location.length != 0)
                arrCampaignNameParts.push(displayFilters.location.split(";").join("; "));
            if (displayFilters.pricemin !== (api.getViewCache("curSymbol") + "0") || displayFilters.pricemax != (api.getViewCache("curSymbol") + "Max"))
                arrCampaignNameParts.push(displayFilters.pricemin + "-" + displayFilters.pricemax);
            if (typeof (displayFilters.channel) != "undefined" && displayFilters.channel !== "")
                arrCampaignNameParts.push(displayFilters.channel);
            if (typeof (displayFilters.chaopenhousennel) != "undefined" && displayFilters.openhouse !== "")
                arrCampaignNameParts.push("Open House");
            if (typeof (displayFilters.datasourcetype) != "undefined" && displayFilters.datasourcetype !== "")
                arrCampaignNameParts.push(displayFilters.datasourcetype);
            if (typeof (displayFilters.lotacreage) != "undefined" && displayFilters.lotacreage !== "")
                arrCampaignNameParts.push(displayFilters.lotacreage);
            if (typeof (displayFilters.parking) != "undefined" && displayFilters.parking.length !== 0)
                arrCampaignNameParts.push(displayFilters.parking);

            api.getLeads({ "mode": 0 }, function (result) {
                var context = { "leads": result.Data.leads, "title": "Save Listing Alert", showFilters: true };
                var modal = UIManager.loadModal(
                        'modal-save-campaign',
                        context,
                        { "idlead": "", "mode": "" },
                        function (formData, modalComplete) {
                            //remove customfilters...
                            var filtersNoCustom = $.extend({}, filters);
                            delete filtersNoCustom["customfilters"];
                            delete filtersNoCustom["agent"];
                            delete filtersNoCustom["office"];
                            delete filtersNoCustom["owner"];
                            delete filtersNoCustom["dateavailablefrom"];
                            delete filtersNoCustom["dateavailableto"];
                            delete filtersNoCustom["rentalterms"];

                            api.addLeadCampaign($.extend({}, formData, params, { "filters": JSON.stringify(filtersNoCustom) }), function (data) {
                                modalComplete(data);
//                                var alertSearchData = $.extend({}, formData, params, { "filters": JSON.stringify($.extend({}, filters)), idcampaign: -1 });

//                                api.previewListingAlertResults(alertSearchData, $("#btn_saveCampaign > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (previewResponse) {

//                                    if (previewResponse.Status) {
//                                        var previewWindow = window.open('', 'Previwer', "width=800, height=900, scrollbars=yes");
//                                        previewWindow.document.body.innerHTML = previewResponse.Data.html;
//                                    }
//                                });
                            });

                            



                        }
                    );
                modal.modal("show");
                $("#saveCampaignFilters").html("");
                $.each(display, function (ind, ele) {
                    if (ele.indexOf("CUSTOMFILTERS") == -1 &&
                        ele.indexOf("OWNER") == -1 &&
                        ele.indexOf("AGENT") == -1 &&
                        ele.indexOf("OFFICE") == -1 &&
                        ele.indexOf("DATEAVAILABLEFROM") == -1 &&
                            ele.indexOf("DATEAVAILABLETO") == -1 &&
                        ele.indexOf("RENTALTERMS") == -1) {
                        $("#saveCampaignFilters").append($('<span>' + ele + '</span>').addClass("filter label label-blue"));
                    }
                });
                $("#frm_saveCampaign input[name='name']").attr("value", arrCampaignNameParts.join(" / "));
            });
        },

        dripEmailWizard: function () {
            if (api.getViewCache("selectedListingIds").length === 0) return;

            var listingsLookup = api.getViewCache("listingsLookup");
            var selectedListingIds = api.getViewCache("selectedListingIds");
            var selectedListings = $.grep(listingsLookup, function (listing) { return ($.inArray(listing.IdListing, selectedListingIds) > -1); });

            var defaults = {
                selectedListings: selectedListings,
                type: EmailTemplateTypeEnum.LISTINGS
            };
            //we will add more options maybe cards configuration title and so on 
            if (!this.wizardDripEmail) this.wizardDripEmail = new dripEmail(defaults);
            //do we need to pass callback?
            console.log(selectedListings);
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
                $(".sel-counter").removeClass("label-default").addClass("label-blue");
                //$(".btn-drip-email").removeClass("disabled").addClass("gold");

            } else {
                $(".action-nav-button").addClass("btn-disabled");
                $(".sel-counter").addClass("label-default").removeClass("label-blue");
                //$(".btn-drip-email").addClass("disabled").removeClass("gold");

            }
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest(".btn-listing-detail").data("id");
            if (e.ctrlKey && !config.isMobile) return false;
            UIManager.navigateTo("ListingDetail", { id: id, referer: location.pathname.replace('/', '') }, e.ctrlKey);

        }
    });


});