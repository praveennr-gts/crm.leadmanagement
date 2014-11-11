define(["uimanager", "api", "config", "backbone"], function (UIManager, api, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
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
            var showAgents = config.enableGTS && api.getUserType() == "Broker";
            var getUpcomingEvents = $.proxy(this.getUpcomingEvents, this);
            var getLeadMessage = $.proxy(this.getLeadMessage, this);
            var getCountChart = $.proxy(this.getCountChart, this);
            var getActivityChart = $.proxy(this.getActivityChart, this);
            var getLeadStatusCount = $.proxy(this.getLeadStatusCount, this);
            var $el = this.$el;

            require(["goog!visualization,1,packages:[corechart]"], function () {
                //getActivityChart();
                google.setOnLoadCallback(getActivityChart);

                api.getAgents(function (agents) {
                    options = $.extend({}, config, options, { showAgents: showAgents, agents: agents });
                    $el.html(UIManager.getTemplate({ template: "dashboard", data: options }));
                    $("select[name='IdAgent']").uniform();

                    getUpcomingEvents();
                    getLeadMessage();
                    getLeadStatusCount();
                    getCountChart();

                    // google chart can't be drawn on hidden container, so we attach the event after the tab is shown
                    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                        getActivityChart();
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
                    } else {
                        //getActivityChart();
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
                //     getCountChart();
                // });

                $("body").on("change", "input[name='activitymode']", function () {
                    getActivityChart();
                });

                window.onresize = function () {
                    if ($("#chartArea").is(":visible")) {
                        getActivityChart();
                    }
                };

            });
        },

        renderMobile: function (options) {
            console.log("test at 4:36pm");

            var showAgents = config.enableGTS && api.getUserType() == "Broker";
            var getUpcomingEvents = $.proxy(this.getUpcomingEvents, this);
            //var getLeadMessage = $.proxy(this.getLeadMessage, this);
            var getCountChart = $.proxy(this.getCountChart, this);
            var getLeadStatusCount = $.proxy(this.getLeadStatusCount, this);
            var $el = this.$el;

            api.getAgents(function (agents) {
                options = $.extend({}, config, options, { showAgents: showAgents, agents: agents });
                $el.html(UIManager.getTemplate({ template: "dashboard", data: options }));
                $("select[name='IdAgent']").uniform();

                getUpcomingEvents();
                //getLeadMessage();
                getLeadStatusCount();
                getCountChart();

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
            "click .tab": "loadTab"
        },

        formatActivityData: function (data) {
            var agentArr = [], activityArr = ['Email Sent', 'Called - Conversation', 'Called - Conversation with Decision Maker', 'Called - Left Message', 'Note Added', 'Presentation Scheduled', 'Presentation Delivered', 'Call - Presentation Follow Up', 'Email - Presentation Follow Up', 'Proposal Delivered', 'Documentation Delivered'];
            var splitByName = function (data) {
                return data.reduce(function (a, b) {
                    if (!a[b.Name]) { a[b.Name] = []; }
                    a[b.Name].push(b);
                    return a;
                }, {});
            };

            var agentObj = splitByName(data);

            for (var name in agentObj) {
                var agent = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

                agentObj[name].forEach(function (val, ind) {
                    var activity = val.Activity;
                    var count = val.Count;
                    for (var i = 0; i < activityArr.length; i++) {
                        if (activity == activityArr[i]) agent[i] = count;
                    }
                });

                var activityTotal = agent.reduce(function (a, b) { return a + b });

                agent.unshift(name + " (" + activityTotal + ")");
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
                console.log("here");
                //this.getActivityChart();
            }
        },

        getLeadStatusCount: function () {
            var data = {};
            if (api.getViewCache("selectedAgent")) {
                data = { IdAgent: api.getViewCache("selectedAgent") };
            }
            api.getLeadStatusCount(data, function (result) {
                var context = { records: result };
                $("#leadStatusCount").html(UIManager.getTemplate({ path: "misc/", template: "leadstatuscount", data: context }));
            });
        },

        loadAgentSelect: function () {
            api.getAgents(function (agents) {
                agents.unshift({ "Key": "", "Value": "" });
                var data = [];

                for (var i = 0; i < agents.length; i++) {
                    data.push({ id: agents[i].Key, text: agents[i].Value });
                }
                $("#Agents > input").select2({ data: data });

            });
        },

        getActivityChart: function () {
            var x = $("#chartArea").width();
            var formatActivityData = $.proxy(this.formatActivityData, this);
            var mode = parseInt($("[name='activitymode']:checked").val() || 0);

            // 0 for DAY, 1 for Week, 2 for Month
            api.getAgentActivitySummary({ TimeUnit: mode }, function (result) {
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
                        vAxis: { textStyle: { color: '#707070', fontSize: 12 }, titleTextStyle: { color: '#707070'} },
                        hAxis: { baselineColor: '#707070', textStyle: { color: '#707070', fontSize: 11 }, minValue: 10 },
                        chartArea: { width: '65%', height: '80%', left: 100, top: 30, right: 200 },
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
                                    newEle[0] = newEle[0].replace(/(\d+)/g, newTot);
                                    return newEle;
                                }
                            });
                            //console.log(selectedData);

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
            });
        },

        //        getActivityChart: function () {
        //            var mode = parseInt($("[name='activitymode']:checked").val() || 0);
        //            var data = { "mode": mode, IdActivityType: api.getViewCache("selectedActivities").join(",") };

        //            if (api.getViewCache("selectedAgent")) {
        //                data = $.extend({}, data, { IdAgent: api.getViewCache("selectedAgent") });
        //            }
        //            var oDataArr = [];
        //            api.getActivityCount(data, function (result) {

        //                $.each(api.getViewCache("selectedActivities"), function (ind, ele) {
        //                    var arrActivity = api.getActivityType().filter(function (activity) {
        //                        return activity.Value == ele;
        //                    });
        //                    var classname = ".main.l" + (ind + 1);
        //                    var oData = [];
        //                    $.each(result[arrActivity[0].Key], function (i, obj) {
        //                        var o = { "x": obj.Key, "y": obj.Value };
        //                        oData.push(o);
        //                    });
        //                    oDataArr.push({ className: classname, data: oData });

        //                });

        //                var tt = document.createElement('div'),
        //                leftOffset = -($('html').css('padding-left').replace('px', '') + $('body').css('margin-left').replace('px', '')),
        //                topOffset = -32;
        //                tt.className = 'ex-tooltip';

        //                document.body.appendChild(tt);

        //                var chartdata = {
        //                    "xScale": "time",
        //                    "yScale": "linear",
        //                    "main": oDataArr,
        //                    "yMin": 0
        //                };

        //                var opts = {
        //                    paddingLeft: 35,
        //                    paddingRight: 0,
        //                    axisPaddingTop: 5,
        //                    axisPaddingLeft: 5,
        //                    dataFormatX: function (x) {
        //                        return d3.time.format('%Y-%m-%d').parse(x);
        //                    },
        //                    tickFormatX: function (x) {
        //                        //we might want to format 
        //                        switch (mode) {
        //                            case 0: //day
        //                            case 1: //week
        //                                return d3.time.format('%m/%d')(x);
        //                            case 2:
        //                                return d3.time.format('%b %y')(x);
        //                        }
        //                    },
        //                    tickFormatY: function (y) {
        //                        if (y == parseInt(y)) { return y; }
        //                        return "";
        //                    },
        //                    mouseover: function (d) {
        //                        var tt_text = (mode != 2) ? d3.time.format('%m/%d')(d.x) + ' : ' + d.y : d3.time.format('%b %y')(d.x) + ' : ' + d.y;
        //                        var pos = $(this).offset();
        //                        $(tt).text(tt_text)
        //                        .css({ top: topOffset + pos.top, left: pos.left + leftOffset })
        //                        .show();

        //                    },
        //                    "mouseout": function (x) {
        //                        $(tt).hide();
        //                    }
        //                };

        //                if ($("#activity-xchart-sine").length > 0) {
        //                    new xChart('line-dotted', chartdata, '#activity-xchart-sine', opts);
        //                }
        //            });

        //        },

        getCountChart: function () {
            var mode = parseInt($("[name='mode']:checked").val() || 0);
            var data = { "mode": mode };
            if (api.getViewCache("selectedAgent")) {
                data = $.extend({}, data, { IdAgent: api.getViewCache("selectedAgent") });
            }
            api.getLeadCount(data, function (result) {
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
            });

        },

        navigateToCalendar: function () {
            UIManager.navigateTo("CalendarManager");
        },

        getUpcomingEvents: function () {

            api.getCalendarEvents({}, function (result) {
                var today = new Date();
                today.setHours(0, 0, 0, 0);

                result = result.filter(function (evt) {
                    return (new Date(evt.StartDate)).getTime() >= today.getTime() &&
                        evt.IdEventStatus != 100;
                });

                // Display only Scheduled Event;
                result = result.filter(function (evt) {
                    return (evt.IdEventStatus == 10);
                });

                result.sort(function (a, b) {
                    var x = new Date(a.StartDate);
                    var y = new Date(b.StartDate);
                    return (x >= y) ? 1 : -1;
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

                        isMobile: config.isMobile
                    };

                    eventsData = UIManager.getTemplate({ path: "misc/", template: "event", data: context });
                    $("#upcomingEvents").html(eventsData);
                }
            });
        },

        getLeadMessage: function () {
            //this function is called on click of btnMore as well as first time from the render
            var count = $("#latestMessages > div").length + 9;

            api.getLeadMessage(count, function (result) {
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