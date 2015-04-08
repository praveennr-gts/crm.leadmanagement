define(["uimanager", "api", "config", "modals/chartwidget-manager", "backbone"], function (UIManager, api, config, chartWidget) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            api.setViewCache("teams", null);
            api.setViewCache("selectedAgent", null);
            api.setViewCache("selectedActivities", [ActivityTypeEnum.CALLED, ActivityTypeEnum.EMAILSENT]);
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

        renderBrowser: function (options) {
            var gtsAdmin = config.enableGTS && api.getUserType() == "Broker";
            var getUpcomingEvents = $.proxy(this.getUpcomingEvents, this);
            var getLeadMessage = $.proxy(this.getLeadMessage, this);
            var getCountChart = $.proxy(this.getCountChart, this);
            var getActivityChart = $.proxy(this.getActivityChart, this);
            var getLeadStatusCount = $.proxy(this.getLeadStatusCount, this);
            var initWidgets = $.proxy(this.initWidgets, this);

            //var getCriticalLeadsPieChart = $.proxy(this.getCriticalLeadsPieChart, this);
            //var getCriticalActivitiesPieChart = $.proxy(this.getCriticalActivitiesPieChart, this);
            //var getOtherPieChart = $.proxy(this.getOtherPieChart, this);

            var $el = this.$el;


            require(["goog!visualization,1,packages:[corechart]"], function () {

                google.setOnLoadCallback(getActivityChart);

                api.getAgents(function (agents) {
                    api.getTeams(function (teams) {

                        options = $.extend({}, config, options, { gtsAdmin: gtsAdmin, agents: agents, teams: teams });

                        $el.html(UIManager.getTemplate({ template: "dashboard", data: options }));
                        console.log($("#widgets"));
                        if (gtsAdmin) initWidgets($("#widgets"));
                        //getCriticalLeadsPieChart();
                        //getCriticalActivitiesPieChart();
                        //getOtherPieChart();

                        $("select[name='IdAgent']").uniform();
                        $("select[name='IdTeam']").uniform();
                        getUpcomingEvents();
                        getLeadMessage();


                        if ($("#leadsummary").hasClass("active")) {
                            getLeadStatusCount();
                            getCountChart();
                        }
                        else {
                            getActivityChart();
                        }

                        // google chart can't be drawn on hidden container, so we attach the event after the tab is shown
                        $('a.activity').on('shown.bs.tab', function (e) {
                            getActivityChart();
                        });
                    });

                });

                UIManager.formatView(this);

                $("body").on('change', "select[name='IdTeam']", function (e) {
                    var idteam = this.value;
                    if (this.value !== "") {
                        api.setViewCache("selectedTeam", this.value);
                    } else {
                        api.setViewCache("selectedTeam", null);
                    }
                    //show all options
                    $('select[name="IdAgent"] option').show();

                    if (idteam != "") {
                        $('select[name="IdAgent"] option').not("[data-idteam=" + idteam + "]").hide();
                        $('select[name="IdAgent"] option[value=""]').show();
                        api.setViewCache("selectedAgent", null);
                    }
                    $('select[name="IdAgent"]').val("");
                    $.uniform.update();


                    if ($("#leadsummary").hasClass("active")) {
                        getLeadStatusCount();
                        getCountChart();
                    } else {
                        getActivityChart();
                    }
                });

                $("body").on('change', "select[name='IdAgent']", function (e) {
                    if (this.value !== "") {
                        api.setViewCache("selectedAgent", this.value);
                    } else {
                        api.setViewCache("selectedAgent", null);
                    }

                    if ($("#leadsummary").hasClass("active")) {
                        getLeadStatusCount();
                        getCountChart();
                    } else {
                        //getActivityChart();
                    }
                });

                //custom button-group click event for accelerating mobile devices
                $("body").on('click', '[data-toggle=crm-buttons]', function (e) {
                    //console.log(e.target);
                    var $btn = $(e.target);
                    var $btngroup = $(e.currentTarget);
                    var name;

                    if (!$btn.hasClass('btn')) $btn = $btn.closest('.btn');
                    name = $btn.find("input[type=radio]").attr("name");

                    if ($btn.hasClass("active")) return false;
                    else {
                        $btngroup.find("input[type=radio]").prop("checked", false);
                        $btn.find("input[type=radio]").prop("checked", true);
                        $btngroup.find(".active").removeClass("active");
                        $btn.addClass("active");
                        if (name == "mode") getCountChart();
                        else if (name == "activitymode") getActivityChart();
                        e.preventDefault();
                    }
                });

                // $("body").on("change", "input[name='mode']", function () {
                //     getCountChart();
                // });

                //                $("body").on("change", "input[name='activitymode']", function () {
                //                    getActivityChart();
                //                });

                window.onresize = function () {
                    if ($("#chartArea").is(":visible")) {
                        getActivityChart();
                    }
                };

            });
        },

        renderMobile: function (options) {
            var gtsAdmin = config.enableGTS && api.getUserType() == "Broker";
            var getUpcomingEvents = $.proxy(this.getUpcomingEvents, this);
            var getLeadMessage = $.proxy(this.getLeadMessage, this);
            var getCountChart = $.proxy(this.getCountChart, this);
            var getLeadStatusCount = $.proxy(this.getLeadStatusCount, this);
            var $el = this.$el;

            api.getAgents(function (agents) {
                api.getTeams(function (teams) {
                    options = $.extend({}, config, options, { gtsAdmin: gtsAdmin, agents: agents, teams: teams });
                    $el.html(UIManager.getTemplate({ template: "dashboard", data: options }));
                    $("select[name='IdAgent']").uniform();
                    $("select[name='IdTeam']").uniform();
                    getUpcomingEvents();
                    getLeadMessage();
                    getLeadStatusCount();
                    getCountChart();
                });

            });

            UIManager.formatView(this);

            $("body").on('change', "select[name='IdAgent']", function (e) {
                if (this.value !== "") {
                    api.setViewCache("selectedAgent", this.value);
                } else {
                    api.setViewCache("selectedAgent", null);
                }

                if ($("#leadsummary").hasClass("active")) {
                    getLeadStatusCount();
                    getCountChart();
                }
            });

            //custom button-group click event for accelerating mobile devices
            $("body").on('click', '[data-toggle=crm-buttons]', function (e) {
                //console.log(e.target);
                var $btn = $(e.target);
                var $btngroup = $(e.currentTarget);

                if (!$btn.hasClass('btn')) $btn = $btn.closest('.btn');
                $btngroup.find("input[type=radio]").prop("checked", false);
                $btn.find("input[type=radio]").prop("checked", true);
                $btngroup.find(".active").removeClass("active");
                $btn.addClass("active");
                getCountChart();
                e.preventDefault();
            });

            // $("body").on("change", "input[name='mode']", function () {
            //     console.log("mode changed");
            //     getCountChart();
            // });

        },

        events: {
            "click .btn-lead-detail": "navigateToDetail",
            "click .listing-title": "openListingUrl",
            "click .glyph": "navigateToLead",
            "click #btnMore": "getLeadMessage",
            "click #btnViewCalendar": "navigateToCalendar",
            "click .activity": "loadTab",
            "click .events": "loadEvents",
            "click #btnCompleted": "completeEvent"
        },
        getCriticalActivitiesPieChart: function (activity) {
            activity = activity || 4;
            var data;
            var count = 0;

            if (activity == 1) {
                data = [
                    ['Doug 9', 9],
                    ['Nicole 0', 0],
                    ['Mitch 6', 6],
                    ['John 1', 1],
                    ['Niraj 0', 0]
                ];
                count = 16;

            } else if (activity == 2) {
                data = [
                    ['Doug 7', 7],
                    ['Nicole 5', 5],
                    ['Mitch 6', 6],
                    ['John 4', 4],
                    ['Niraj 1', 1]

                ];
                count = 17;
            } else {
                data = [
                    ['Doug 16', 16],
                    ['Nicole 5', 5],
                    ['Mitch 12', 12],
                    ['John 5', 5],
                    ['Niraj 1', 1]
                ];
                count = 33;
            }


            var activityChartWidgetOptions = { "containerId": "criticalActivities",
                "title": "Critical Activities",
                "toolbar": [
                    { "icon": "icon-time",
                        options: [{ "icon": "icon-check-empty", "title": "Day" },
                    { "icon": "icon-check-empty", "title": "Week" },
                    { "icon": "icon-check-empty", "title": "Month"}]
                    },
                    { "icon": "icon-bolt",
                        options: [{ "icon": (activity == 4) ? "icon-check" : "icon-check-empty", "title": "Proposal & Presentation Delivered", "value": "4", "class": "activity" },
                    { "icon": (activity == 2) ? "icon-check" : "icon-check-empty", "title": "Presentation Delivered", "value": "2", "class": "activity" },
                    { "icon": (activity == 1) ? "icon-check" : "icon-check-empty", "title": "Proposal Delivered", "value": "1", "class": "activity"}]
                    }
                ],
                'statsTotalCount': count,
                'statsTotalLabel': "Proposal Activities",
                'chart': { "id": "chart_activities",
                    "data": data,
                    "options": { "title": "", chartArea: { "width": "250", "height": "200" }, "legend": { position: "bottom"} }
                }
            };
            var activityChartWidget = new chartWidget(activityChartWidgetOptions);
            activityChartWidget.init();

            var getCriticalActivitiesPieChart = $.proxy(this.getCriticalActivitiesPieChart, this);
            //reloading itself..
            $("#criticalActivities").one("click", ".activity", function (e) {
                var activity = $(this).data("value");
                getCriticalActivitiesPieChart(activity);
            });

        },
        initWidgets: function (parentContainer) {
            
            api.getWidgetsConfigurations({}, function (response) {
                console.log(response);
                if (response.Status) {
                    var widgetConfigs = response.Data.widgetConfigs;
                    if (widgetConfigs.length) {
                        $.each(widgetConfigs, function (ind, configOptions) {
                            //doing it here will allow us to see widget even if toolbars are not available
                            var widget = new chartWidget($.extend({}, { "parentContainer": parentContainer }, configOptions));
                            widget.init();

                        });
                    }
                }
            });
        },
        getOtherPieChart: function (mode) {
            mode = mode || 1;
            var data;
            var count = 0;
            if (mode == 1) {
                data = [['Dough 44', 44],
                ['Nicole 24', 24],
                ['Mitch 12', 12],
                ['John 19', 19],
                ['Niraj 9', 9]];
                count = 106;
            } else if (mode == 2) {
                data = [['Dough 33', 33],
                ['Nicole 24', 24],
                ['Mitch 14', 14],
                ['John 18', 18],
                ['Niraj 29', 27]];
                count = 118;
            } else if (mode == 4) {
                data = [['Dough 170', 170],
                ['Nicole 110', 110],
                ['Mitch 55', 55],
                ['John 109', 109],
                ['Niraj 98', 98]];
                count = 542;
            } else {
                data = [['Dough 806', 806],
                ['Nicole 790', 790],
                ['Mitch 202', 202],
                ['John 212', 212],
                ['Niraj 380', 380]];
                count = 2390;
            }


            var statsChartWidgetOptions = { "containerId": "otherMetric",
                "title": "Leads Contacted",
                "toolbar": { "icon": "icon-time",
                    options: [{ "icon": (mode == 1) ? "icon-check" : "icon-check-empty", "title": "Today", "value": "1", "class": "mode" },
                              { "icon": (mode == 2) ? "icon-check" : "icon-check-empty", "title": "Yesterday", "value": "2", "class": "mode" },
                              { "icon": (mode == 4) ? "icon-check" : "icon-check-empty", "title": "Last Week", "value": "4", "class": "mode" },
                              { "icon": (mode == 8) ? "icon-check" : "icon-check-empty", "title": "Last Month", "value": "8", "class": "mode"}]
                },
                'statsTotalCount': count,
                'chart': { "id": "chart_other",
                    "data": data,
                    "options": { "title": "", "is3D": false,
                        chartArea: { "width": "250", "height": "200" },
                        "legend": { position: "bottom" }
                    }
                }
            };
            var pieChart = new chartWidget(statsChartWidgetOptions);
            pieChart.init();

            var getOtherPieChart = $.proxy(this.getOtherPieChart, this);
            //reloading itself..
            $("#otherMetric").one("click", ".mode", function (e) {
                var m = $(this).data("value");
                getOtherPieChart(m);
            });
        },
        formatActivityData: function (data) {
            var nameLeadLookup = {};
            data.forEach(function (ele) {
                if (!nameLeadLookup[ele.Name]) {
                    nameLeadLookup[ele.Name] = ele.LeadCount;
                }
            });
            var agentArr = [], activityArr = ['Email Sent', 'Called - Conversation', 'Called - Conversation with Decision Maker', 'Called - Left Message', 'Note Added', 'Presentation Scheduled', 'Presentation Delivered', 'Call - Presentation Follow Up', 'Email - Presentation Follow Up', 'Proposal Delivered', 'Documentation Delivered'];
            var splitByName = function (data) {
                return data.reduce(function (a, b) {
                    if (!a[b.Name]) { a[b.Name] = []; }
                    a[b.Name].push(b);
                    return a;
                }, {});
            };

            var agentObj = splitByName(data);
            //console.log(agentObj);
            for (var name in agentObj) {
                var agent = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

                agentObj[name].forEach(function (val, ind) {
                    var activity = val.Activity;
                    var count = val.Count;
                    //var leadCount = val.LeadCount;
                    for (var i = 0; i < activityArr.length; i++) {
                        if (activity == activityArr[i]) agent[i] = count;
                    }
                });

                var activityTotal = agent.reduce(function (a, b) { return a + b });

                agent.unshift(activityTotal + " [" + nameLeadLookup[name] + "] " + name);

                //agent.unshift(nameLeadLookup[name] + "/" + activityTotal + " " + name);
                //agent.unshift(nameLeadLookup[name] + "/" + activityTotal + " " + name);
                agent.push('');
                agentArr.push(agent);
            }
            //console.log(agentArr);
            return agentArr;
        },

        loadTab: function (e) {
            var tab = $(e.currentTarget).attr("href");
            if (tab.indexOf("leadsummary") > -1) {
                this.getLeadStatusCount();
                this.getCountChart();
            } else { //activitysummary
                //this.getActivityChart();
            }
        },

        loadEvents: function (e) {
            var tab = $(e.currentTarget).attr("href");
            if (tab.indexOf("upcommingEvents") > -1) {
                this.getUpcomingEvents();
            } else {
                this.getPastDueEvents();
            }
        },

        completeEvent: function (e) {
            var $this = $(e.currentTarget);
            var idevent = $this.closest(".news.with-icons").data("id");
            api.markCalendarEventAsCompleted({ "idevent": idevent }, function (result) {
                if (result.Status) {
                    $this.removeClass("red").addClass("gray");

                    setTimeout(function () {
                        $this.find(".tip").tooltip("destroy");
                        $this.closest(".news.with-icons").fadeOut(500);
                    }, 200);
                }
            });
        },

        getLeadStatusCount: function () {
            console.log("in getleadstatus");
            var data = {};
            if (api.getViewCache("selectedAgent")) {
                data = { IdAgent: api.getViewCache("selectedAgent") };
            }
            if (api.getViewCache("selectedTeam")) {
                data = $.extend({}, data, { IdTeam: api.getViewCache("selectedTeam") });
            }
            api.getLeadStatusCount(data, function (response) {
                if (response.Status) {
                    var result = response.Data.leadStatusCount;
                    var context = { records: result };
                    $("#leadStatusCount").html(UIManager.getTemplate({ path: "misc/", template: "leadstatuscount", data: context }));
                }
            });
        },

        loadAgentSelect: function () {
            api.getAgents(function (agents) {
                agents.unshift({ "Key": "", "Value": "" });
                var data = [];

                for (var i = 0; i < agents.length; i++) {
                    data.push({ id: agents[i].Key, text: agents[i].Value });
                }
                $("#agents > input").select2({ data: data });

            });
        },


        getActivityChart: function () {
            var x = $("#chartArea").width();
            var formatActivityData = $.proxy(this.formatActivityData, this);
            var mode = parseInt($("[name='activitymode']:checked").val() || 0);
            var idTeam = $("select[name='IdTeam']").val();
            // 0 for DAY, 1 for Week, 2 for Month
            api.getAgentActivitySummary({ TimeUnit: mode, IdTeam: idTeam }, function (response) {
                if (response.Status) {
                    var result = response.Data.activitySummary;

                    if (result.length) {
                        var agentArr = formatActivityData(result);
                        agentArr.unshift(['Agents', 'Email Sent', 'Called - Conversation', 'Called - Conversation with Decision Maker', 'Called - Left Message', 'Note Added', 'Presentation Scheduled', 'Presentation Delivered', 'Call - Presentation Follow Up', 'Email - Presentation Follow Up', 'Proposal Delivered', 'Documentation Delivered', { role: 'style'}]);
                        //console.log(agentArr);

                        var data = google.visualization.arrayToDataTable(agentArr);
                        var options = {
                            width: x,
                            height: 280,
                            legend: { position: 'right', maxLines: 4, textStyle: { color: '#707070', fontSize: 11} },
                            bar: { groupWidth: '40%' },
                            colors: ['#9ECAE1', '#82B6D5', '#67A4C8', '#85A9BE', '#76A2BE', '#D4EE9F', '#B7D876', '#A5C663', '#89BA28', '#FFB7AA', '#DB735F'],
                            vAxis: { textStyle: { color: '#707070', fontSize: 11, bold: true }, titleTextStyle: { color: '#707070'} },
                            hAxis: { baselineColor: '#707070', textStyle: { color: '#707070', fontSize: 11 }, minValue: 10 },
                            chartArea: { width: '65%', height: '80%', left: 120, top: 30, right: 180 },
                            annotations: { alwaysOutside: true },
                            //animation: { duration: 1000, easing: 'out' },
                            isStacked: true
                        };

                        var chart = new google.visualization.BarChart(document.getElementById('chartArea'));
                        var reset = document.getElementById("chartReset");

                        function selectHandler() {
                            var selectItem = chart.getSelection()[0];

                            if (selectItem && selectItem.row == null) {
                                var col = selectItem.column;

                                var selectedData = agentArr.map(function (ele, ind) {
                                    if (ind == 0) return ele;
                                    else {
                                        var newEle = [];
                                        var newTot;
                                        for (var i = 0; i < ele.length; i++) {
                                            newEle[i] = (i == col || i == 0) ? ele[i] : 0;
                                            if (i == 0 || i == col) {
                                                newEle[i] = newTot = ele[i];
                                            } else {
                                                newEle[i] = 0;
                                            }
                                        }
                                        //TODO: question to Brian
                                        //newEle[0] = newEle[0].replace(/\[(\d+)\]/g, "[" + newTot + "]");
                                        var leadcount = newEle[0].match(/\[(\d+)\]/g);

                                        newEle[0] = newEle[0].replace(/(\d+)\s\[(\d+)\]/g, newTot + " " + leadcount);
                                        return newEle;
                                    }
                                });

                                var newData = google.visualization.arrayToDataTable(selectedData);
                                chart.draw(newData, options);
                            }
                        }

                        google.visualization.events.addListener(chart, 'select', selectHandler);
                        chart.draw(data, options);

                        reset.onclick = function () {
                            chart.draw(data, options);
                        }

                    } else {
                        $('#chartArea').html("No data returned.");
                    }
                }

            });
        },

        getCountChart: function () {
            var mode = parseInt($("[name='mode']:checked").val() || 0);
            var data = { "mode": mode };
            if (api.getViewCache("selectedAgent")) {
                data = $.extend({}, data, { IdAgent: api.getViewCache("selectedAgent") });
            }
            if (api.getViewCache("selectedTeam")) {
                data = $.extend({}, data, { IdTeam: api.getViewCache("selectedTeam") });
            }
            api.getLeadCount(data, function (response) {
                if (response.Status) {
                    var result = response.Data.leadCount;
                    var oData = [];
                    $.each(result, function (ind, ele) {
                        var o = { "x": ele.Key, "y": ele.Value };
                        oData.push(o);
                    });

                    var tt = document.createElement('div'),
                leftOffset = -($('html').css('padding-left').replace('px', '') + $('body').css('margin-left').replace('px', '')),
                topOffset = -32;
                    tt.className = 'ex-tooltip';
                    document.body.appendChild(tt);

                    var data = {
                        "xScale": "time",
                        "yScale": "linear",
                        "main": [
                        {
                            "className": ".pizza",
                            "data": oData
                        }
                    ],
                        "yMin": 0
                    };
                    var opts = {
                        paddingLeft: 35,
                        paddingRight: 0,
                        axisPaddingTop: 5,
                        axisPaddingLeft: 5,
                        dataFormatX: function (x) {
                            return d3.time.format('%Y-%m-%d').parse(x);
                        },
                        //tickFormatX: function (x) { return d3.time.format('%m/%d')(x) + ", " + d3.time.format('%a')(x); },
                        tickFormatX: function (x) {
                            //we might want to format 
                            switch (mode) {
                                case 0: //day
                                case 1: //week
                                    return d3.time.format('%m/%d')(x);
                                case 2:
                                    return d3.time.format('%b %y')(x);
                            }
                        },
                        tickFormatY: function (y) {
                            if (y == parseInt(y)) { return y; }
                            return "";
                        },
                        mouseover: function (d) {
                            var tt_text = (mode != 2) ? d3.time.format('%m/%d')(d.x) + ' : ' + d.y : d3.time.format('%b %y')(d.x) + ' : ' + d.y;
                            var pos = $(this).offset();
                            $(tt).text(tt_text)
                        .css({ top: topOffset + pos.top, left: pos.left + leftOffset })
                        .show();
                        },
                        "mouseout": function (x) { $(tt).hide(); }
                    };

                    if ($("#xchart-sine").length > 0) {
                        new xChart('line-dotted', data, '#xchart-sine', opts);
                    }
                }

            });

        },

        navigateToCalendar: function () {
            UIManager.navigateTo("CalendarManager");
        },

        getPastDueEvents: function () {
            this.getEvents(0); //for past due
        },

        getUpcomingEvents: function () {
            this.getEvents(1); //for upcoming events
        },

        getEvents: function (status) {

            api.getCalendarEvents({}, function (response) {
                if (response.Status) {
                    var result = response.Data.calendarEvents;
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);

                    // Display only Scheduled Event;
                    result = result.filter(function (evt) {
                        return (evt.IdEventStatus == 10);
                    });

                    result = result.map(function (evt) {
                        var eventdate = new Date(evt.StartDate);
                        if (eventdate.getTime() < today.getTime()) {
                            evt.Status = "past";
                        } else {
                            if (eventdate.getFullYear() == today.getFullYear() && eventdate.getMonth() == today.getMonth() && eventdate.getDate() == today.getDate()) {
                                evt.Status = "current";
                            } else {
                                evt.Status = "future";
                            }
                        }
                        return evt;
                    });

                    if (status == 0) {
                        result = result.filter(function (evt) {
                            return (new Date(evt.StartDate)).getTime() < today.getTime();
                        });
                    } else {
                        result = result.filter(function (evt) {
                            return (new Date(evt.StartDate)).getTime() >= today.getTime();
                        });
                    }
                    //console.log(result);

                    result.sort(function (a, b) {
                        var x = new Date(a.StartDate);
                        var y = new Date(b.StartDate);
                        if(status==0) {
                            return (x <= y) ? 1 : -1;  
                        }else {
                            return (x >= y) ? 1 : -1;  
                        }
                        
                    });

                    var eventsData = "";
                    if (result.length > 0) {
                        var context = {
                            event: result.length > 50 ? result.slice(0, 50) : result,
                            wrappedDate: function () {
                                return function (text, render) {
                                    var timeArr = render(text).split(" ")[0].split("/");
                                    //console.log(render(text));
                                    var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                                    var day = (timeArr[1].length == 1) ? "0" + timeArr[1] : timeArr[1];
                                    month = month[timeArr[0]];

                                    return "<span>" + day + "</span>" + month;
                                };
                            },
                            wrappedFromTo: function () {
                                return function (text, render) {
                                    var isAllDay = render(text).split(",")[0];
                                    var startDate = render(text).split(",")[1];
                                    var endDated = render(text).split(",")[2];
                                    if (isAllDay == "Y") return "All Day";

                                    var fromTime = startDate.split(" ")[1];
                                    fromTime = fromTime.split(":")[0] + ":" + fromTime.split(":")[1] + " " + startDate.split(" ")[2];

                                    var toTime = endDated.split(" ")[1];
                                    toTime = toTime.split(":")[0] + ":" + toTime.split(":")[1] + " " + endDated.split(" ")[2];
                                    return fromTime + " - " + toTime;
                                };
                            },
                            wrappedStatus: function () {
                                return function (text, render) {
                                    var status = render(text);
                                    var color = "";
                                    switch (status) {
                                        case "past":
                                            {
                                                color = 'red';
                                                break;
                                            }
                                        case "current":
                                            {
                                                color = 'yellow';
                                                break;
                                            }
                                        case "future":
                                            {
                                                color = 'blue';
                                                break;
                                            }
                                    }
                                    return '<div class="avatar ' + color + ' tip" id="btnCompleted" style="cursor:pointer" title="Mark as Completed"><i class="icon-volume-up"></i></div>';
                                };
                            },
                            isMobile: config.isMobile
                        };

                        eventsData = UIManager.getTemplate({ path: "misc/", template: "event", data: context });
                        if (status == 0) {
                            $("#pastdueEvents").html(eventsData).find(".tip").tooltip();
                        } else {
                            $("#upcomingEvents").html(eventsData).find(".tip").tooltip();
                        }

                    }
                }

            });
        },

        getLeadMessage: function () {
            //this function is called on click of btnMore as well as first time from the render
            var count = $("#latestMessages > div").length + 9;

            api.getLeadMessage(count, function (response) {
                if (response.Status) {
                    var result = response.Data.leadMessage;
                    var context = {
                        message: result,
                        wrapped: function () {
                            return function (text, render) {
                                var date = render(text).split(" ")[0].split("/");
                                var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                                var day = (date[1].length == 1) ? "0" + date[1] : date[1];
                                month = month[date[0]];

                                return "<span>" + day + "</span>" + month;
                            };
                        },
                        isMobile: config.isMobile
                    };

                    var btn_more = $("#latestMessages > div:last");
                    btn_more.before(UIManager.getTemplate({ path: "misc/", template: "message", data: context }));

                    if (result.length < 10) btn_more.hide();

                    $("#mesNum").html($("#latestMessages > div").length - 1);
                }

            });
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("leaddetail", { id: id });
        },

        navigateToLead: function (e) {
            var status = $(e.currentTarget).closest("li").data("status");
            UIManager.navigateTo("leadmanager", { status: status });
        },

        openListingUrl: function (e) {
            UIManager.openExternalUrl($(e.currentTarget).data("url"));
        }
    });
});