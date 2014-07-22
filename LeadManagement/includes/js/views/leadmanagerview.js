define(["mustache", "uimanager", "api", "config", "backbone"], function (Mustache, UIManager, api, config) {
    function loadRowData(nRow, aData) {
        //TODO: Refactor Into NavigateManager
        $('td:eq(0)', nRow).html('<a class="btn-lead-detail" data-id="' + aData.IdLead + '">' + aData.Name + '</a>' + (aData.IsRegistered ? ' <icon class="icon-star"></icon>' : ''));
        $('td:eq(1)', nRow).html(displayPhoneFormatter(aData.Phone));
        if (aData.AgentName == "unassigned") {
            $('td:eq(4)', nRow).html('[unassigned]');
        }

        if (!config.enableGTS) {
            var infoContext = { ContactListingsCount: aData.ContactListingsCount, SavedListingsCount: aData.SavedListingsCount, SavedSearchesCount: aData.SavedSearchesCount };

            var infohtml = UIManager.getTemplate({ path: "misc/", template: "portfolio", data: infoContext });
            $('td:eq(5)', nRow).html(infohtml).find('.tip').tooltip();
        }

        var actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, isMobile: false}] };
        var actionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: actionContext });
        if (!config.enableGTS) {
            $('td:eq(6)', nRow).html(actionhtml);
        } else {
            $('td:eq(5)', nRow).html(actionhtml);
            $('td:eq(6)', nRow).remove();
        }
    }

    function getLatestLeadCounts() {
        //Disabled by Brian - 02/07/2013
        /*
        api.getLeadCount(function (result) {
        $(".area-top .sparkline-box div.sparkline").sparkline(result, { type: 'bar', height: '29px', barColor: '#6e97aa', barWidth: '5' });
        });
        */
    }

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.portfolioUsers = [];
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
            "click  #btnToCSV": "leadsToCSV",
            "click #toolBar #btnShowPortfolioUsers": "showMyPortfolioUsers",
            "click #btnLeadRouting": "setLeadRouting",
            "click #btnImportLeads": "importLeads"
        },

        importLeads: function () {
            var oTable = this.$("#myLeads table").DataTable();
            var modal = UIManager.getModal(
                        "modal-import-leads",
                        {},
                        function (formData, modalComplete) {
                            modal.modal("hide");
                            oTable.ajax.reload();
                        }).modal("show");


        },

        initImportAndConvertToLead: function () {
            var oTable = this.$("#myLeads table").DataTable();
            var modal = UIManager.loadModal('modal-import-leads', {}, {}, function (formData, modalComplete) {
                modal.modal("hide");
                oTable.ajax.reload();
            });

            modal.find(".btn-import").on("click", function () {
                var url = "http://gtscrm.gabriels.net:15100/crawl?city=" + modal.find("input[name='city']").val();
                modal.find("#importedLeads").html("<i class='icon-spinner icon-spin'></i>");

                $.ajax({
                    url: url,
                    dataType: 'jsonp'
                }).success(function (result) {
                    $.each(result, function (i, obj) {
                        var found = $.grep(api.getViewCache("leads"), function (ele) {
                            return ele.Name == obj.name;
                        });
                        if (found.length) {
                            obj.IdLead = found[0].IdLead;
                        }
                        else
                            obj.IdLead = null;
                    });
                    api.setViewCache("imported", result);
                    var template = "#tpl_imported";
                    var html = Mustache.render($(template).html(), { "Imported": result });
                    modal.find("#importedLeads").html(html).find(".tip").tooltip();
                });
            });

            modal.on("click", ".btn_lookupSource", function () {
                window.open($(this).data("href"), "_blank");
            });

            modal.on("click", ".btn_lookupLead, .btn-lead-detail", this.navigateToDetail);

            modal.on("click", ".btn_convertToLead", function (e) {
                var ele = $(this);
                var index = parseInt(ele.closest("tr").data("index"));
                var lead = api.getViewCache("imported")[index];
                console.log(lead);

                ele.closest(".tip").tooltip("destroy");
                api.importLead(lead, function (result) {
                    if (result.Status) {
                        var idlead = result.Data.IdLead;
                        console.log(idlead);
                        ele.remove();
                        $("#id_" + index).addClass("btn-lead-detail").data("id", idlead);
                        $("<i class='icon-star'></i>").insertAfter("#id_" + index).hide().fadeIn(600);
                    } else {
                        //ERROR - must handle properly
                        ele.parent().html("Error!");
                    }
                });

            });

        },

        renderBrowser: function (options) {

            this.initLeadAction();
            var showLeadRouting = !config.enableGTS && api.getUserType() == "Broker";
            if (showLeadRouting) {
                this.initLeadRouting();
            }
            var showAllPortfolioUsers = !config.enableGTS && api.getUserType() == "Broker";
            if (showAllPortfolioUsers) {
                this.initMyPortfolio();
            }
            if (config.enableGTS) {
                this.initImportAndConvertToLead();
            }
            getLatestLeadCounts();
            var data = $.extend({}, options, { showAllPortfolioUsers: showAllPortfolioUsers, showLeadRouting: showLeadRouting });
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
                    api.getLeads({}, function (result) {
                        api.setViewCache("leads", result);
                        //console.log("reloading table");
                        callback({ "data": result });

                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "Tag", "width": "146px" }, //it needs to be changed to "Tag"
                    {"data": "LeadStatusName", "width": "78px" },
                    { "data": "LastActive", "width": "103px" },
                    { "data": "AgentName" },
                    { "data": "LeadType" }, //it needs to be changed into "leadType"
                    {"data": null }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1, 5, 6] },
                    { "className": "center", "targets": [2, 5, 6] }
                ],
                "rowCallback": function (nRow, aData) {
                    //We are referencing module not a view function here as we are reusing it when the row is updated
                    //for browser only
                    //loadRowData(nRow, aData);
                    $('td:eq(0)', nRow).html('<a class="btn-lead-detail" data-id="' + aData.IdLead + '">' + aData.Name + '</a>' + (aData.IsRegistered ? ' <icon class="icon-star"></icon>' : ''));
                    $('td:eq(1)', nRow).html(displayPhoneFormatter(aData.Phone));

                    if (aData.AgentName == "unassigned") {
                        $('td:eq(4)', nRow).html('[unassigned]');
                    }

                    var actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.IdAgent, isMobile: false}] };
                    var actionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: actionContext });

                    if (!config.enableGTS) {
                        var infoContext = { ContactListingsCount: aData.ContactListingsCount, SavedListingsCount: aData.SavedListingsCount, SavedSearchesCount: aData.SavedSearchesCount };
                        var infohtml = UIManager.getTemplate({ path: "misc/", template: "portfolio", data: infoContext });

                        $('td:eq(5)', nRow).html(infohtml).find('.tip').tooltip();
                        $('td:eq(6)', nRow).html(actionhtml);
                    } else {
                        $('td:eq(5)', nRow).html(actionhtml);
                        $('td:eq(6)', nRow).remove();
                    }
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myLeads .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myLeads .table-header").append('<div id="leadStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
            $("#leadStatus").append(this.loadSelect()).find(".title").hide();

            if (options.UserDetail.UserType !== "Agent") {
                $("#myLeads .table-header").append('<div id="Agents" class="clearfix"><label>Agent:</label><input type="hidden"/></div>');
                this.loadAgentSelect();
            }

            $("#myLeads .table-header").append('<div id="Advanced"><button class="btn btn-xs btn-blue">Advanced</button></div><div id="Reset"><button class="btn btn-xs btn-blue">Reset</button></div>');
            this.loadAdvancedSearch();

            var status = window.location.hash.substr(1);
            if (status) {
                $("#leadStatus").find(".title").text(status).show();
                $("#leadStatus").find(".icon-magic").hide();
                $("#leadStatus").find("a").each(function () {
                    if ($(this).data("status") == status) {
                        $("#leadStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    }
                });
                oTable.column(2).search(status).draw();
            }

            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(0).search(this.value).draw();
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

            $("#leadStatus").on('click', 'li', function () {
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

            $("#Agents").on('change', 'input', function (e) {
                var agent = $(this).select2("data").text;
                if (e.val !== 0) oTable.column(4).search(agent).draw();
                else oTable.column(4).search("").draw();

            });

            $("#contactTags").on('change', 'input', function (e) {
                var tagVal = $(this).select2("data").text;
                if (e.val !== 0) oTable.column(1).search(tagVal).draw(); //assume column 1 holds the data of contact tag
                else oTable.column(1).search("").draw();
            });

            $("#leadType").on('change', 'select', function () {
                var typeVal = $(this).find("option:selected").val();
                if (typeVal !== "") oTable.column(5).search(typeVal).draw(); //assume column 5 holds the data of lead type
                else oTable.column(5).search("").draw();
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
                if ($("#Agents").find("input").select2("val") !== 0) $("#Agents").find("input").select2("val", 0);
                if ($("#contactTags").find("input").select2("val") !== 0) $("#contactTags").find("input").select2("val", 0);
                if ($("#leadType").find("select").val() !== "") {
                    $("#leadType").find("select").val("");
                    $.uniform.update();
                }
                oTable.columns().search("").draw();
            });

            var onResize = function () { UIManager.resizeTables(oTable, [3, 4, 5, 6]); };
            $(window).bind("resize", onResize);
        },

        renderMobile: function (options) {

            getLatestLeadCounts();
            var data = $.extend({}, options, { showAllPortfolioUsers: false, showLeadRouting: (api.getUserType() == "Broker") });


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
                    api.getLeads({}, function (result) {
                        api.setViewCache("leads", result);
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
            UIManager.loadModal('modal-lead', { "title": "Add Lead", "leadstatus": api.getLeadStatus(), "leadtype": api.getLeadType() });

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

                    if (status === "") {
                        $("#leadStatus").find(".icon-magic").show();
                        $("#leadStatus").find(".title").hide();
                    }
                    oTable.column(1).search(status).draw();
                }
            });
        },

        setLeadRouting: function () {
            api.getLeadRouting(function (data) {
                var modal = UIManager.getModal(
                    "modal-lead-routing",
                    { "RoutingMode": 0 },
                    function (formData, modalComplete) {
                        var arrAgentNames = $('#routingAgents > span').map(function (i, el) {
                            return $(el).data("id");
                        }).get();
                        var params = $.extend({}, { "RoutingAgentList": arrAgentNames.join(",") }, formData);
                        api.updateLeadRouting(params, function (result) {
                            modalComplete(result);
                        });
                    });
                var sourceListItems = modal.find("div.source");
                var routingList = modal.find("#routingAgents");
                var agents = this.agents;
                sourceListItems.hide();
                routingList.empty();
                modal.find("#filter").val("");

                var sourceContent = "";
                var routingContent = "";
                var agentList = [];

                for (var i = 0; i < data.Agents.length; i++) {
                    var agent = data.Agents[i];
                    agentList.push(agent.AgentId);
                    routingContent += "<span data-id='" + agent.AgentId + "' class='tag'><span>" + agent.AgentName + "</span><a class='remove' title='Removing tag'><i class='icon-remove-sign'></i></a></span>";
                }
                routingList.html(routingContent);

                for (var i = 0; i < agents.length; i++) {
                    var agent = agents[i];

                    if (agentList.indexOf(agent.Key) < 0) {
                        sourceContent += "<span data-id='" + agent.Key + "' class='tag'><span>" + agent.Value + "</span><a class='add' title='Adding tag'><i class='icon-circle-arrow-right'></i></a></span>";
                    }
                }
                sourceListItems.html(sourceContent);

                if (data.Agents.length == 0) {
                    modal.find(".btn-submit").prop("disabled", true);
                }
                modal.modal("show");
            });
        },

        initLeadRouting: function () {
            api.getAgents(function (agents) {
                var modal = UIManager.loadModal('modal-lead-routing', { Agents: agents });
                this.agents = agents;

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

                modal.find(".routing").droppable({ accept: ".source" }).sortable({ items: "> span" });
                modal.find(".tagsinput, .tag").disableSelection();
            });

            $(document).on('click', ".add", function () {
                $(this).removeClass("add").addClass("remove").find("i").removeClass("icon-circle-arrow-right").addClass("icon-remove-sign").end().parent(".tag").appendTo("#routingAgents");
                if ($(".source > span:visible").length == 0) {
                    $(".source").hide();
                    $("#filter").val("");
                }
                $(".modal[data-title='Lead Routing']").find(".btn-submit").prop("disabled", false);
            });

            $(document).on('click', ".remove", function () {
                $(this).removeClass("remove").addClass("add").find("i").removeClass("icon-remove-sign").addClass("icon-circle-arrow-right").end().parent(".tag").appendTo(".source").hide();
                if ($(".routing > span").length == 0) {
                    $(".modal[data-title='Lead Routing']").find(".btn-submit").prop("disabled", true);
                }
            });
        },

        loadPortfolioUsers: function (modal, offset) {
            //TODO: need to pass pagination calculation and use it in template
            api.getPortfolioUsers({ recordoffset: offset }, function (result) {
                var users = result.Data.Users || [];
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

        initMyPortfolio: function () {
            var modal = UIManager.loadModal('modal-portfolio-users', {});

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
                targetEle.closest(".tip").tooltip("destroy");
                api.convertToLead({ iduser: iduser }, function (result) {
                    if (result.Status) {
                        var idlead = result.Data.IdLead;
                        //console.log(idlead);
                        //we need to disable button,
                        targetEle.parent().remove();
                        $("#id_" + iduser).addClass("btn-lead-detail").data("id", idlead);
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
        },

        showMyPortfolioUsers: function () {
            var oTable = this.$("#myLeads table").DataTable();
            var modal = UIManager.getModal(
                        "modal-portfolio-users",
                        {},
                        function (formData, modalComplete) {
                            modal.modal("hide");
                            oTable.ajax.reload();
                        }).modal("show");

            this.loadPortfolioUsers(modal, modal.pagination.reset());
        },

        leadsToCSV: function () {
            //TODO - how to make sure its only one iframe appended (for iphone)
            $("<iframe/>").attr({
                src: api.leadsToCSV(1),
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
                r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Key + '</a></li>';
            });
            return r + '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';
        },

        loadAgentSelect: function () {
            api.getAgents(function (agents) {
                //                var r = '<select class="chzn-select">';
                //                $.each(agents, function (ind, ele) {
                //                    r += '<option value="' + ele.Value + '">' + ele.Value + '</option>';
                //                });
                //                $("#Agents").append(r + '<option value="unassigned">[unassigned]</option><option value="">All</option></select>');
                //                $("#Agents").find("select.chzn-select").select2();
                //                $("#Agents").find("select.chzn-select").select2("val", "");
                agents.unshift({ "Key": "", "Value": "" });
                var data = [];

                for (var i = 0; i < agents.length; i++) {
                    data.push({ id: i, text: agents[i].Value });
                }
                $("#myLeads .table-header").find("#Agents > input").select2({ data: data });

            });
        },

        loadAdvancedSearch: function () {

            $("#Reset").after(Mustache.render($("#tpl_advanced").html(), { "leadtype": api.getLeadType() }));
            $("#myLeads .table-header").find(".uniform").uniform();
            //dummy data for contact tags
            //@Brian - should we cache them or load every time?
            if (api.getViewCache("tags")) {
                $("#myLeads .table-header").find("#contactTags > input").select2({
                    //multiple: true,
                    data: api.getViewCache("tags")
                });
            } else {
                api.getTags(function (result) {
                    var tags = result.Data.tags; // ["", "Las Vegas", "NV", "Seattle", "WA", "Bellevue", "Kent", "Burien", "Beaverton", "OR", "Mercer Island", "Vashon", "new jersery"];
                    tags.unshift("");
                    var data = [];
                    for (var i = 0; i < tags.length; i++) {
                        data.push({ id: i, text: tags[i] });
                    }

                    api.setViewCache("tags", data);
                    $("#myLeads .table-header").find("#contactTags > input").select2({
                        //multiple: true,
                        data: data
                    });
                });

            }

        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("LeadDetail", { id: id });
        },

        initLeadAction: function () {
            api.getAgents(function (agents) {
                UIManager.loadModal('modal-reassign', { "title": "Reassign Leads", "agents": agents });
            });
            UIManager.loadModal('modal-lead', { "title": "Add Lead", "leadstatus": api.getLeadStatus(), "leadtype": api.getLeadType() });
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
                    modal = UIManager.getModal(
                        "modal-reassign",
                        { "idagent": idagent, Comments: "" },
                        function (formData, modalComplete) {
                            api.reassignLead(idlead, formData, function (result) {
                                modalComplete(result);

                                var aData = result.Data;
                                myTable.row(nRow).data(aData).draw();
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
                    showChildContacts = (data.Data.length > 0) && (activitytype == ActivityTypeEnum.EMAILSENT || activitytype == ActivityTypeEnum.CALLED) && config.enableGTS;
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
                            });
                        }).modal("show");
            });

        },

        processLead: function () {
            var myTable = $("#myLeads table").DataTable();
            var modal = UIManager.getModal(
                    'modal-lead',
                    { "Name": "", "Email": "", "Phone": "", "Comments": "", "LastActive": getTodayDate(), "LeadStatus": api.getLeadStatus()[0].Value, "LeadType": api.getLeadType()[0].Value },
                    function (formData, modalComplete) {
                        api.createLead(formData, function (result) {
                            modalComplete(result);
                            var aData = result.Data;
                            myTable.row.add(aData).draw();
                            $(".box-header .box-toolbar .label-green").html(parseInt($(".box-header .box-toolbar .label-green").html()) + 1);
                            getLatestLeadCounts();
                        });
                    });

            modal.modal("show");
        }



    });

});