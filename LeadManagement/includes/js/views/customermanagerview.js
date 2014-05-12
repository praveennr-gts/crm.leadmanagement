define(["mustache", "uimanager", "api", "mobile", "backbone"], function (Mustache, UIManager, api, mobile) {

    function loadRowData(nRow, aData) {
        //TODO: Refactor Into NavigateManager
        $('td:eq(0)', nRow).html('<a class="btn-lead-detail" data-id="' + aData.IdLead + '">' + aData.Name + '</a>' + (aData.IsRegistered ? ' <icon class="icon-star"></icon>' : ''));
        $('td:eq(1)', nRow).html(displayPhoneFormatter(aData.Phone));
        if (aData.AgentName == "unassigned") {
            $('td:eq(4)', nRow).html('[unassigned]');
        }
        var actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, isMobile: false}] };
        var actionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: actionContext });
        $('td:eq(5)', nRow).html(actionhtml);
    };

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.agents = [];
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
            "click .btn-call-mobile": "makeCall",
            "click  #btnToCSV": "leadsToCSV"
        },

        renderBrowser: function (options) {

            this.initLeadAction();

            this.$el.html(UIManager.getTemplate({ template: "customermanager", data: options }));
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
                    api.getLeads({mode:2}, function (result) {
                        callback({ "data": result });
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

            $("#myLeads .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myLeads .table-header").append('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
            $("#leadStatus").append(this.loadSelect()).find(".title").hide();
            $("#myLeads .table-header").append('<div id="agents" class="clearfix"><label>Agent Name:</label></div>');
            this.loadAgentSelect();

            var status = window.location.hash.substr(1);
            if (status) {
                $("#leadStatus").find(".title").text(status).show();
                $("#leadStatus").find(".icon-magic").hide();
                $("#leadStatus").find("a").each(function () {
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

            $("#leadStatus").on('click.toggleStatus', 'li', function (e) {
                var title = $.trim($("#leadStatus").find(".title").text());
                var status = $(this).find("a").data("status");

                if (status !== title) {
                    window.location.hash = status;
                    $("#leadStatus").find(".title").text(status).show();
                    $("#leadStatus").find(".icon-magic").hide();
                    $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status == "") {
                        history.pushState('', document.title, window.location.pathname);
                        $("#leadStatus").find(".icon-magic").show();
                        $("#leadStatus").find(".title").hide();
                    }
                    oTable.column(2).search(status).draw();
                }
            });

            $("#agents").on('change.toggleAgents', 'select', function (e) {
                oTable.column(4).search(this.value).draw();
            });

            var onResize = function () { UIManager.resizeTables(oTable, [3, 4, 5]); };
            $(window).bind("resize", onResize);
            onResize();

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
                    api.getLeads({mode:2}, function (result) {
                        callback({ "data": result });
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
            UIManager.loadModal('modal-lead', { "title": "Add Customer", "leadstatus": api.getLeadStatus(2) });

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

            $("#leadStatus").on('click.toggleStatus', 'li', function (e) {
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

        leadsToCSV: function (e) {
            //TODO - how to make sure its only one iframe appended (for iphone)
            $("<iframe/>").attr({
                src: api.leadsToCSV(2),
                style: "visibility:hidden;display:none"
            }).appendTo('body');
            /*            
            api.leadsToCSV({}, function (result) {
            if (result != "") {
            var uri = 'data:application/csv;charset=UTF-8,' + encodeURIComponent(result);
            var iframe = 
            }
            });
            */
        },

        loadSelect: function () {
            var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-magic"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
            $.each(api.getLeadStatus(2), function (ind, ele) {
                r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Key + '</a></li>';
            });
            return r + '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';
        },

        loadAgentSelect: function () {
            this.getAgentsWithCallback(function (agents) {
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
            var id = $(e.target).data("id");
            UIManager.navigateTo("CustomerDetail", { id: id });
        },

        getAgentsWithCallback: function (callback) {
            if (this.agents) {
                callback(this.agents);
            } else {
                api.getAgents($.proxy(function (result) {
                    this.agents = result;
                    callback(this.agents);
                }, this));
            }

        },

        initLeadAction: function () {
            this.getAgentsWithCallback(function (agents) {
                UIManager.loadModal('modal-reassign', { "title": "Reassign Leads", "agents": agents });
            });
            UIManager.loadModal('modal-lead', { "title": "Add Customer", "leadstatus": api.getLeadStatus(2), "hideLeadType": true });
        },

        makeCall: function (e) {
            var phone = $(e.target).data("phone");
            var idlead = $(e.target).data("id");
            var idagent = $(e.target).data("idagent");

            api.logCall(idlead, idagent, function (result) {
                UIManager.promptResult(result, "Add Acctivity");
            });

            mobile.makeCall(phone);
        },

        processActivity: function (e) {
            // to pass the parameters we use we must find out the target of the event 
            // only then we will be able to look for the associated with that target object
            // data         
            var ele = e.target;
            var idlead = $(ele).closest(".btn-group").data("idlead");
            var activitytype = $(ele).data("type");
            var idagent = $(ele).closest(".btn-group").data("idagent");
            var nRow = $(ele).closest("tr")[0];
            var context = {};
            var modal = null;
            var myTable = $("#myLeads table").DataTable();

            switch (activitytype) {

                case ActivityTypeEnum.REASSIGNLEAD:
                    modal = UIManager.getModal(
                        "modal-reassign",
                        { "idagent": idagent, Comments: "" },
                        function (formData, modalComplete) {
                            api.reassignLead(idlead, formData, function (result) {
                                modalComplete(result);

                                var aData = result.Data;
                                myTable.row(nRow).data(aData).draw();
                                //loadRowData(nRow, aData);
                            });
                        }).modal("show");
                    break;
                case ActivityTypeEnum.ADDNOTE:
                    context = { title: 'Add Notes', commentsLabel: "Notes", showActivityTypeDropdown: false };
                    break;
                default:
                    context = { title: 'Add Activity', commentsLabel: "Comments", showActivityTypeDropdown: true };
                    break;
            }
            api.getLeadChildContacts({ idlead: idlead }, function (data) {
                var showChildContacts = false;
                if (data || data.Data) {
                    showChildContacts = (data.Data.length > 0) && (activitytype == ActivityTypeEnum.EMAILSENT || activitytype == ActivityTypeEnum.CALLED);
                }
                context = $.extend(context, { childContacts: data.Data, showChildContacts: showChildContacts });
                //console.log(context);
                modal = modal || UIManager.loadModal(
                        'modal-activity',
                        context,
                        { "activitytype": activitytype },
                        function (formData, modalComplete) {
                            api.addLeadActivity(idlead, idagent, formData, function (result) {
                                modalComplete(result);
                                var aData = result.Data;
                                myTable.row(nRow).data(aData).draw();
                                //loadRowData(nRow, aData);
                            });
                        }).modal("show");
            });

        },

        processLead: function () {
            var myTable = $("#myLeads table").dataTable();
            var modal = UIManager.getModal(
                    'modal-lead',
                    { "Name": "", "Email": "", "Phone": "", "Comments": "", "LastActive": getTodayDate(), "LeadStatus": api.getLeadStatus(2)[0].Value },
                    function (formData, modalComplete) {
                        api.createLead(formData, function (result) {
                            modalComplete(result);
                            var aData = result.Data;
                            myTable.fnAddData(aData);
                            $(".box-header .box-toolbar .label-green").html(parseInt($(".box-header .box-toolbar .label-green").html()) + 1);
                            getLatestLeadCounts();
                        });
                    });

            modal.modal("show");
        }



    });

});