define(["uimanager", "api", "config", "backbone"], function (UIManager, api, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);

        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "dashboard", data: options }));

            UIManager.formatView(this);

            //initialize message template
            $("#latestMessages").data("isMobile", options.isMobile);
            this.getLeadMessage();
            this.getUpcomingEvents();

            api.getLeadStatusCount(function (result) {
                var context = { records: result };
                $("#leadStatusCount").html(UIManager.getTemplate({ path: "misc/", template: "leadstatuscount", data: context }));
            });
            this.getChart();
            //            initialize calendar
            //            $("#myCalendar").fullCalendar({
            //                header: {
            //                    left: "prev,next",
            //                    center: "title",
            //                    right: "month"
            //                },
            //                height: 400,
            //                editable: true,
            //                droppable: true,
            //                drop: function (date, allDay) {
            //                    var copiedEventObject, originalEventObject;
            //                    originalEventObject = $(this).data('eventObject');
            //                    copiedEventObject = $.extend({}, originalEventObject);
            //                    copiedEventObject.start = date;
            //                    copiedEventObject.allDay = allDay;
            //                    $("#myCalendar").fullCalendar('renderEvent', copiedEventObject, true);
            //                    if ($("#drop-remove").is(":checked")) {
            //                        return $(this).remove();
            //                    }
            //                },
            //                events: [
            //                    {
            //                        title: "CRM Demo",
            //                        start: new Date(2014, 0, 14)
            //                    }
            //                ]
            //            });

            return this;
        },

        events: {
            "click .btn-lead-detail": "navigateToDetail",
            "click .listing-title": "openListingUrl",
            "click .glyph": "navigateToLead",
            "click #btnMore": "getLeadMessage",
            "change input[name='mode']": "getChart",
            "click #btnViewCalendar": "navigateToCalendar"
        },

        getChart: function () {
            var mode = parseInt($("[name='mode']:checked").val() || 0);

            api.getLeadCount(mode, function (result) {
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
                ]
                };
                var opts = {
                    paddingLeft: 25,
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
                    mouseover: function (d, i) {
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
                result = result.filter(function (evt) {
                  return (new Date(evt.StartDate)).getTime() >= (new Date()).getTime();
                });
                var eventsData = "No Upcoming Events";
                if (result.length > 0) {
                    var context = {
                        event: result.length > 10 ? result.slice(0, 10) : result,
                        wrappedDate: function () {
                            return function (text, render) {
                                var date = render(text).split(" ")[0].split("/");
                                var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                                var day = (date[1].length == 1) ? "0" + date[1] : date[1];
                                month = month[date[0]];

                                return "<span>" + day + "</span>" + month;
                            };
                        },
                        wrappedFromTo: function () {
                            return function (text, render) {
                                var isAllDay = render(text).split(",")[0];
                                var startDate = render(text).split(",")[1];
                                var endDated = render(text).split(",")[2];
                                if (isAllDay == "Y") return "<span>All Day</span>";

                                var fromTime = startDate.split(" ")[1];
                                fromTime = fromTime.split(":")[0] + ":" + fromTime.split(":")[1] + " " + startDate.split(" ")[2];

                                var toTime = endDated.split(" ")[1];
                                toTime = toTime.split(":")[0] + ":" + toTime.split(":")[1] + " " + endDated.split(" ")[2];

                                return "<span>" + " from " + fromTime + " to " + toTime + "</span>";
                            };
                        },

                        isMobile: config.isMobile
                    };
                    eventsData = UIManager.getTemplate({ path: "misc/", template: "event", data: context });
                    $("#evtNum").html(context.event.length);
                }

                $("#upcomingEvents").html(eventsData);


            });
        },
        getLeadMessage: function (e) {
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
            var id = $(e.target).data("id");
            UIManager.navigateTo("leaddetail", { id: id });
        },

        navigateToLead: function (e) {
            var status = $(e.target).closest("li").data("status");
            UIManager.navigateTo("leadmanager", { status: status });
        },

        openListingUrl: function (e) {
            UIManager.openExternalUrl($(e.target).data("url"));
        }
    });
});