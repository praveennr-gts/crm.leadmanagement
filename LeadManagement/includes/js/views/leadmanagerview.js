define(["mustache", "uimanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, api, mobile, config) {

    function loadRowData(nRow, aData) {
        //TODO: Refactor Into NavigateManager
        $('td:eq(0)', nRow).html('<a class="btn-lead-detail" data-id="' + aData.IdLead + '">' + aData.Name + '</a>' + (aData.IsRegistered ? ' <icon class="icon-star"></icon>' : ''));
        $('td:eq(1)', nRow).html(displayPhoneFormatter(aData.Phone));
        $('td:eq(2)', nRow).html(getKeyByValue(api.getLeadStatus(), aData.LeadStatus));
        if (aData.AgentName == "unassigned") {
            $('td:eq(4)', nRow).html('[unassigned]');
        }
        var infoContext = { ContactListingsCount: aData.ContactListingsCount, SavedListingsCount: aData.SavedListingsCount, SavedSearchesCount: aData.SavedSearchesCount };

        var infohtml = UIManager.getTemplate({ path: "misc/", template: "portfolio", data: infoContext });
        $('td:eq(5)', nRow).html(infohtml).find('.tip').tooltip();

        var actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, isMobile: false}] };
        var actionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: actionContext });
        $('td:eq(6)', nRow).html(actionhtml);
    };

    function getLatestLeadCounts() {
        //Disabled by Brian - 02/07/2013
        /*
        api.getLeadCount(function (result) {
        $(".area-top .sparkline-box div.sparkline").sparkline(result, { type: 'bar', height: '29px', barColor: '#6e97aa', barWidth: '5' });
        });
        */
    };

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.agents = [];
            this.portfolioUsers = [];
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
            "click  #btnToCSV": "leadsToCSV",
            "click #toolBar #btnShowPortfolioUsers": "showMyPortfolioUsers"
        },

        renderBrowser: function (options) {

            this.initLeadAction();
            this.initMyPortfolio();
            getLatestLeadCounts();

            this.$el.html(UIManager.getTemplate({ template: "leadmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myLeads table").dataTable({
                "bJQueryUI": false,
                "bAutoWidth": false,
                "bLengthChange": false,
                "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "sEmptyTable": "<span> No records found ...</span>"
                },
                "sPaginationType": "full_numbers",
                "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "fnServerData": function (sSource, aoData, fnCallback) {
                    api.getLeads({}, function (result) {
                        fnCallback({ "aaData": result });
                    });
                },
                "aoColumns": [
                    { "mData": "Name" },
                    { "mData": null, "sWidth": "146px" },
                    { "mData": "LeadStatus", "sWidth": "78px" },
                    { "mData": "LastActive", "sWidth": "103px" },
                    { "mData": "AgentName" },
                    { "mData": null, "sWidth": "188px" },
                    { "mData": null, "sWidth": "86px" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6] },
                    { "bSortable": false, "aTargets": [1, 5, 6] },
                    { "sClass": "center", "aTargets": [2, 5, 6] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    //We are referencing module not a view function here as we are reusing it when the row is updated
                    //for browser only
                    loadRowData(nRow, aData);
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            $("#myLeads .table-header").append('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
            $("#leadStatus").append(this.loadSelect()).find(".title").hide();

            var status = window.location.hash.substr(1);
            if (status) {
                var index = getValueByKey(api.getLeadStatus(), status);

                $("#leadStatus").find(".title").text(status).show();
                $("#leadStatus").find(".icon-magic").hide();
                $("#leadStatus").find("a").each(function () {
                    if ($(this).data("status") == index) {
                        $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    }
                });
                oTable.fnFilter(index, 2);
            }

            $("#leadStatus").on('click.toggleStatus', 'li', function (e) {
                var title = $.trim($("#leadStatus").find(".title").text());
                var status = $.trim($(this).find("a").text());
                var index = $(this).find("a").data("status");

                if (status !== title) {
                    window.location.hash = status;
                    $("#leadStatus").find(".title").text(status).show();
                    $("#leadStatus").find(".icon-magic").hide();
                    $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status == "All") {
                        history.pushState('', document.title, window.location.pathname);
                        $("#leadStatus").find(".icon-magic").show();
                        $("#leadStatus").find(".title").hide();
                    }
                    oTable.fnFilter(index, 2);
                }
            });


            $("#myLeads .table-header").append('<div id="agents" class="clearfix"><label>Agent Name:</label></div>');
            this.loadAgentSelect();

            $("#agents").on('change.toggleAgents', 'select', function (e) {
                var index = $(this).val();
                oTable.fnFilter(index, 4);
            });

            var onResize = function () { UIManager.resizeTables(oTable, [3, 4, 5, 6]); };
            $(window).bind("resize", onResize);
            onResize();

        },

        renderMobile: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "leadmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myLeads table").dataTable({
                "bJQueryUI": false,
                "bAutoWidth": false,
                "bLengthChange": false,
                "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "sEmptyTable": "<span> No records found ...</span>"
                },
                "sPaginationType": "full_numbers",
                "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "fnServerData": function (sSource, aoData, fnCallback) {
                    api.getLeads({}, function (result) {
                        fnCallback({ "aaData": result });
                    });
                },
                "aoColumns": [
                    { "mData": "Name" },
                    { "mData": null, "sWidth": "164px" },
                    { "mData": "LeadStatus", "sWidth": "78px" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1] },
                    { "bSortable": false, "aTargets": [1] },
                    { "bVisible": false, "aTargets": [2] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    $('td:eq(0)', nRow).html('<a class="btn-lead-detail" data-id="' + aData.IdLead + '">' + aData.Name + '</a>');
                    var mobileActionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, phone: aData.Phone, isMobile: true}] };
                    var mobileactionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: mobileActionContext });
                    $('td:eq(1)', nRow).html(mobileactionhtml);
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });
            var title = (config.allowChildContactsPerAccount) ? "Add Account" : "Add Lead";
            UIManager.loadModal('modal-lead', { "title": title, "leadstatus": api.getLeadStatus() });

            $("#myLeads .table-header").append('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
            $("#leadStatus").append(this.loadSelect()).find(".title").hide();

            var status = options.status;
            if (status) {
                var index = getValueByKey(api.getLeadStatus(), status);

                $("#leadStatus").find(".title").text(status).show();
                $("#leadStatus").find(".icon-magic").hide();
                $("#leadStatus").find("a").each(function () {
                    if ($(this).data("status") == index) {
                        $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    }
                });
                oTable.fnFilter(index, 2);
            }

            $("#leadStatus").on('click.toggleStatus', 'li', function (e) {
                var title = $.trim($("#leadStatus").find(".title").text());
                var status = $.trim($(this).find("a").text());
                var index = $(this).find("a").data("status");

                if (status !== title) {
                    $("#leadStatus").find(".title").text(status).show();
                    $("#leadStatus").find(".icon-magic").hide();
                    $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status == "All") {
                        $("#leadStatus").find(".icon-magic").show();
                        $("#leadStatus").find(".title").hide();
                    }
                    oTable.fnFilter(index, 2);
                }
            });

        },
        loadPortfolioUsers: function (modal, offset) {
            //TODO: need to pass pagination calculation and use it in template
            api.getPortfolioUsers({ recordoffset: offset }, function (result) {
                var users = result.Data.Users || [];
                var showUsers = result.Data.TotalCount.length == 0 ? false : true;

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
        initMyPortfolio: function () {
            var modal = UIManager.loadModal('modal-portfolio-users', {});

            var pagination = new function () {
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
            };

            modal.pagination = pagination;

            modal.on("click", ".btn-lead-detail", this.navigateToDetail);
            modal.on("click", ".btn_convertToLead", function (e) {
                var iduser = $(this).data("user");
                $(e.target).closest(".tip").tooltip("destroy");

                api.convertToLead({ iduser: iduser }, function (result) {
                    if (result.Status) {
                        var idlead = result.Data.IdLead;
                        //console.log(idlead);
                        //we need to disable button,
                        $(e.target).parent().remove();
                        $("#id_" + iduser).addClass("btn-lead-detail").data("id", idlead);
                        $("<i class='icon-star'></i>").insertAfter("#id_" + iduser).hide().fadeIn(600);
                    } else {
                        //ERROR - must handle properly
                        $(e.target).parent().html("Error!");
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
        },

        showMyPortfolioUsers: function (e) {
            var modal = UIManager.getModal(
                        "modal-portfolio-users",
                        {},
                        function (formData, modalComplete) {
                            modal.modal("hide");
                        }).modal("show");

            this.loadPortfolioUsers(modal, modal.pagination.reset());
        },

        leadsToCSV: function (e) {
            //TODO - how to make sure its only one iframe appended (for iphone)
            $("<iframe/>").attr({
                src: api.leadsToCSV(),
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
            $.each(api.getLeadStatus(), function (ind, ele) {
                r += '<li><a data-status="' + ele.Value + '"><i class="icon-check-empty"></i>' + ele.Key + '</a></li>';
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
            UIManager.navigateTo("LeadDetail", { id: id });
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
                var title = config.allowChildContactsPerAccount ? "Reassign Account" : "Reassign Lead";
                UIManager.loadModal('modal-reassign', { "title": title, "agents": agents });
            });
            var title = (config.allowChildContactsPerAccount) ? "Add Account" : "Add Lead";
            UIManager.loadModal('modal-lead', { "title": title, "leadstatus": api.getLeadStatus() });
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
            var myTable = $("#myLeads table").dataTable();

            switch (activitytype) {

                case ActivityTypeEnum.REASSIGNLEAD:
                    modal = UIManager.getModal(
                        "modal-reassign",
                        { "idagent": idagent, Comments: "" },
                        function (formData, modalComplete) {
                            api.reassignLead(idlead, formData, function (result) {
                                modalComplete(result);

                                var aData = result.Data;
                                myTable.fnUpdate(aData, nRow);
                                loadRowData(nRow, aData);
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
                                myTable.fnUpdate(aData, nRow);
                                loadRowData(nRow, aData);
                            });
                        }).modal("show");
            });

        },

        processLead: function () {
            var myTable = $("#myLeads table").dataTable();
            var modal = UIManager.getModal(
                    'modal-lead',
                    { "Name": "", "Email": "", "Phone": "", "Comments": "", "LastActive": getTodayDate(), "LeadStatus": api.getLeadStatus()[0].Value },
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