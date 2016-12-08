define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/upload-manager", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("agents", null);
                me.render(options);
            });
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click .btn-report": "runReport",
            "click .btn-print": "printReport",
            "click .btn-csv": "toCsv"
        },

        renderMobile: function (options) {
            //TODO
        },

        renderBrowser: function (options) {
            var $el = this.$el;


            var groupReports = function groupBy(data, key) {
                var groups = {};
                for (var i in data) {
                    if (!groups.hasOwnProperty(data[i][key])) groups[data[i][key]] = [];
                    groups[data[i][key]].push(data[i]);
                }
                return groups;
            };

            api.getReports({}, function (result) {
                var reports = result.Data.reports;

                /*var unique = {};
                var distinct = [];
                for (var i = 0; i < reports.length; i++) {
                if (typeof (unique[reports[i].ReportGroupName]) == "undefined") {
                distinct.push(reports[i].ReportGroupName);
                }
                unique[reports[i].ReportGroupName] = 0;
                }
                console.log(distinct);*/

                var temp = {};
                for (var r in reports) {
                    if (!temp.hasOwnProperty(reports[r]["ReportGroupName"])) temp[reports[r]["ReportGroupName"]] = [];
                    temp[reports[r]["ReportGroupName"]].push(reports[r]);
                }
                var groups = [];
                for (var groupName in temp) {
                    groups.push({ "groupName": groupName, "reports": temp[groupName] });
                }

                console.log(groups);

                api.setViewCache("reports", reports);

                var data = $.extend({}, options, { groups: groups });
                $el.html(UIManager.getTemplate({ template: "reportmanager", data: data }));

            });

            //TODO: question to BRIAN - no overhead for getting agents as they are in cache more likely ...
            api.getAgents(function (agents) {
                if (agents.length > 0) api.setViewCache("agents", agents);
            });

            api.getTeams(function (response) {
                if (response.Status) {
                    var teams = response.Data.teams;
                    if (response.Data.teams.length > 0) api.setViewCache("teams", teams);
                }
            });

           
            UIManager.formatView(this);
            var runReport = $.proxy(this.runReport, this);
            $("body").on("click", '.btn-reportAction', function (e) {
                var btn = $(this);
                var params = { 'action': btn.data('action'), 'id': btn.data('id') }
                console.log(params);               
                api.runReportAction(params, function (result) {
                    //we can return from procedure the callback - discuss later
                    UIManager.promptResult(result, btn.text(), function (result) {
                        //we can check the result.Data - maybe something else to call, refresh the page, re-run the report - ASK BRIAN
                        btn.hide();
                        btn.closest('tr').find('.btn-reportActionComplete').show();
                    });
                    if (result.Status) {
                        //re-run report
                        runReport();
                    }

                });
               
            });
            $("body").on('click', '.report-name', function () {
                if ($(this).hasClass("active")) return false;
                else {
                    var idreport = $(this).children().data("value");
                    $("#reportList").find("li").removeClass("active");
                    $("#reportData > table").remove();
                    $(".datetimepicker").remove();

                    if (idreport !== 0) {
                        api.setViewCache("IdReport", idreport);

                        var reportConfig = api.getViewCache("reports").filter(function (report) {
                            return report.IdReport == idreport;
                        });
                        console.log(reportConfig);
                        var data = {};

                        if (reportConfig.length > 0) {
                            $.each(reportConfig[0].StoredProcedureParams, function (ind, ele) {
                                data[ele] = true;
                            });
                            data = $.extend({}, data, { teams: api.getViewCache("teams"), agents: api.getViewCache("agents"), showAll: (api.getUserType() == "Broker"), leadstatus:api.getLeadStatus() });
                            var template = $("#tpl_config").text();
                            var html = Mustache.render(template, data);

                            $("#reportConfig").html(html);
                            $("#reportConfig .uniform").uniform();

                            $(".form_datetime").datetimepicker({
                                format: "m/d/yyyy",
                                autoclose: true,
                                startView: "month",
                                minView: "month",
                                maxView: "month",
                                todayBtn: true,
                                minuteStep: 15,
                                pickerPosition: "bottom-left"
                            });

                            //call addon to initialize dates for gts users.....
                            api.getViewCache("addon").initDates();
                        }
                        $(this).addClass("active");

                    } else {
                        $("#reportConfig").html("");
                        $("#reportData").html("");
                        api.setViewCache("IdReport", null);
                    }

                }
            });

        },
        toCsv: function (e) {
            var data = $.extend({}, { IdReport: api.getViewCache("IdReport") }, $("#reportConfig > form").serializeObject());

            $("<iframe/>").attr({
                src: api.reportToCSV(data),
                style: "visibility:hidden;display:none"
            }).appendTo('body');
            return false;
        },
        runReport: function (e) {
            $("#reportConfig").find(".col-sm-11").append('<i class="icon-spinner icon-spin"></i>');
            var reportConfig = $.extend({}, { IdReport: api.getViewCache("IdReport") }, $("#reportConfig > form").serializeObject());

            api.runReport(reportConfig, function (result) {
                if (result.Data == null || result.Data.reportData == null) {
                    $("#reportData").html(result.Message);
                    $("#reportConfig").find('.icon-spin').remove();
                    if ($(".btn-print").is(":visible")) $(".btn-print").hide();
                    if ($(".btn-csv").is(":visible")) $(".btn-csv").hide();
                } else {
                    var data = {};
                    var datarows = result.Data.reportData.DataRows;
                    var datacolumns = result.Data.reportData.Columns;

                    var subtotalcolumns = result.Data.reportData.SubtotalColumns;
                    var subtotalKey = result.Data.reportData.SubtotalKey;
                    var showSubtotal = (subtotalcolumns && subtotalKey) || false;

                    data.columns = result.Data.reportData.Columns.map(function (ele) {
                        return { "column": ele };
                    });


                    var template = $("#tpl_report").text();
                    var html = Mustache.render(template, data);
                    var rows = "";
                    if (showSubtotal) {
                        var currentDate = "";

                        //var subtotal = { "Affinity Revenue": 0, "Xcelerate Revenue": 0 };
                        var subtotal = {};

                        for (var i = 0; i < subtotalcolumns.length; i++) {
                            subtotal[subtotalcolumns[i]] = 0;
                        }

                    }
                    var isSummaryRow = false;
                    datarows.forEach(function (ele, ind) {

                        if (showSubtotal) {
                            if (currentDate == "") {
                                currentDate = ele[subtotalKey]; // ele["Date Closed"];
                            }

                            if (currentDate != ele[subtotalKey]) { //ele["Date Closed"]) {

                                //var subtotalRow = "<tr><td></td><td></td><th>" + currentDate + "</th><th>" + subtotal["Affinity Revenue"] + "</th><th>" + subtotal["Xcelerate Revenue"] + "</th></tr>";
                                var subtotalRow = "<tr><td></td><td></td><th>" + currentDate + "</th>";
                                for (var i = 0; i < subtotalcolumns.length; i++) {

                                    subtotalRow += "<th>Subtotal: " + formatMoney(subtotal[subtotalcolumns[i]], 0) + "</th>";
                                }
                                subtotalRow += "</tr>";
                                rows += subtotalRow;
                                for (k in subtotal) {
                                    subtotal[k] = 0;
                                }
                                currentDate = ele[subtotalKey]; //ele["Date Closed"];
                            }

                            //subtotal["Affinity Revenue"] += parseInt(ele["Affinity Revenue"]);
                            //subtotal["Xcelerate Revenue"] += parseInt(ele["Xcelerate Revenue"]);

                            for (var i = 0; i < subtotalcolumns.length; i++) {
                                subtotal[subtotalcolumns[i]] += parseInt(ele[subtotalcolumns[i]]);
                            }
                        }

                        isSummaryRow = (ele["DataRowType"] == "SUMMARY");
                        var tablerow = "<tr>";
                        if (isSummaryRow) {
                            tablerow = "<tr class='report-summary'>";
                        }
                        rows += tablerow;

                        for (var i = 0; i < datacolumns.length; i++) {
                            if (ele[datacolumns[i]] == null) {
                                rows += "<td></td>";
                            } else if (datacolumns[i] == "ListingPropertyThumbnail") {
                                rows += "<td><img src='" + ele[datacolumns[i]] + "' class='thumb'/></td>";
                            } else {
                                var tabledata = ele[datacolumns[i]];

                                if (!isSummaryRow) {
                                    rows += "<td>" + tabledata + "</td>";
                                } else {
                                    if (tabledata.indexOf("|") > -1) {
                                        var arrParts = tabledata.split("|");

                                        rows += "<td><span class='report-summary-label'>" + arrParts[0] + "</span>";
                                        rows += "<span class='report-summary-data'>" + formatMoney(arrParts[1],0) + "</span></td>";
                                    }
                                    else {
                                        rows += "<td></td>";
                                    }

                                }

                            }
                        }
                        rows += "</tr>";

                    });
                    //var subtotalRow = "<tr><td></td><td></td><th>" + currentDate + "</th><th>" + subtotal["Affinity Revenue"] + "</th><th>" + subtotal["Xcelerate Revenue"] + "</th></tr>";
                    if (showSubtotal && !isSummaryRow) {
                        var subtotalRow = "<tr><td></td><td></td><th>" + currentDate + "</th>";
                        for (var i = 0; i < subtotalcolumns.length; i++) {
                            subtotalRow += "<th>Subtotal: " + formatMoney(subtotal[subtotalcolumns[i]],0) + "</th>";
                        }
                        subtotalRow += "</tr>";

                        rows += subtotalRow;
                    }


                    $("#reportConfig").find('.icon-spin').remove();
                    $("#reportData").html(html).find("tbody").append(rows);
                    if (!$(".btn-print").is(":visible")) $(".btn-print").show();
                    if (!$(".btn-csv").is(":visible")) $(".btn-csv").show();
                }

            });

            return false;
        },

        printReport: function (e) {
            e.preventDefault();
            var reportName = $(".report-name.active").text();
            var reportDate = $(".form_datetime[name=StartDate]").val() + " - " + $(".form_datetime[name=EndDate]").val();
            var domainName = window.location.hostname;
            var content = '<head><link href="http://' + domainName + '/includes/css/application.css" type="text/css" rel="stylesheet" /><style>span.report-summary-label { float: left; color: rgb(130, 179, 70); font-size: 0.4em; font-weight: bold;} span.report-summary-data {float: right;font-weight: bold;color: rgb(102, 102, 102);} .thumb {width:78px;height:58px;} table {font-size:12px;}</style></head><body><div class="container"><div class="row"><div class="col-md-12"><h3>' + reportName + '</h3><h5>' + reportDate + '</h5>' + $("#reportData").html() + '</div></div></div></body>';
            var myReport = window.open('', 'myReport');

            myReport.document.write(content);
            myReport.document.close();
            setTimeout(function () {
                myReport.print();
            }, 200);

            return false;
        }

    });
});
