define(["mustache", "uimanager", "addonmanager", "api", "modals/contact-manager", "config", "mobile", "backbone"], function (Mustache, UIManager, AddonManager, api, contactManager, config, mobile) {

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
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }

            return this;
        },

        events: {

            "click #myLeads .activity": "processActivity",
            "click .btn-lead-detail": "navigateToDetail",
            "click .btn-call-mobile": "makeCall",
            "click #myLeads .edit": "editContact",
            "click #btn_addVendor": "addVendor"
        },

        renderBrowser: function (options) {
            var type = options.id || "Customer";
            api.setViewCache("type", type);

            if (type == "Vendor") {
                this.$el.html(UIManager.getTemplate({ template: "vendormanager", data: options }));
            } else {
                this.$el.html(UIManager.getTemplate({ template: "customermanager", data: options }));
            }

            UIManager.formatView(this);

            var oTable = this.$("#myLeads table").DataTable({
                "autoWidth": false,
                "lengthChange": true,
                "lengthMenu": [[10, 20, 50, -1], [10, 20, 50, "All"]],
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\"l>t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getLeads({ mode: 2 }, function (result) {
                        var leads = $.each(result.Data.leads, function (ind, ele) {
                            ele.LeadType = paddingWithZeros(ele.LeadType);
                        });
                        callback({ "data": leads });
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": null, "width": "146px" },
                    { "data": "LeadStatusName", "width": "78px" },
                    { "data": "LastActive", "width": "103px" },
                    { "data": "AgentName" },
                    { "data": null },
                    { "data": "Tag" },
                    { "data": "LeadType" },
                    { "data": "Flag" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1, 5] },
                    { "className": "center", "targets": [2, 5] }
                ],
                "rowCallback": function (nRow, aData) {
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
                                var matches = found[0].Value.match(/\b(\w)/g);
                                var acronym = matches.join('');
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
                            var m = t.match(/\b(\w)/g);
                            var tagacronym = m.length>1?m.join(''):t.toUpperCase();
                            displayPredefinedTags.push({ Value: t, ShortValue: tagacronym.toUpperCase() });
                        });
                        $.each(displayPredefinedTags, function (i, pt) {
                            tag += " <label class='tip label label-default' title='" + pt.Value + "'>" + pt.ShortValue + "</label> ";
                        });
                    }
                    var detailurl = (type == "Vendor" ? "/VendorDetail" : "/CustomerDetail") + "/" + aData.IdLead;
                    $('td:eq(0)', nRow).html('<a href="' + detailurl + '" class="btn-lead-detail" data-type="' + type + '" data-id="' + aData.IdLead + '">' + aData.Name + flag + tag + '</a>' + (aData.IsRegistered ? ' <icon class="icon-star"></icon>' : ''));
                    $('td:eq(1)', nRow).html(displayPhoneFormatter(aData.Phone));

                    var actionContext = { row: [{ href: "javascript:void(0);", "LeadDetailLinkTarget": "_self", idlead: aData.IdLead, type: type, idagent: aData.IdAgent, isMobile: false}] };
                    var actionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: actionContext });
                    $('td:eq(5)', nRow).html(actionhtml);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });
            oTable.column(6).visible(false); //tag
            oTable.column(7).visible(false); //lead type
            oTable.column(8).visible(false); //flag

            $(".dataTables_length select").uniform();

            $("#myLeads .table-header").addClass("clearfix");
            $("#myLeads .dataTables_length").before('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            if (type == "Customer") {
                $("#myLeads .dataTables_length").before('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
                $("#leadStatus").append(this.loadSelect()).find(".title").hide();
                $("#myLeads .dataTables_length").before('<div id="agents" class="clearfix"><label>Agent:</label></div>');
                this.loadAgentSelect();

                $("#myLeads .table-header").append('<div id="Advanced"><button class="btn btn-sm btn-blue">Advanced</button></div><div id="Reset"><button class="btn btn-sm btn-blue">Reset</button></div>');
                this.loadAdvancedSearch();
            }
            if (type == "Vendor") {
                oTable.column(2).search("Vendor").draw();
            }


            var status = window.location.hash.substr(1);
            if (status) {
                $("#leadStatus").find(".title").text(status).show();
                $("#leadStatus").find(".icon-magic").hide();
                $("#leadStatus").find("a").each(function (index) {
                    if ($(this).data("status") == index) {
                        $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    }
                });
                oTable.column(2).search(status).draw();
            }

            $("#tableFilter").on('keyup', 'input', function () {
                oTable.column(0).search(this.value).draw();
            });

            $("#leadStatus").on('click.toggleStatus', 'li', function () {
                var title = $.trim($("#leadStatus").find(".title").text());
                var status = $(this).find("a").data("status");

                if (status !== title) {
                    window.location.hash = status;
                    $("#leadStatus").find(".title").text(status).show();
                    $("#leadStatus").find(".icon-magic").hide();
                    $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status === "") {
                        history.pushState('', document.title, window.location.pathname);
                        $("#leadStatus").find(".icon-magic").show();
                        $("#leadStatus").find(".title").hide();
                    }
                    console.log(status);
                    oTable.column(2).search(status).draw();
                }
            });


            $("#agents").on('change.toggleAgents', 'select', function () {
                oTable.column(4).search(this.value).draw();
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
                }
            });


            $("#contactTags").on('change', function () {
                var tagVal = $(this).select2("data").text;

                if (typeof tagVal !== "undefined") {
                    oTable.column(6).search((tagVal) ? "," + tagVal + "," : "").draw();
                }
            });

            $("#leadType").on('change', 'select', function () {
                var typeVal = $(this).find("option:selected").val();
                if (typeVal !== "") oTable.column(7).search(paddingWithZeros(typeVal)).draw(); //assume column 5 holds the data of lead type
                else oTable.column(7).search("").draw();

            });

            $("#leadFlag").on('change', 'select', function () {
                var typeVal = $(this).find("option:selected").val();
                if (typeVal !== "") oTable.column(8).search(typeVal).draw();
                else oTable.column(8).search("").draw();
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
                if ($("#agents").find("input").select2("val") !== 0) $("#agents").find("input").select2("val", 0);
                if ($("#contactTags").val() !== 0) $("#contactTags").val(0);
                if ($("#leadType").find("select").val() !== "") {
                    $("#leadType").find("select").val("");
                    $.uniform.update();
                }
                oTable.columns().search("").draw();
                oTable.search("").draw();
            });



            var onResize = function () { UIManager.resizeTables(oTable, [3, 4, 5]); };
            $(window).bind("resize", onResize);


        },

        renderMobile: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "leadmanager", data: options }));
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
                "ajax": function (data, callback, settings) {
                    api.getLeads({ mode: 2 }, function (result) {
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
                    var mobileActionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, phone: aData.Phone, isMobile: true}] };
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

                    if (status == "") {
                        $("#leadStatus").find(".icon-magic").show();
                        $("#leadStatus").find(".title").hide();
                    }
                    oTable.column(1).search(status).draw();
                }
            });
        },
        loadContactTags: function ($ele) {
            api.getTags(function (data) {                    
                var temp = [];
                for (var i = 0; i < data.length; i++) {
                    temp.push({ id: i, text: data[i].Key });
                }
                temp.unshift({ id: -1, text: "[ALL]" });
                $ele.select2({ data: temp, placeholder: "Select Tag" });
            });
        },
        loadAdvancedSearch: function () {
            $("#Reset").after(Mustache.render($("#tpl_advanced").html(), { "leadtype": api.getLeadType(), "leadflag": api.getLeadFlag() }));
            $("#myLeads .table-header").find(".uniform").uniform();

            this.loadContactTags($("#myLeads .table-header").find("#contactTags > input"));
        },
        editContact: function (e) {
            if (contactManager.getState() != null) return;
            contactManager.open($(e.currentTarget), false);
            var nRow = $(e.currentTarget).closest("tr")[0];
            var lead = $("#myLeads table").DataTable().row(nRow).data();
            var callback = function (formData, response) {
                var aData = response.Data.lead;
                var newTagList = formData.Tag.split(",");
                var ind = api.getViewCache("tags").length;
                $.each(newTagList, function (i, e) {
                    if ($.inArray(e, api.getViewCache("tags")) == -1) {
                        api.getViewCache("tags").push({ Key: e.toUpperCase(), Value: i });
                        ind++;
                    }
                });
               this.loadContactTags($("#myLeads .table-header").find("#contactTags > input"));
                aData["LeadType"] = paddingWithZeros(aData["LeadType"]);
                $("#myLeads table").DataTable().row(nRow).data(aData).draw();
            };
            var adminMode = (api.getUserType() == "Broker");

            contactManager.showEditLeadEditor({ idlead: lead["IdLead"], adminMode: adminMode, enableGTS: true }, callback);
        },
        addVendor: function () {
            if (api.getViewCache("type") == "Vendor") {
                console.log(config);
                console.log('adding vendor');
                var callback = function (formData, response) {
                    if (response.Status) {
                        setTimeout(function () { UIManager.navigateTo("VendorDetail", { id: response.Data.lead.IdLead }); }, 500);
                    }
                };
                contactManager.showAddContactEditor({ "idParentContact": 0, "Vendor": true, "LeadMode": true, "adminMode": api.getUserType() == "Broker", "enableGTS": config.enableGTS }, callback);
            }
        },
        loadSelect: function () {
            var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-magic"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
            $.each(api.getLeadStatus(2), function (ind, ele) {
                r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Key + '</a></li>';
            });
            return r + '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';
        },

        loadAgentSelect: function () {
            api.getBrokerAgents(function (agents) {
                var r = '<select class="chzn-select">';
                $.each(agents, function (ind, ele) {
                    r += '<option value="' + ele.Value + '">' + ele.Value + '</option>';
                });
                $("#agents").append(r + '<option value="">All</option></select>');
                $("#agents").find("select.chzn-select").select2();
                $("#agents").find("select.chzn-select").select2("val", "");
            });
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            var type = $(e.currentTarget).data("type");
            if (e.ctrlKey && !config.isMobile) return false;
            var detailView = (type == "Vendor") ? "VendorDetail" : "CustomerDetail";
            UIManager.navigateTo(detailView, { id: id }, e.ctrlKey);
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
                    api.getBrokerAgents(function (agents) {
                        modal = UIManager.loadModal(
                            "modal-reassign",
                            { "title": "Reassign Leads", "agents": agents, adminMode: (api.getUserType() == "Broker") },
                            { "idagent": idagent, Comments: "" },
                            function (formData, modalComplete) {
                                api.reassignLead(idlead, $.extend({}, formData, { "ShouldNotifyAgentByEmail": $(".notification").prop("checked") ? "Y" : "N" }), function (result) {
                                    modalComplete(result);
                                    if (result.Status) {
                                        var aData = result.Data.lead;
                                        aData["LeadType"] = paddingWithZeros(aData["LeadType"]);
                                        myTable.row(nRow).data(aData).draw();
                                        //loadRowData(nRow, aData);   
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
                                    activity.Value >= 2000 &&
                                    activity.Value <= 3000);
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
                            showChildContacts = (data.length > 0) && (activitytype != ActivityTypeEnum.ADDNOTE) && config.enableGTS;
                        }
                        context = $.extend(context, { childContacts: data, showChildContacts: showChildContacts });

                        modal = UIManager.loadModal(
                        'modal-activity',
                        context,
                        { "activitytype": activitytype },
                        function (formData, modalComplete) {
                            api.addLeadActivity(idlead, idagent, formData, function (responsedata) {
                                modalComplete(responsedata);
                                if (responsedata.Status) {
                                    var aData = responsedata.Data.lead;
                                    aData["LeadType"] = paddingWithZeros(aData["LeadType"]);
                                    myTable.row(nRow).data(aData).draw();
                                    //loadRowData(nRow, aData);
                                }


                            });
                        }).modal("show");
                    }

                });
            }

        }


    });

});