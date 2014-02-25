define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "dashboard", data: options }));

            UIManager.formatView(this);
            //initialize message template
            api.getLeadMessage(function (result) {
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
                    isMobile: options.isMobile
                };

                $("#latestMessages").html(UIManager.getTemplate({ path: "misc/", template: "message", data: context }));
                $("#mesNum").html(result.length);
            });

            api.getLeadStatusCount(function (result) {
                var context = { records: result };
                $("#leadStatusCount").html(UIManager.getTemplate({ path: "misc/", template: "leadstatuscount", data: context }));
            });

            api.getLeadCount(function (result) {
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
                    dataFormatX: function (x) { return d3.time.format('%Y-%m-%d').parse(x); },
                    //tickFormatX: function (x) { return d3.time.format('%m/%d')(x) + ", " + d3.time.format('%a')(x); },
                    tickFormatX: function (x) { return d3.time.format('%m/%d')(x); },
                    tickFormatY: function (y) {
                        if (y == parseInt(y)) { return y; }
                        return "";
                    },
                    mouseover: function (d, i) {
                        var pos = $(this).offset();
                        $(tt).text(d3.time.format('%m/%d')(d.x) + ' : ' + d.y)
                .css({ top: topOffset + pos.top, left: pos.left + leftOffset })
                .show();
                    },
                    "mouseout": function (x) { $(tt).hide(); }
                };

                if ($("#xchart-sine").length > 0) {
                    new xChart('line-dotted', data, '#xchart-sine', opts);
                }
            });

            //initialize calendar
            $("#myCalendar").fullCalendar({
                header: {
                    left: "prev,next",
                    center: "title",
                    right: "month"
                },
                height: 400,
                editable: true,
                droppable: true,
                drop: function (date, allDay) {
                    var copiedEventObject, originalEventObject;
                    originalEventObject = $(this).data('eventObject');
                    copiedEventObject = $.extend({}, originalEventObject);
                    copiedEventObject.start = date;
                    copiedEventObject.allDay = allDay;
                    $("#myCalendar").fullCalendar('renderEvent', copiedEventObject, true);
                    if ($("#drop-remove").is(":checked")) {
                        return $(this).remove();
                    }
                },
                events: [
                    {
                        title: "CRM Demo",
                        start: new Date(2014, 0, 14)
                    }
                ]
            });

            return this;
        },

        events: {
            "click .btn-lead-detail": "navigateToDetail",
            "click .listing-title": "openListingUrl",
            "click .glyph": "navigateToLead"
        },

        navigateToDetail: function (e) {
            var id = $(e.target).data("id");
            UIManager.navigateToDetail("LeadDetail", id);
        },

        navigateToLead: function (e) {
            var status = (!$(e.target).is("i")) ? $(e.target).data("status") : $(e.target).parent().data("status");
            switch (status) {
                case "Engage":
                    status = "Pending";
                    break;
                case "Non":
                    status = "Removed";
                    break;
            }
            //console.log(status);
            UIManager.navigateToLead("leadManager", status);
        },

        openListingUrl: function (e) {
            UIManager.openExternalUrl($(e.target).data("url"));
        }
    });
});