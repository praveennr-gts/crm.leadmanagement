define(["uimanager", "api","config", "mobile", "backbone"], function (UIManager, api,config, mobile) {

    function loadRowData(nRow, aData) {
        //TODO: Refactor Into NavigateManager
        $('td:eq(0)', nRow).html('<a class="btn-lead-detail" data-id="' + aData.IdLead + '">' + aData.Name + '</a>' + (aData.IsRegistered ? ' <icon class="icon-star"></icon>' : ''));
        $('td:eq(1)', nRow).html(displayPhoneFormatter(aData.Phone));

        var actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, isMobile: false}] };
        var actionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: actionContext });
        $('td:eq(5)', nRow).html(actionhtml);
    }

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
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
            "click #toolBar #btnAdd": "processLead",
            "click #myLeads .activity": "processActivity",
            "click .btn-lead-detail": "navigateToDetail",
            "click .btn-call-mobile": "makeCall"
        },

        renderBrowser: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "customermanager", data: options }));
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
                        callback({ "data": result.Data.leads });
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": null, "width": "146px" },
                    { "data": "LeadStatusName", "width": "78px" },
                    { "data": "LastActive", "width": "103px" },
                    { "data": "AgentName" },
                    { "data": null },
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1, 5] },
                    { "className": "center", "targets": [2, 5] }
                ],
                "rowCallback": function (nRow, aData) {
                    //We are referencing module not a view function here as we are reusing it when the row is updated
                    //for browser only
                    loadRowData(nRow, aData);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });
            $(".dataTables_length select").uniform();

            $("#myLeads .table-header").addClass("clearfix");
            $("#myLeads .dataTables_length").before('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myLeads .dataTables_length").before('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
            $("#leadStatus").append(this.loadSelect()).find(".title").hide();
            $("#myLeads .dataTables_length").before('<div id="agents" class="clearfix"><label>Agent:</label></div>');
            this.loadAgentSelect();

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

            $("#tableFilter").on('keyup change', 'input', function () {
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
                    oTable.column(2).search(status).draw();
                }
            });

            $("#agents").on('change.toggleAgents', 'select', function () {
                oTable.column(4).search(this.value).draw();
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

            $("#tableFilter").on('keyup change', 'input', function () {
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

        /*leadsToCSV: function () {
        var modal = UIManager.loadModal('modal-csv-format',
        { "title": "Download Format" },
        { "IdFormat": 1 },
        function (formData, modalComplete) {
        var format = formData["IdFormat"];
        api.getUtilityServiceContext({}, function (data) {
        $("<iframe/>").attr({
        src: data.ServiceUrl + '/toCSV?format=' + format + '&type=customer&token=' + data.Token,
        style: "visibility:hidden;display:none"
        }).appendTo('body');
        modal.modal("hide");
        });
        }, true);

        if (!modal.loaded) {
        modal.on("change", ".uniform", function () {
        if ($(this).val() == 10) {//mailing
        modal.find(".standard").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
        modal.find(".mailing").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
        } else {
        modal.find(".mailing").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
        modal.find(".standard").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
        }

        });
        modal.on("click", ".format-option", function (e) {
        if (this.className.indexOf("mailing") > -1) {
        modal.find(".uniform").val("10").change();
        } else {
        modal.find(".uniform").val("1").change();
        }
        $.uniform.update();
        });

        }
        modal.modal("show");

        },*/
        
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
            UIManager.navigateTo("CustomerDetail", { id: id }, e.ctrlKey);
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
                                    if(result.Status) {
                                        var aData = result.Data.lead;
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
                        //console.log(context);
                        modal = UIManager.loadModal(
                        'modal-activity',
                        context,
                        { "activitytype": activitytype },
                        function (formData, modalComplete) {
                            api.addLeadActivity(idlead, idagent, formData, function (responsedata) {
                                modalComplete(responsedata);
                                if (responsedata.Status) {
                                    var aData = responsedata.Data.lead;
                                    myTable.row(nRow).data(aData).draw();
                                    //loadRowData(nRow, aData);
                                }
                               
                                
                            });
                        }).modal("show");
                    }
                    
                });
            }

        },

        processLead: function () {
            var myTable = $("#myLeads table").dataTable();
            api.getBrokerAgents(function (data) {
                var modal = UIManager.loadModal(
                    'modal-lead',
                    { "title": "Add Customer", "leadstatus": api.getLeadStatus(2), "leadtype": api.getLeadType(), showAgents: { agents: data} },
                    { idagent: "", "Name": "", "Email": "", "Phone": "", "Comments": "", "LastActive": getTodayDate(), "LeadStatus": api.getLeadStatus(2)[0].Value, "LeadType": api.getLeadType()[0].Value },
                    function (formData, modalComplete) {
                        api.createLead(formData, function (result) {
                            modalComplete(result);
                            var aData = result.Data;
                            myTable.fnAddData(aData);
                            $(".box-header .box-toolbar .label-green").html(parseInt($(".box-header .box-toolbar .label-green").html()) + 1);
                        });
                    });

                modal.modal("show");

            });

        }



    });

});