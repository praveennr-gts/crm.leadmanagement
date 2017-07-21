define(["mustache", "uimanager", "addonmanager", "api", "modals/contact-manager", "mobile", "config", "backbone"],
    function (Mustache, UIManager, AddonManager, api, contactManager, mobile, config) {
        return Backbone.View.extend({
            el: "#mainContentView",
            initialize: function (options) {

                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    me.render(options);
                    me.portfolioUsers = [];
                    me.agents = [];
                    api.setViewCache("idagent", "");
                    api.setViewCache("tag", "");
                    api.setViewCache("selectedLeads", []);
                    api.setViewCache("enableAgentContactGroup", (api.getUserType() == "Broker" || config.enableAgentContactGroup));
                });

            },

            render: function (options) {

                if (options.isMobile) {
                    this.renderMobile(options);
                }
                else {
                    api.getViewCache("addon").init(options);
                    this.renderBrowser(options);
                }

                return this;
            },

            //VIEW EVENTS
            events: {
                "click #toolBar #btnAdd": "processLead",
                "click #myLeads .activity": "processActivity",
                "click #myLeads .edit": "editContact",
                "click .btn-lead-detail": "navigateToDetail",
                "click .btn-call-mobile": "makeCall",
                "click #btnToCSV": "leadsToCSV",
                "click #toolBar #btnShowPortfolioUsers": "showMyPortfolioUsers",
                "click #btnLeadRouting": "setLeadRouting",
                "click #btnImportLeads": "importLeads",
                "click #btnConvertFromCSV": "convertContacts",
                "change .icheck": "toggleCheck",
                "change #btn_checkAll": "toggleCheckAll",
                "click #reassign": "reassignMultipleLeads"
            },
            //RENDER 
            renderBrowser: function (options) {
                var deleteLead = $.proxy(this.deleteLead, this);
                var clearLead = $.proxy(this.clearLead, this);
                var showLeadRouting, showAllPortfolioUsers;

                showLeadRouting = showAllPortfolioUsers = !config.enableGTS && api.getUserType() == "Broker" && api.getPermissionGroup() >=900;

                //setting leads to agent's filtered leads by default for agent login
                var agents = api.getCachedAgents();

                var hideAgentColumn = !(options.UserDetail.UserType !== "Agent" || config.allowAgentAccessBrokerContacts == true || agents.length > 1);

                var typingFlag = false;
                if (config.allowAgentAccessBrokerContacts) {
                    api.getUserDetail(function (user) {
                        api.setViewCache("agentIdUser", user.IdUser);
                    });
                } else {
                    api.setViewCache("agentIdUser", "");
                }

                var showUploadContact = !config.enableContactManager;
                var data = $.extend({}, options, { showAllPortfolioUsers: showAllPortfolioUsers, showUploadContact: showUploadContact, showLeadRouting: showLeadRouting, showDownload: api.getViewCache("addon").showDownloadButton() });
                this.$el.html(UIManager.getTemplate({ template: "leadmanager", data: data }));
                UIManager.formatView(this);

                var onLeadStatusChange = function (status, ele) {
                    // special handling                
                    if (status.split("_")[0] == "Unassigned") {
                        var arr = status.split("_");
                        $("#agents").find("input").select2("val", api.getViewCache("agentIdUser"));
                        $("#agents").find("input[type=hidden]").trigger("change");

                        if (arr.length > 1) {
                            try {
                                var tag = arr[1];
                                var id = api.getViewCache("tags").filter(function (d) { return d.Key.toUpperCase() == tag.toUpperCase(); })[0].Value;
                                $("#contactTags").find("input").select2("val", id);
                                $("#contactTags").find("input[type=hidden]").trigger("change");
                            } catch (ex) {
                                console.log(ex);
                            }
                        }
                    } else {
                        var title = $.trim($("#leadStatus").find(".title").text());
                        if (status !== title) {
                            window.location.hash = status;
                            $("#leadStatus").find(".title").text(status).show();
                            $("#leadStatus").find(".icon-magic").hide();
                            $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                            $("#leadStatus").find("[data-status='" + status + "']").find("i").removeClass("icon-check-empty").addClass("icon-check");
                            //$(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                            if (status === "") {
                                history.pushState('', document.title, window.location.pathname);
                                $("#leadStatus").find(".icon-magic").show();
                                $("#leadStatus").find(".title").hide();
                            }

                            oTable.column(3).search(status).draw();
                        }
                    }
                };

                var fullyLoaded = false;

                this.$("#myLeads").append('<div class="overlay js-overlay"><div class="wrapper"><i class="icon-spinner icon-spin"></i><span> Loading...</span></div></div>');
                var columns = api.getViewCache("addon").getLeadTableCustomColumns();

                var oTable = this.$("#myLeads table").DataTable({
                    "autoWidth": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "initComplete": function (settings) {
                        fullyLoaded = true;
                        var status = window.location.hash.substr(1);
                        if (status) onLeadStatusChange(status);
                        
                    },
                    "preDrawCallback": function (settings) {
                        //console.log("typing Flag is " + typingFlag);
                        if (typingFlag) return false;
                    },
                    "pagingType": "full_numbers",
                    "dom": "<\"table-header\"l>t<\"table-footer\"ip>",
                    "order": [],
                    "ajax": function (data, callback) {
                        var x =
                            function () {
                                
                                api.getLeads({ "flag": api.getViewCache("addon").getDefaultFlag()}, function (result) {
                                    var leads = $.each(result.Data.leads, function (ind, ele) {
                                        ele.LeadType = paddingWithZeros(ele.LeadType);
                                        api.getViewCache("addon").preProcessLeadEle(ele);
                                        ele.EmailVerified = ele.ContactFlag && ele.ContactFlag.indexOf("EmailVerified") > -1;
                                        ele.PhoneVerified = ele.ContactFlag && ele.ContactFlag.indexOf("PhoneVerified") > -1;
                                    });
                                    leads = api.getViewCache("addon").filterLeadByFlag(leads);
                                    callback({ "data": leads });
                                    $(".js-overlay").remove();
                                });
                            };
                        // allow sufficient time for table rendering
                        setTimeout(x, 1000);
                    },
                    "columns": columns,
                    "columnDefs": [
                      { "orderable": false, "targets": 0 },
                      { "className": "center", "targets": [3, 6, 7] }
                    ],
                    "rowCallback": function (nRow, aData) {

                        var checked = "";
                        var match = $.grep(api.getViewCache("selectedLeads"), function (e) { return e.id == aData.IdLead; });
                       
                        if (match.length > 0) {
                            checked = " checked";
                        }
                        var displayFlags = [];
                        var flag = "";
                        var flags = aData.Flag ? aData.Flag.split(",").filter(function (v) { return v !== '' }) : [];
                        if (flags.length) {
                            var allFlags = api.getLeadFlag(); //if we will need to use achronyms someplace else we should move the logic of building achronyms to api.getLeadFlag call...
                            $.each(flags, function (ind, ele) {
                                var found = allFlags.filter(function (f) {
                                    return f.Value == ele;
                                });
                                if (found.length > 0) {
                                    var acronym = found[0].Value;
                                    if (found[0].Value.toUpperCase() != found[0].Value) {
                                        var matches = found[0].Value.match(/\b(\w)/g);
                                        acronym = matches.join('');
                                    }
                                    displayFlags.push({ Key: found[0].Key, ShortValue: acronym.toUpperCase(), Value: found[0].Value });
                                }
                            });
                            $.each(displayFlags, function (ind, ele) {
                                flag += " <label class='tip label " + ele.Key + "' title='" + ele.Value + "'>" + ele.ShortValue + "</label> ";
                            });
                        }
                        
                        var displayPredefinedTags = [];
                        var tag = "";
                        if (aData.Tag) {
                            var tags = aData.Tag.split(",").filter(function (t) {
                                return t != "" && api.getPredefinedTagValues().indexOf(t) > -1;
                            });
                            $.each(tags, function (ind, t) {
                                //first check if not one word - for oneword tag do not abbriviate
                                var m = t.match(/\b(\w)/g);
                                var tagacronym = m.length > 1 ? m.join(''):t.toUpperCase();
                                displayPredefinedTags.push({ Value: t, ShortValue: tagacronym.toUpperCase() });
                            });
                            $.each(displayPredefinedTags, function (i, pt) {
                                tag += " <label class='tip label label-default' title='" + pt.Value + "'>" + pt.ShortValue + "</label> ";
                            });
                        }
                        var target = api.getViewCache("addon").getLeadDetailLinkTarget();
                        $('td:eq(0)', nRow).html('<input type="checkbox"' + checked + ' class="icheck" id="' + aData.IdLead + '"  />');
                        $('td:eq(1)', nRow).html('<a target = "' + target + '" href="/LeadDetail/' + aData.IdLead + '"  class="btn-lead-detail" data-id="' + aData.IdLead + '">' + (aData.Name ? aData.Name : "[no name]") + '</a>' + flag + tag + (aData.IsRegistered ? ' <icon class="icon-star"></icon>' : ''));

                        var phoneverified = aData.PhoneVerified && aData.Phone ? " <span class='tip contactflag' title='Phone Verified' ><i class='icon-ok green'/></span>" : "";
                        var emailverified = aData.EmailVerified && aData.Email ? " <span class='tip contactflag' title='Email Verified' ><i class='icon-ok green'/></span>" : "";
                        var temp = [];
                        temp.push(displayPhoneFormatter(aData.Phone) + phoneverified);
                        temp.push(aData.Email + emailverified);

                        temp = temp.filter(function (ele) { return ele != "" });
                        //console.log(temp.join('<br/>'));
                        $('td:eq(2)', nRow).html(temp.join('<br/>'));


                        var actionContext = { row: [{ href: "/LeadDetail/" + aData.IdLead, "LeadDetailLinkTarget": api.getViewCache("addon").getLeadDetailLinkTarget(), idlead: aData.IdLead, idagent: aData.IdAgent, isMobile: false}] };
                        var actionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: actionContext });

                        var ind = hideAgentColumn ? 5 : 6;
                        if (!config.enableGTS) {
                            var infoContext = { IdLead: aData.IdLead, ContactListingsCount: aData.ContactListingsCount, SavedListingsCount: aData.SavedListingsCount, SavedSearchesCount: aData.SavedSearchesCount, ListingSearchesCount: aData.ListingSearchesCount };
                            var infohtml = UIManager.getTemplate({ path: "misc/", template: "portfolio", data: infoContext });
                            $('td:eq(' + ind + ')', nRow).html(infohtml);
                        }
                        $('td:eq(' + (ind + 1) + ')', nRow).html(actionhtml);


                        //popover
                        $(nRow).on("click", ".close", function (e) {
                            $(".contact-listings, .saved-listings, .saved-searches,.listing-searches").popover("destroy").popover("hide");
                        });
                        $(nRow).on("click", ".contact-listings, .saved-listings, .saved-searches, .listing-searches", function (e) {
                            var me = this;
                            var idlead = $(e.currentTarget).data("lead");
                            var count = $(e.currentTarget).data("count");
                            var savedType = $(e.currentTarget)[0].className;

                            if (savedType.indexOf("contact-listings") > 0) {
                                title = "Contact Listings";
                            } else if (savedType.indexOf("saved-listings") > 0) {
                                title = "Saved Listings";
                            } else if (savedType.indexOf("saved-searches") > 0) {
                                title = "Saved Searches";
                            } else if (savedType.indexOf("listing-searches") > 0) {
                                title = "Listing Alerts";
                            }
                            $(".action-nav-button").popover("destroy").popover("hide");
                            var setPopover = function (content, title, ele, container) {
                                $(ele).popover("destroy").popover(
                                {
                                    html: true,
                                    trigger: "manual",
                                    title: title + '<button type="button" class="close" aria-hidden="true">&times;</button>',
                                    content: content,
                                    animation: false,
                                    placement: 'left',
                                    container: container,
                                    viewport: container
                                }).popover("show");
                                api.setViewCache("isVisible", true);
                            };

                            if (count == 0) {
                                setPopover("No Data", title, me, "#popover_" + idlead);
                            } else {
                                api.getLeadDetail({ idlead: idlead }, function (responsedata) {
                                    if (responsedata.Status) {

                                        var contactListings = responsedata.Data.lead.ContactListings;
                                        var savedListings = responsedata.Data.lead.SavedListings;
                                        var savedSearches = responsedata.Data.lead.SavedSearches;
                                        var listingSearches = responsedata.Data.lead.ListingSearchCampaigns.map(function (ele) {
                                            return { SEOUrl: "/CampaignDetail/" + ele.Id, DisplayTitle: ele.Name, Active: ele.Active };
                                        });

                                        var data = {};
                                        if (savedType.indexOf("contact-listings") > 0) {
                                            data["Listings"] = contactListings;
                                        } else if (savedType.indexOf("saved-listings") > 0) {
                                            data["Listings"] = savedListings;
                                        } else if (savedType.indexOf("saved-searches") > 0) {
                                            data["Listings"] = savedSearches;
                                        } else if (savedType.indexOf("listing-searches") > 0) {
                                            data["Listings"] = listingSearches;
                                        }
                                        //                                    data["WrapperActive"] = function () {
                                        //                                        return function (text, render) {
                                        //                                            if (render(text) == "N") return "  ";
                                        //                                            else return "";
                                        //                                        };
                                        //                                    };
                                        var html = Mustache.render($("#tpl_portfolio").html(), data);
                                        setPopover(html, title, me, "#popover_" + idlead);
                                    }
                                });
                            }

                        });
                        $(nRow).find(".tip").tooltip("destroy").tooltip();

                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });
                //oTable.column(10).search("Company Lead").draw();
                api.getViewCache("addon").sortDefault(oTable);
                api.getViewCache("addon").hideLeadTableColumns(hideAgentColumn, oTable);

                 $.each($(".show-browser th"), function (ind, oTh) {
                    $(oTh).html($("<div/>").html($(oTh).html()));
                });

                $(".dataTables_length select").uniform();

                $("#myLeads .table-header").append('<div id="tableFilter" class="clearfix"><input type="text" placeholder="Search Name" /></div>');
                $("#myLeads .table-header").append('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
                allowAgentDeleteLead = options.allowAgentDeleteLead || (api.getUserType() == "Broker");
                if (allowAgentDeleteLead)
                 $("#myLeads .table-header").append('<div id="deleteLead" class="clearfix"><button title="Delete Leads" class="tip btn btn-red disabled" style="margin-top: 2px;padding-bottom: 5px;"><i class="icon-trash"></i></button></div>');


                $("#leadStatus").append(this.loadSelect()).find(".title").hide();
                $("#deleteLead").hide();
                if (!hideAgentColumn) {
                    $("#myLeads .table-header").append('<div id="agents" class="clearfix"><input type="hidden"/></div>');
                    this.loadAgentSelect(options.UserDetail.UserType);
                    $("#myLeads .table-header").append('<div id="reassign" class="clearfix"><button class="tip btn btn-blue disabled" title="Reassign" style="margin-top: 2px;padding-bottom: 5px;"><i class="icon-hand-right"></i></button></div>');
                }
                $(".tip").tooltip("destroy").tooltip();
                $("#reassign").hide();


                $("#myLeads .table-header").append('<div id="contactTags" class="clearfix tagselect"><input type="hidden" /></div>');
                api.getViewCache("addon").loadContactTags($("#myLeads .table-header").find("#contactTags > input"));

                //this.loadContactTags();

                api.getViewCache("addon").loadLocationTags($("#myLeads .table-header"));

                $("#myLeads .table-header").append('<div id="Advanced"><button class="btn btn-sm btn-blue">Advanced</button></div><div id="Reset"><button class="btn btn-sm btn-blue">Reset</button></div>');
                api.getViewCache("addon").loadCustomAdvancedSearch($("#myLeads .table-header"), oTable);


                //TODO: add overlay on table header up until data is ready to prevent user from interactions...
                /*$("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(0).search(this.value).draw();
                });*/


                var doneTypingInterval = 200;
                var timer = setTimeout(function () { return true; }, 1);
                api.setViewCache("timer", timer);
                $("#tableFilter").on('keyup', 'input', function () {
                    typingFlag = false;
                    if (api.getViewCache("timer")) clearTimeout(api.getViewCache("timer"));
                    var value = this.value;
                    api.setViewCache("timer", setTimeout(function () {
                        oTable.column(1).search(value).draw();
                    }, doneTypingInterval));

                });

                $("#tableFilter").on('keydown', 'input', function () {
                    typingFlag = true;
                    if (api.getViewCache("timer")) clearTimeout(api.getViewCache("timer"));

                });


                var showAdvanced = false;
                $("#Advanced").on("click", function () {
                    
                    if (!showAdvanced) {
                        $("#advancedSearch").show();
                        $(this).children(".btn").text("Hide");
                        showAdvanced = true;
                    } else {
                        $("#advancedSearch").hide();
                        $(this).children(".btn").text("Advanced");
                        showAdvanced = false;
                        $(window).off("change.advanced");
                    }
                });
                api.getViewCache("addon").setDefaultFilterByLeadType();

                $("#leadStatus").on('click', 'li', function () {
                    var status = $(this).find("a").data("status");
                    onLeadStatusChange(status);
                });

                $("#agents").on('change', 'input[type="hidden"]', function () {
                    var agent = $("#agents").find("input").select2("data").text;
                    var searchvalue = agent == "[all]" ? "" : agent;
                    oTable.column(5).search(searchvalue).draw();
                });

                $("#contactTags, #locationTags").on('change', 'input[type="hidden"]', function () {
                  
                   api.getViewCache("addon").handleChangeTags(oTable);
                    
                });


                $("#deleteLead").on("click.deleteLead", function () {
                    deleteLead();
                });
                $("#Reset").on('click', function () {

                    if ($("#tableFilter").find("input").val() !== "") $("#tableFilter").find("input").val("");
                    if ($("#leadStatus").find(".title").text() !== "") {
                        $("#leadStatus").find(".title").text("").hide();
                        $("#leadStatus").find(".icon-magic").show();
                        $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $("#leadStatus").find("li").each(function (ind, ele) {
                            if ($(this).text() == "All") $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                        });
                        history.pushState('', document.title, window.location.pathname);
                    }
                    if ($("#agents").find("input").select2("val") !== 0) $("#agents").find("input").select2("val", api.getViewCache("agentIdUser"));

                    $("#contactTags").find("input").select2("val", "");
                    $("#locationTags").find("input").select2("val", "");
                    

                    api.getViewCache("addon").resetCustomFilters();
                    oTable.columns().search("").draw();
                });

                var onResize = function () { UIManager.resizeTables(oTable, [4, 5, 6, 7]); };
                $(window).bind("resize", onResize);
            },
            renderMobile: function (options) {
                var data = $.extend({}, options, { showAllPortfolioUsers: false, showLeadRouting: false });

                this.$el.html(UIManager.getTemplate({ template: "leadmanager", data: data }));
                UIManager.formatView(this);

                var oTable = this.$("#myLeads table").DataTable({
                    "autoWidth": false,
                    "lengthChange": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "<\"table-header\">t<\"table-footer\"ip>",
                    "ajax": function (data, callback) {
                        api.getLeads({ "flag": api.getViewCache("addon").getDefaultFlag() }, function (result) {
                            callback({ "data": result.Data.leads });
                        });
                    },
                    "columns": [
                    { "data": "Name" },
                    { "data": "LeadStatusName", "width": "164px" }
                ],
                    "columnDefs": [
                    { "orderable": false, "targets": [1] }
                ],
                    "rowCallback": function (nRow, aData) {
                        $('td:eq(0)', nRow).html('<a class="btn-lead-detail" data-id="' + aData.IdLead + '">' + aData.Name + '</a>');
                        var phone = aData.Phone.replace(/[^\d]/gi, '');
                        var mobileActionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, phone: phone, isMobile: true}] };
                        var mobileactionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: mobileActionContext });
                        $('td:eq(1)', nRow).html(mobileactionhtml);
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });

                $("#myLeads .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
                $("#myLeads .table-header").append('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
                $("#leadStatus").append(this.loadSelect()).find(".title").hide();

                var status = options.status;
                if (status) {
                    $("#leadStatus").find(".title").text(status).show();
                    $("#leadStatus").find(".icon-magic").hide();
                    $("#leadStatus").find("a").each(function () {
                        if ($(this).data("status") == status) {
                            $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                            $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                        }
                    });
                    oTable.column(1).search(status).draw();
                }

                $("#tableFilter").on('keyup', 'input', function () {
                    oTable.column(0).search(this.value).draw();
                });

                $("#leadStatus").on('click.toggleStatus', 'li', function () {
                    var title = $.trim($("#leadStatus").find(".title").text());
                    var status = $(this).find("a").data("status");

                    if (status !== title) {
                        $("#leadStatus").find(".title").text(status).show();
                        $("#leadStatus").find(".icon-magic").hide();
                        $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                        if (status === "") {
                            $("#leadStatus").find(".icon-magic").show();
                            $("#leadStatus").find(".title").hide();
                        }
                        oTable.column(1).search(status).draw();
                    }
                });
            },

            //FUNCTIONS
         
            deleteLead: function () {
                var myTable = $("#myLeads table").DataTable();
                console.log(api.getViewCache("selectedLeads"));
                var ids = api.getViewCache("selectedLeads").map(function (item) { return item["id"]; });
                //var names = api.getViewCache("selectedContacts").map(function (item) { return item["name"]; });
                var params = $.extend({}, { "IdLeads": ids.join(",") });
                console.log(params);
                //return;

               
                var callback = $.proxy(function () {
                    api.setViewCache("selectedLeads", []);
                    this.updateCount();
                }, this);

                var modal = UIManager.loadModal('modal-delete', { "title": "Delete Leads", prompt: "Are you sure you want to delete " + ids.length + " user leads?" }, {},
                    function (formData, modalComplete) {
                        api.deleteLeads(params, function (result) {
                            modalComplete(result);
                            if (result.Status) {
                                myTable.rows('.selected').remove().draw();
                                $("#btn_checkAll").attr("checked", false).trigger("change");
                                callback();

                            }
                        });
                    }
                );
                modal.modal("show");

            },
            convertContacts: function () {
                var myTable = $("#myLeads table").DataTable();

                api.getContactGroups({}, function (data) {
                    api.getUtilityServiceContext({}, function (response) {
                        api.getAgents(function (agents) {
                        var modal = UIManager.loadModal('modal-upload-contacts',
                        {
                            "title": "Upload Leads",
                            "contactgroup":  data,
                            ServiceUrl: response.ServiceUrl,
                            //agents: agents,
                            "enableAgentContactGroup" :api.getViewCache("enableAgentContactGroup"),
                            showConvertToLead: false
                        },
                        { IdContactGroup: api.getViewCache("enableAgentContactGroup") ? 0 : 5, filename: "", IdFileType: FileTypeEnum.CSV, Token: response.Token },
                        function (formData, modalComplete) {

                            modal.find("form")[0].submit();
                            modal.find(".modal-footer").append('<i class="icon-spinner icon-spin"></i>');

                        }, true);

                        if (api.getUserType() == "Agent")
                            modal.find(".icheck").iCheck("check");

                            if (!modal.loaded) {
                                if (api.getUserType() == "Agent") {
                                    modal.find("[name='idagent']").closest("div[class='col-sm-6']").hide();
                                }
                                modal.on("change.contactUpload", "input[type='file']", function (e) {

                                    var types = ['application/vnd.ms-excel', 'text/csv'];
                                    $.each(e.target.files, function (key, value) {

                                        if ($.inArray(value.type, types) == -1) {
                                            modal.find(".error").html("* Only text/csv files are allowed").show();
                                            $("input[type = 'file']").val("");
                                            $.uniform.update();
                                        } else {
                                            modal.find(".error").hide();
                                        }
                                    });
                                });

                                UIManager.bindMessageEvents(FileTypeEnum.CSV, function (message) {
                                    if (message.status) {
                                        modal.find(".status").html("");

                                        $("<div/>").html(message.count + " new leads(s) has been created").appendTo(modal.find(".status"));
                                        modal.find(".status").css("color", "green").show();
                                        if (message.invalid.length) {
                                            $("<div/>").html(message.invalid.length + " errors occured.").css("color", "red").appendTo(modal.find(".status"));
                                            $.each(message.invalid, function (ind, err) {
                                                $("<div/>").html(err).css("color", "red").appendTo(modal.find(".status"));
                                            });
                                        }
                                        myTable.ajax.reload();
                                    }
                                    else {
                                        var errorMessage = message.errormessage || "Error, uploading contact failed. Please retry.";
                                        modal.find(".status").html(errorMessage).css("color", "red").show().css('display', 'block'); ;
                                    }
                                    modal.find(".icon-spinner").remove();
                                });

                            }

                            modal.find(".status, .error").hide();
                            modal.modal("show");
                        });

                    });
                });

            },
            importLeads: function () {
                var service = {};
                var imported = {};
                var oTable = this.$("#myLeads table").DataTable();
                var navigateToDetail = $.proxy(this.navigateToDetail, this);
                var modal = UIManager.loadModal('modal-import-leads', {}, {},
                function (formData, modalComplete) {
                    modal.modal("hide");
                    oTable.ajax.reload();
                });

                if (!modal.loaded) {
                    modal.find(".btn-convert-all").hide();
                    modal.find(".btn-import").on("click", function () {
                        api.getUtilityServiceContext({}, function (result) {
                            var url = result.ServiceUrl + "/crawl?city=" + modal.find("input[name='city']").val();
                            modal.find("#importedLeads").html("<i class='icon-spinner icon-spin'></i>");
                            service = result;

                            $.ajax({
                                url: url,
                                dataType: 'jsonp'
                            }).success(function (result) {
                                //api.setViewCache("imported", result); 
                                imported = result; // use local variable instead of api.setViewCache, so that the variable still exists after the view is changed.
                                var html = Mustache.render($("#tpl_imported").html(), { "Imported": result });
                                modal.find("#importedLeads").html(html).find(".tip").tooltip();
                                modal.find(".btn-convert-all").find('.icon-spinner').hide();
                                modal.find(".btn-convert-all").show();
                            });
                        });

                    });

                    var handler = function (ele, callback) {
                        var index = parseInt(ele.closest("tr").data("index"));
                        var lead = imported[index];
                        var url = service.ServiceUrl + "/importlead?name=" + lead.name + "&office=" + lead.office + "&url=" + encodeURIComponent(lead.url);

                        $.ajax({
                            url: url,
                            dataType: 'jsonp'
                        }).success(function (result) {
                            if (result.Status) {
                                var idlead = result.IdLead;
                                $("#id_" + index).addClass("btn-lead-detail").data("id", idlead).attr("href", "/LeadDetail/" + idlead).attr("target", api.getViewCache("addon").getLeadDetailLinkTarget());
                                $("<i class='icon-star'></i>").insertAfter("#id_" + index).hide().fadeIn(600);
                                ele.tooltip("destroy");
                                ele.remove();
                            } else {
                                ele.parent().html("Error!");
                            }
                            callback(result);
                        });
                    };
                    modal.find(".btn-convert-all").on("click", function (e) {

                        var btn = $(this);
                        btn.find(".icon-spinner").show();
                        btn.find("span").html("Converting");
                        btn.prop("disabled", true);

                        var allConvertToLead = modal.find(".btn_convertToLead");
                        var needtoconvertlength = 0;
                        var convertedlength = 0;
                        $.each(allConvertToLead, function (ind, btnConvertToLead) {
                            if ($(btnConvertToLead).closest("td").find(".btn_lookupLead").length == 0) {
                                needtoconvertlength++;
                                handler($(btnConvertToLead), function (result) {
                                    convertedlength++;
                                    if (convertedlength == needtoconvertlength) {
                                        btn.find(".icon-spinner").hide();
                                        btn.find("span").html("Convert All");
                                        btn.prop("disabled", false);
                                    }
                                });
                            }
                        });

                    });

                    modal.on("click", ".btn_lookupSource", function () {
                        window.open($(this).data("href"), "_blank");
                        $(this).tooltip("destroy");
                    });

                    modal.on("click", ".btn_lookupLead, .btn-lead-detail", function (e) {
                        navigateToDetail(e);
                        $(this).tooltip("destroy");
                    });

                    modal.on("click", ".btn_convertToLead", function (e) {
                        var ele = $(this);
                        handler(ele);
                    });
                }
                modal.modal("show");

            },
            setLeadRouting: function () {
                api.getLeadRouting({ forcerefresh: true }, function (data) {

                    var defaults = $.extend({}, data.routing);

                    var modal = UIManager.loadModal(
                        "modal-lead-routing",
                        { "RoutingMode": data.routing.RoutingMode, RoutingType: data.routingType, Active: data.Active },
                        defaults,
                        function (formData, modalComplete) {
                            var arrAgentNames = $('#routingAgents > span').map(function (i, el) {
                                return $(el).data("id");
                            }).get();
                            var params = $.extend({}, { "RoutingAgentList": arrAgentNames.join(",") }, formData);

                            api.updateLeadRouting(params, function (result) {
                                modalComplete(result);
                            });
                        }, true);


                    var setRouting = function (lookupAgentOrTeam, routingAgentOrTeam, mode) {

                        var sourceListItems = modal.find("div.source");
                        var routingList = modal.find("#routingAgents");
                        sourceListItems.hide();
                        routingList.empty();
                        modal.find("#filter").val("");

                        var sourceContent = "";
                        var routingContent = "";
                        var agentList = [];
                        //var routingAgents = data.routing.Agents;
                        for (var i = 0; i < routingAgentOrTeam.length; i++) {
                            var routingEle = routingAgentOrTeam[i];
                            agentList.push(routingEle.Id);
                            routingContent += "<span data-id='" + routingEle.Id + "' class='tag'><span>" + routingEle.Name + "</span><a class='remove' title='Removing tag'><i class='icon-remove-sign'></i></a></span>";
                        }
                        routingList.html(routingContent);

                        for (var i = 0; i < lookupAgentOrTeam.length; i++) { //loading list of agents..
                            var sourceEle = lookupAgentOrTeam[i];

                            if (agentList.indexOf(sourceEle.Key) < 0) {
                                sourceContent += "<span data-id='" + sourceEle.Key + "' class='tag'><span>" + sourceEle.Value + "</span><a class='add' title='Adding tag'><i class='icon-circle-arrow-right'></i></a></span>";
                            }
                        }
                        sourceListItems.html(sourceContent);

                        if (routingAgentOrTeam.length == 0) {
                            modal.find(".btn-submit").prop("disabled", true);
                            var noagentsOrTeams = (mode == 0) ? '<p class="js-no-agents">no agents</p>' : '<p class="js-no-agents">no teams</p>';
                            $(".routing").append(noagentsOrTeams);
                        }

                    };

                    if (!modal.loaded) {
                        //all the event handlers are only bound once
                        modal.find("[name='RoutingMode']").on("change", function (e) {


                            if (($(this).val() == 0) || ($(this).val() == 2)) {
                                modal.find(".routing-mode").html("Add agents to routing agent list:");
                                modal.find(".source-mode").html("Routing Agent List:");
                                api.getAgents(function (agents) {
                                    setRouting(agents, [], 0);
                                });
                            } else if ($(this).val() == 1) {
                                modal.find(".routing-mode").html("Add teams to routing team list:");
                                modal.find(".source-mode").html("Routing Team List:");
                                api.getTeams(function (response) {
                                    var teams = [];
                                    if (response.Status) {
                                        teams = response.Data.teams || [];
                                        $.each(teams, function (ind, ele) {
                                            ele["Key"] = ele.IdTeam;
                                            ele["Value"] = ele.Name;
                                        });
                                    }
                                    setRouting(teams, [], 1);
                                    modal.find("div.source").show();
                                    $(".source > .tag").css("display", "block");
                                });
                            }
                        });

                        modal.find("[name='Active']").prop("checked", defaults["Active"]);
                        modal.find(".iButton-icons").iButton({
                            change: function ($input) {
                                $input.val($input.is(":checked") ? true : false);
                            }
                        });

                        $("#filter").keyup(function () {
                            var valThis = $(this).val();
                            var source = $(".source");

                            if (valThis.length >= 3) {
                                var tags = source.children(".tag").filter(function () {
                                    var text = $(this).text().toLowerCase();
                                    return text.indexOf(valThis.toLowerCase()) > -1;
                                });
                                if (tags.length > 0) {
                                    tags.css("display", "block");
                                    source.show();
                                } else { source.hide().children(".tag").hide(); }
                            } else { source.hide().children(".tag").hide(); }
                        });

                        $("#filter").keypress(function (e) {
                            if (e.which == 13) {
                                var tags = $(".source > span:visible");
                                if (tags.length > 0) {
                                    tags.eq(0).find("a").removeClass("add").addClass("remove").find("i").removeClass("icon-circle-arrow-right").addClass("icon-remove-sign").end().parent(".tag").appendTo("#routingAgents");
                                    if ($(".source > span:visible").length == 0) {
                                        $(".source").hide();
                                        $("#filter").val("");
                                    }
                                    modal.find(".btn-submit").prop("disabled", false);
                                }
                            }
                        });

                        modal.find(".source").sortable({
                            connectWith: ".routing",
                            dropOnEmpty: true,
                            update: function (event, ui) {
                                ui.item.find("a").replaceWith("<a class='remove' title='Removing tag'><i class='icon-remove-sign'></i></a>");
                                if ($(".source > span:visible").length == 0) {
                                    $(".source").hide();
                                    $("#filter").val("");
                                }
                                modal.find(".btn-submit").prop("disabled", false);
                            }
                        });

                        modal.find(".routing").droppable({
                            drop: function (event, ui) {
                                $(this).find(".js-no-agents").remove();
                            }
                        }).sortable({ items: "> span" });
                        modal.find(".tagsinput, .tag").disableSelection();

                        $(document).on('click', ".add", function () {
                            $(".js-no-agents").remove();
                            $(this).removeClass("add").addClass("remove").find("i").removeClass("icon-circle-arrow-right").addClass("icon-remove-sign").end().parent(".tag").appendTo("#routingAgents");
                            if ($(".source > span:visible").length == 0) {
                                $(".source").hide();
                                $("#filter").val("");
                            };
                            $(".modal[data-title='Lead Routing']").find(".btn-submit").prop("disabled", false);
                        });

                        $(document).on('click', ".remove", function () {
                            var mode = $(".modal[data-title='Lead Routing']").find('[name="RoutingMode"]').val();


                            if ((mode == 0) || (mode == 2)) {
                                $(this).removeClass("remove").addClass("add").find("i").removeClass("icon-remove-sign").addClass("icon-circle-arrow-right").end().parent(".tag").appendTo(".source").hide();
                            }
                            else {
                                $(".source").show();
                                $(this).removeClass("remove").addClass("add").find("i").removeClass("icon-remove-sign").addClass("icon-circle-arrow-right").end().parent(".tag").appendTo(".source").show();
                            }
                            if ($(".routing > span").length == 0) {

                                var noAgentsOrTeams = (mode == 0) ? '<p class="js-no-agents">no agents</p>' : '<p class="js-no-agents">no teams</p>';
                                $(".routing").append(noAgentsOrTeams);

                                if ($(".iButton-icons").attr("value") != "false") {
                                    $(".modal[data-title='Lead Routing']").find(".btn-submit").prop("disabled", true);
                                }
                            }
                        });

                    } //end event bindings
                    //lookupAgentOrTeam - array of  Key, Value pairs
                    //routingAgentOrTeam - array of {Id..Name...} objects



                    if ((data.routing.RoutingMode == 0) || (data.routing.RoutingMode == 2)) {
                        modal.find(".routing-mode").html("Add agents to routing agent list:");
                        modal.find(".source-mode").html("Routing Agent List:");
                        api.getAgents(function (agents) {
                            var routingAgentList = [];
                            if (data.routing.RoutingAgentList.length > 0) {

                                $.each(data.routing.RoutingAgentList, function (i, id) {
                                    var agent = agents.filter(function (ele) {
                                        return ele.Key == id;
                                    });
                                    if (agent.length) {
                                        routingAgentList.push({ "Id": agent[0].Key, "Name": agent[0].Value });
                                    }
                                });
                            }
                            setRouting(agents, routingAgentList, 0);
                        });
                    } else if (data.routing.RoutingMode == 1) {
                        modal.find(".routing-mode").html("Add teams to routing team list:");
                        modal.find(".source-mode").html("Routing Team List:");
                        api.getTeams(function (response) {
                            var teams = [];
                            if (response.Status) {
                                teams = response.Data.teams || [];
                                $.each(teams, function (ind, ele) {
                                    ele["Key"] = ele.IdTeam;
                                    ele["Value"] = ele.Name;
                                });
                            }
                            var routingTeamList = [];
                            if (data.routing.RoutingAgentList.length > 0) {

                                $.each(data.routing.RoutingAgentList, function (i, id) {
                                    var team = teams.filter(function (ele) {
                                        return ele.IdTeam == id;
                                    });

                                    if (team.length) {
                                        routingTeamList.push({ "Id": team[0].IdTeam, "Name": team[0].Name });
                                    }
                                });
                            }

                            setRouting(teams, routingTeamList, 1);
                            modal.find("div.source").show();
                        });
                    }
                    modal.modal("show");

                });
            },
            loadPortfolioUsers: function (modal, offset) {
                //TODO: need to pass pagination calculation and use it in template
                api.getPortfolioUsers({ recordoffset: offset }, function (result) {
                    var users = result.Data.Users || [];
                    $.each(users, function (ind, ele) {
                        ele["LeadDetailLinkTarget"] = api.getViewCache("addon").getLeadDetailLinkTarget();
                    });
                    var showUsers = result.Data.TotalCount.length === 0 ? false : true;
                    var template = "#tpl_portfolio_users";
                    var html = Mustache.render($(template).html(), { User: users, showUsers: showUsers });
                    modal.find("#myPortfolioUsers").html(html);
                    modal.find(".tip").tooltip();
                    //make sure the pagination is disabled for first and last pages 

                    if (result.Data.FirstPage) {
                        modal.find(".pagination-prev").addClass("disabled");
                    } else {
                        modal.find(".pagination-prev").removeClass("disabled");
                    }

                    if (result.Data.LastPage) {
                        modal.find(".pagination-next").addClass("disabled");
                    } else {
                        modal.find(".pagination-next").removeClass("disabled");
                    }
                });
            },
            showMyPortfolioUsers: function () {
                var oTable = this.$("#myLeads table").DataTable();
                var modal = UIManager.loadModal(
                        "modal-portfolio-users",
                        {},
                        {},
                        function (formData, modalComplete) {
                            modal.modal("hide");
                            oTable.ajax.reload();
                        });
                //binding events for the first time
                if (!modal.loaded) {

                    var pagination = function () {
                        var pageoffset = 0;
                        function nextPage() {
                            pageoffset += 10;
                            return pageoffset;
                        }

                        function prevPage() {
                            pageoffset -= 10;
                            return pageoffset;
                        }

                        function reset() {
                            pageoffset = 0;
                            return pageoffset;
                        }

                        return {
                            nextPage: nextPage,
                            prevPage: prevPage,
                            reset: reset
                        };
                    } ();

                    modal.pagination = pagination;

                    modal.on("click", ".btn-lead-detail", this.navigateToDetail);
                    modal.on("click", ".btn_convertToLead", function (e) {
                        var targetEle = $(this);
                        var iduser = targetEle.data("user");
                        targetEle.tooltip("destroy");
                        api.convertToLead({ iduser: iduser }, function (result) {
                            if (result.Status) {
                                var idlead = result.Data.IdLead;
                                //we need to add detail button 
                                
                                var button =$("<a/>").addClass("btn btn-blue btn-lead-detail").data("id", idlead).attr("href", "/LeadDetail/" + idlead).attr("target", api.getViewCache("addon").getLeadDetailLinkTarget()).attr("style", "padding:1px 3px;");
                                button.html('<i class="icon-book"></i>');                                    
                                targetEle.parent().empty().append(button);
                                
                                $("#id_" + iduser).addClass("btn-lead-detail").data("id", idlead).attr("href", "/LeadDetail/" + idlead).attr("target", api.getViewCache("addon").getLeadDetailLinkTarget());
                                $("<i class='icon-star'></i>").insertAfter("#id_" + iduser).hide().fadeIn(600);
                            } else {
                                //ERROR - must handle properly
                                targetEle.parent().html("Error!");
                            }
                        });
                    });

                    var fnLoadPortfolioUsers = $.proxy(this.loadPortfolioUsers, this);

                    modal.on("click", ".pagination-prev", function () {
                        fnLoadPortfolioUsers(modal, pagination.prevPage());
                        if (modal.pagination.firstPage) {
                            //disable the button
                            $(this).attr("disabled", true);
                        }
                    });

                    modal.on("click", ".pagination-next", function () {
                        fnLoadPortfolioUsers(modal, pagination.nextPage());
                        if (modal.pagination.lastPage) {
                            //disable the button
                            $(this).attr("disabled", true);
                        }
                    });

                } //end binding events
                modal.modal("show");
                this.loadPortfolioUsers(modal, modal.pagination.reset());
            },
            leadsToCSV: function () {
                var modal = UIManager.loadModal('modal-csv-format',
                    { "title": "Download Format",
                        "includesStandard": "Lead's Name, Email, Phone, Lead Status, Lead Type, Date Last Active, Agent Name and Tags",
                        "includesMailing": "Lead's Name, Email, Phone, Lead Status, Lead Type, Date Last Active, Agent Name, Tags and Address",
                        "includesExtraInfoRaw": "Lead's Name, Email, Phone, Lead Status, Lead Type, Date Last Active, Agent Name, Tags and all raw data from ExtraInfo"
                    },
                    { "IdFormat": 1 },
                    function (formData, modalComplete) {
                        var format = formData["IdFormat"];
                        api.getUtilityServiceContext({}, function (data) {
                            var path = '/toCSV?format=' + format + '&type=lead&token=' + data.Token;
                            var agentid = $("#agents").find("input").select2("data").id;
                            var tagVal = $("#contactTags").find("input").select2("data").text;
                            if (agentid) {
                                path += "&idagent=" + agentid;
                            }
                            if (tagVal) {
                                path += "&tag=" + tagVal;
                            }


                            $("<iframe/>").attr({
                                src: data.ServiceUrl + path,
                                style: "visibility:hidden;display:none"
                            }).appendTo('body');
                            modal.modal("hide");
                        });
                    }, true);

                if (!modal.loaded) {
                    modal.on("change", ".uniform", function () {
                        if ($(this).val() == 10) {//mailing
                            modal.find(".standard").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                            modal.find(".raw").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                            modal.find(".mailing").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");

                        } else if ($(this).val() == 1) {
                            modal.find(".mailing").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                            modal.find(".raw").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                            modal.find(".standard").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
                        } else {
                            modal.find(".raw").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
                            modal.find(".mailing").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                            modal.find(".standard").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        }

                    });
                    modal.on("click", ".format-option", function (e) {
                        if (this.className.indexOf("mailing") > -1) {
                            modal.find(".uniform").val("10").change();
                        } else if (this.className.indexOf("standard") > -1) {
                            modal.find(".uniform").val("1").change();
                        } else {
                            modal.find(".uniform").val("20").change();
                        }
                        $.uniform.update();
                    });

                }
                modal.modal("show");

            },
            loadSelect: function () {
                var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-magic"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                var leadStatus = api.getLeadStatus();
                
                $.each(leadStatus, function (ind, ele) {
                    r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Key + '</a></li>';
                });
                var dropDownHtml = (r + '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>');
               
                return dropDownHtml;
            },
            loadAgentSelect: function (usertype) {

                var callback = function (result) {
                    result.unshift({ "Key": "unassigned", "Value": "[unassigned]" });
                    var agents = $.extend(true, [], result);
                    agents.unshift({ "Key": "", "Value": "[all]" });

                    var data = [];

                    for (var i = 0; i < agents.length; i++) {
                        data.push({ id: agents[i].Key, text: agents[i].Value });
                    }
                    $("#myLeads .table-header").find("#agents > input").select2({ data: data, placeholder: "Select Agent" });

                    //api.getViewCache("agentIdUser") is either unassigned or logged agent iduser (for allowAgentAccessBrokerContacts)
                    $("#agents").find("input").select2("val", api.getViewCache("agentIdUser"));
                    $("#agents").find("input[type=hidden]").trigger("change");

                };
                if (usertype == "Agent" && config.allowAgentAccessBrokerContacts) {
                    api.getBrokerAgents(callback);
                } else {
                    api.getAgents(callback);
                }
            },
            navigateToDetail: function (e) {
                console.log($(e.currentTarget).attr("href"));
                if (!$(e.currentTarget).attr("href")) {
                    var id = $(e.currentTarget).data("id");
                    UIManager.navigateTo("LeadDetail", { id: id }, (api.getViewCache("addon").getLeadDetailLinkTarget() == "_blank"));
                    return false;
                }
                return true;
            },
            makeCall: function (e) {
                var phone = $(e.currentTarget).data("phone");
                var idlead = $(e.currentTarget).data("id");
                var idagent = $(e.currentTarget).data("idagent");

                api.logCall(idlead, idagent, function (result) {
                    UIManager.promptResult(result, "Add Acctivity");
                });

                mobile.makeCall(phone);
            },
            reassignMultipleLeads: function () {
                var myTable = $("#myLeads table").DataTable();

                var callback = $.proxy(function () {
                    api.setViewCache("selectedLeads", []);
                    this.updateCount();
                }, this);
                var leadcount = api.getViewCache("selectedLeads").length;
                api.getAgents(function (agents) {
                    modal = UIManager.loadModal(
                            "modal-reassign",
                            { "title": "Reassign Leads", "agents": agents, adminMode: (api.getUserType() == "Broker") },
                            { "idagent": "", Comments: "" },
                            function (formData, modalComplete) {
                                for (var i = 0; i < leadcount; i++) {
                                    var rowind = api.getViewCache("selectedLeads")[i]["ind"];
                                    var idlead = api.getViewCache("selectedLeads")[i]["id"];
                                    (function (rowind, idlead, leadcount) {
                                        api.reassignLead(idlead, $.extend({}, formData, { "ShouldNotifyAgentByEmail": $(".notification").prop("checked") ? "Y" : "N" }), function (result) {
                                            modalComplete(result);
                                            if (result.Status) {
                                                var aData = result.Data.lead;
                                                aData["LeadType"] = paddingWithZeros(aData["LeadType"]);
                                                if (config.enableGTS) {
                                                    aData["AgentCount"] = 0;
                                                    try {

                                                        if (aData["ExtraInfo"]) {
                                                            var extraInfo = JSON.parse(aData["ExtraInfo"]);
                                                            var extraInfoOther = $.grep(extraInfo, function (o) {
                                                                return o.control == "other";
                                                            });
                                                            var agentcount = extraInfoOther.filter(function (o) {
                                                                return o.othername.toLowerCase() == "agents";
                                                            });
                                                            if (agentcount.length > 0) {
                                                                aData["AgentCount"] = parseInt(agentcount[0].othervalue);
                                                            }
                                                        }

                                                    } catch (ex) {

                                                    }
                                                }
                                                myTable.row(rowind).data(aData).draw();

                                            }

                                        });
                                        if (i == leadcount - 1) {
                                            $(".icheck").prop("checked", false).trigger("change");
                                            $("#btn_checkAll").prop("checked", false).trigger("change");
                                            callback();
                                        }
                                    })(rowind, idlead, leadcount);
                                }
                            }).modal("show");
                    modal.find(".notification").iCheck("check");
                });
            },
            processActivity: function (e) {
                // to pass the parameters we use we must find out the target of the event 
                // only then we will be able to look for the associated with that target object
                // data         
                var ele = e.currentTarget;
                var idlead = $(ele).closest(".btn-group").data("idlead");
                var activitytype = $(ele).data("type");
                var idagent = $(ele).closest(".btn-group").data("idagent");
                var nRow = $(ele).closest("tr")[0];
                var context = {};
                var modal = null;
                var myTable = $("#myLeads table").DataTable();

                switch (activitytype) {

                    case ActivityTypeEnum.REASSIGNLEAD:
                        api.getAgents(function (agents) {
                            modal = UIManager.loadModal(
                            "modal-reassign",
                            { "title": "Reassign Leads", "agents": agents, adminMode: (api.getUserType() == "Broker") },
                            { "idagent": idagent, Comments: "" },
                            function (formData, modalComplete) {
                                api.reassignLead(idlead, $.extend({}, formData, { "ShouldNotifyAgentByEmail": $(".notification").prop("checked") ? "Y" : "N" }), function (result) {
                                    modalComplete(result);
                                    if (result.Status) {
                                        var aData = result.Data.lead;
                                        //console.log(aData);
                                        aData["LeadType"] = paddingWithZeros(aData["LeadType"]);
                                        if (config.enableGTS) {
                                            aData["AgentCount"] = 0;
                                            try {

                                                if (aData["ExtraInfo"]) {
                                                    var extraInfo = JSON.parse(aData["ExtraInfo"]);
                                                    var extraInfoOther = $.grep(extraInfo, function (o) {
                                                        return o.control == "other";
                                                    });
                                                    var agentcount = extraInfoOther.filter(function (o) {
                                                        return o.othername.toLowerCase() == "agents";
                                                    });
                                                    if (agentcount.length > 0) {
                                                        aData["AgentCount"] = parseInt(agentcount[0].othervalue);
                                                    }
                                                }

                                            } catch (ex) {

                                            }
                                        }

                                        myTable.row(nRow).data(aData).draw();
                                    }

                                });
                            }).modal("show");
                            modal.find(".notification").iCheck("check");
                        });
                        break;
                    case ActivityTypeEnum.ADDNOTE:
                        context = { title: 'Add Notes', commentsLabel: "Notes", showActivityTypeDropdown: false };
                        break;
                    default:
                        context = { title: 'Add Activity',
                            commentsLabel: "Comments",
                            showActivityTypeDropdown: { ActivityTypeList: api.getActivityType().filter(function (activity) {
                                return (activity.Value != ActivityTypeEnum.REASSIGNLEAD &&
                                    activity.Value != ActivityTypeEnum.ADDNOTE &&
                                    activity.Value != ActivityTypeEnum.STATUSCHANGED &&
                                    activity.Value < 1000);
                            })
                            }
                        };
                        break;
                }
                if (activitytype != ActivityTypeEnum.REASSIGNLEAD) {
                    api.getLeadChildContacts({ idlead: idlead }, function (response) {

                        var showChildContacts = false;
                        if (response.Status) {
                            var data = response.Data.childContacts;
                            if (data) {
                                showChildContacts = data.length > 0 && activitytype != ActivityTypeEnum.ADDNOTE && config.enableGTS;
                            }

                            context = $.extend(context, { childContacts: data, showChildContacts: showChildContacts });
                            if (config.enableGTS) {
                                context = $.extend(context, { products: ["Xcelerate", "Affinity"], showProducts: config.enableGTS });
                            }
                            modal = UIManager.loadModal(
                            'modal-activity',
                            context,
                            { "activitytype": activitytype },
                            function (formData, modalComplete) {
                                api.addLeadActivity(idlead, idagent, formData, function (result) {
                                    modalComplete(result);
                                    if (result.Status) {
                                        var aData = result.Data.lead;
                                        aData["LeadType"] = paddingWithZeros(aData["LeadType"]);
                                        if (config.enableGTS) {
                                            aData["AgentCount"] = 0;
                                            try {

                                                if (aData["ExtraInfo"]) {
                                                    var extraInfo = JSON.parse(aData["ExtraInfo"]);
                                                    var extraInfoOther = $.grep(extraInfo, function (o) {
                                                        return o.control == "other";
                                                    });
                                                    var agentcount = extraInfoOther.filter(function (o) {
                                                        return o.othername.toLowerCase() == "agents";
                                                    });
                                                    if (agentcount.length > 0) {
                                                        aData["AgentCount"] = parseInt(agentcount[0].othervalue);
                                                    }
                                                }

                                            } catch (ex) {

                                            }
                                        }
                                        myTable.row(nRow).data(aData).draw();
                                    }

                                });
                            }, true);

                            if (config.enableGTS) {
                                modal.find("#gtsproducts").hide();
                                modal.on("change", "[name='activitytype']", function (e) {
                                    if ($(this).val() >= 100) {

                                        modal.find("#gtsproducts").show();
                                        modal.find("[name='idrecord']").val("Affinity").change();
                                    } else {
                                        modal.find("#gtsproducts").hide();
                                    }
                                });
                            }
                            modal.modal("show");
                        }
                    });
                }

            },
            processLead: function () {
                var callback = function (formData, response) {
                    if (response.Status) {
                        setTimeout(function () { UIManager.navigateTo("LeadDetail", { id: response.Data.lead.IdLead }); }, 500);
                    }
                };
                contactManager.showAddContactEditor({ "idParentContact": 0, "LeadMode": true, "adminMode": api.getUserType() == "Broker", "enableGTS": config.enableGTS }, callback);
            },
            editContact: function (e) {
                if (contactManager.getState() != null) return;
                contactManager.open($(e.currentTarget), true);

                var nRow = $(e.currentTarget).closest("tr")[0];
                var lead = $("#myLeads table").DataTable().row(nRow).data();
                var callback = function (formData, response) {
                    var aData = response.Data.lead;
                    aData.EmailVerified = aData.ContactFlag && aData.ContactFlag.indexOf("EmailVerified") > -1;
                    aData.PhoneVerified = aData.ContactFlag && aData.ContactFlag.indexOf("PhoneVerified") > -1;
                    //console.log(aData);

                    var newTagList = formData.Tag.split(",");
                    var ind = api.getViewCache("tags").length;
                    $.each(newTagList, function (i, e) {
                        if ($.inArray(e, api.getViewCache("tags")) == -1) {
                            api.getViewCache("tags").push({ Key: e.toUpperCase(), Value: i });
                            ind++;
                        }
                    });

                    api.getViewCache("addon").loadContactTags($("#myLeads .table-header").find("#contactTags > input"));

                    aData["LeadType"] = paddingWithZeros(aData["LeadType"]);
                    api.getViewCache("addon").preProcessLeadEle(aData);

                    $("#myLeads table").DataTable().row(nRow).data(aData).draw();
                };
                var adminMode = (api.getUserType() == "Broker");
                contactManager.showEditLeadEditor({ idlead: lead["IdLead"], adminMode: adminMode, enableGTS: config.enableGTS }, callback);
            },
            toggleCheck: function (e) {
                var oTable = this.$("#myLeads table").DataTable();
                var eleCheck = e.currentTarget;
                var tr = $(eleCheck).closest("tr");

                var rowIndex = oTable.row(tr).index();
                var id = eleCheck.id;


                if (eleCheck.checked) {
                    api.getViewCache("selectedLeads").push({ ind: rowIndex, id: id });
                    tr.addClass("selected");
                }
                else {
                    api.setViewCache("selectedLeads", $.grep(api.getViewCache("selectedLeads"), function (value) {
                        return value.id != id;
                    }));
                    tr.removeClass("selected");
                }
                this.updateCount();
            },
            toggleCheckAll: function (e) {
                var eleCheck = e.currentTarget;
                api.setViewCache("selectedLeads", []);
                $(".icheck").prop("checked", eleCheck.checked).trigger("change");
                this.updateCount();
            },
            updateCount: function () {
                if (api.getViewCache("selectedLeads").length > 0) {
                    $("#reassign").find(".disabled").removeClass("disabled");
                    $("#reassign").show();
                    $("#deleteLead").find(".disabled").removeClass("disabled");
                    $("#deleteLead").show();

                } else {
                    $("#reassign").find(".btn").addClass("disabled");
                    $("#reassign").hide();
                    $("#deleteLead").find(".btn-red").addClass("disabled");
                    $("#deleteLead").hide();
                }
            }

        });

    });