define(["uimanager", "api", "config", "addonmanager", "backbone"], function (UIManager, api, config, AddonManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            console.log(config);
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                me.render(options);
                api.setViewCache("selectedActivities", [ActivityTypeEnum.CALLED, ActivityTypeEnum.EMAILSENT]);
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

        renderBrowser: function (options) {
            var view = this;
            var adminMode = (api.getUserType() == "Broker");
            var getUpcomingEvents = $.proxy(this.getUpcomingEvents, this);
            var getCountChart = $.proxy(this.getCountChart, this);
            var getActivityChart = $.proxy(this.getActivityChart, this);
            var getLeadStatusCount = $.proxy(this.getLeadStatusCount, this);
            var getLeadMessage = $.proxy(this.getLeadMessage, this);
            var buildWidget = $.proxy(this.buildWidget, this);
            var loadTab = $.proxy(this.loadTab, this);
            var $el = this.$el;


            require(["goog!visualization,1,packages:[corechart]"], function () {
                options = $.extend({}, config, options, { AdminMode: adminMode });

                $el.html(UIManager.getTemplate({ template: "dashboard", data: options }));

                getUpcomingEvents();
                getLeadMessage();
                loadTab();
                api.getViewCache("addon").getFollowUps(); //gts users

                api.getViewCache("addon").init();

                //we will move later widget initialization from here to custom view file...
                if ($("widgets")) {
                    buildWidget();
                }


                UIManager.formatView(this);

                $("#leadsummary [data-toggle=crm-buttons]").data("action", getCountChart);

                $("body").on('click', '[data-toggle=crm-buttons]', function (e) {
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
                        $btngroup.data("action")();
                        e.preventDefault();
                    }
                });
            });
        },

        renderMobile: function (options) {
            var adminMode = (api.getUserType() == "Broker");

            options = $.extend({}, config, options, { AdminMode: adminMode });
            this.$el.html(UIManager.getTemplate({ template: "dashboard", data: options }));

            this.getUpcomingEvents();
            this.getLeadMessage();
            this.getLeadStatusCount();
            this.getCountChart();

            UIManager.formatView(this);

            //custom button-group click event for accelerating mobile devices
            $("body").on('click', '[data-toggle=crm-buttons]', function (e) {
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
        },

        events: {
            "click .btn-lead-detail": "navigateToDetail",
            "click .listing-title": "openListingUrl",
            "click .leadstatus": "navigateToLead",
            "click #btnMore": "getLeadMessage",
            "click #btnViewCalendar": "navigateToCalendar",
            "click #dashboardTabs li > a": "loadTab",
            "click .events": "loadEvents",
            "click #btnCompleted": "completeEvent"
        },
        buildWidget: function () {
            //we should add here page? 
            api.getCustomWidgets({}, function (result) {
                var widgets = result.Data.widgets;
                api.setViewCache("widgets", widgets);
                //change here...

            });
            var widgetConfig = [{ "type": "video",
                "url": "https://www.youtube.com/embed/UyE-VUTeNqY",
                "section": "Video player for company message",
                "position": "left"
            },
                { "type": "banner", "section": "Rotating banner", "position": "center", "links":
                    [{ "imageUrl": "https://s3.amazonaws.com/gtslistings/[7f7219d1-ccd8-478f-bf10-318d30630ab3]banner1.png", "url": "http://www.njrealtor.com/wp-content/uploads/2015/09/Form-118-Draft.pdf" },
                        { "imageUrl": "http://free-hq-wallpapers.com/wp-content/uploads/2009/08/Clown-Fish-640x240.jpg", "url": "http://www.google.com" },
                        { "imageUrl": "", "url": "" },
                        { "imageUrl": "", "url": "" },
                        { "imageUrl": "", "url": ""}]
                }, { "type": "banner", "section": "Rotating banner", "position": "right",
                    "links": [{ "imageUrl": "http://www.blackberrygood.com/uploads/allimg/110419/2-1104192156130-L.jpg", "url": "google.com" },
                        { "imageUrl": "http://www.obilesky.com/wallpapers/allimg/c110905/13151Z911JC0-41215.jpg", "url": "google.com"}]
                }];

            $.each(widgetConfig, function (ind, section) {
                //remove empty links 
                if (section.type == "banner" && section.links.length > 0) {
                    section.links = section.links.filter(function (link) {
                        return link.imageUrl != "";
                    });
                    $.each(section.links, function (i, ele) {
                        ele["index"] = i;
                        ele["displayindex"] = i + 1;
                    });
                }
            });
            var bannerLeft = widgetConfig.filter(function (ele) {
                return ele.position == "left";
            })[0];

            var bannerCenter = widgetConfig.filter(function (ele) {
                return ele.position == "center";
            })[0];
            var bannerRight = widgetConfig.filter(function (ele) {
                return ele.position == "right";
            })[0];

            console.log({ bannerLeft: bannerLeft, bannerCenter: bannerCenter, bannerRight: bannerRight });

            $("#widgets").html(UIManager.getTemplate({ path: "misc/", template: "renderwidget", data: { widgetConfig: { bannerLeft: bannerLeft, bannerCenter: bannerCenter, bannerRight: bannerRight}} })).carousel({ interval: false });


        },
        loadTab: function (e) {
            //TODO: change the logic the click happens before the class is changed...
            var tab = (e) ? $(e.currentTarget).attr("href") : $("#dashboardTabs li.active > a").attr("href");

            api.getViewCache("addon").loadTab(tab);

            if (tab == "#leadsummary") {
                this.getLeadStatusCount();
                this.getCountChart();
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

            var data = {};
            api.getLeadStatusCount(data, function (response) {
                if (response.Status) {
                    var result = response.Data.leadStatusCount;
                    var context = { records: result };
                    $("#leadStatusCount").html(UIManager.getTemplate({ path: "misc/", template: "leadstatuscount", data: context }));
                }
            });
        },

        getCountChart: function () {
            var mode = parseInt($("[name='mode']:checked").val() || 0);
            var data = { "mode": mode };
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
                        var allowUpdate = (evt.AllowUpdate == "Y");
                        if (allowUpdate) {
                            if (eventdate.getTime() < today.getTime()) {
                                evt.Status = "past";
                            } else {
                                if (eventdate.getFullYear() == today.getFullYear() && eventdate.getMonth() == today.getMonth() && eventdate.getDate() == today.getDate()) {
                                    evt.Status = "current";
                                } else {
                                    evt.Status = "future";
                                }
                            }
                        } else {
                            evt.Status = "disabled";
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


                    result.sort(function (a, b) {
                        var x = new Date(a.StartDate);
                        var y = new Date(b.StartDate);
                        if (status == 0) {
                            return (x <= y) ? 1 : -1;
                        } else {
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
                                    var cls = "";
                                    var style = "cursor:pointer";
                                    var title = "Mark as Completed";
                                    switch (status) {
                                        case "past":
                                            {
                                                cls = 'avatar red tip';
                                                break;
                                            }
                                        case "current":
                                            {
                                                cls = 'avatar yellow tip';
                                                break;
                                            }
                                        case "future":
                                            {
                                                cls = 'avatar blue tip';
                                                break;
                                            }
                                        case "disabled":
                                            {
                                                cls = "avatar gray";
                                                style = title = "";
                                                break;
                                            }
                                    }
                                    return '<div class="' + cls + '" id="btnCompleted" style="' + style + '" title="' + title + '" ><i class="icon-volume-up"></i></div>';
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
            if ($("#latestMessages").length > 0) {
                var count = $("#latestMessages > div").length + 9;


                api.getLeadMessage(count, function (response) {
                    if (response.Status) {
                        var result = response.Data.leadMessage;
                        var eof = response.Data.eof;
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

                        if (eof) btn_more.hide();
                        $("#mesNum").html($("#latestMessages > div").length - 1);
                    }

                });
            }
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