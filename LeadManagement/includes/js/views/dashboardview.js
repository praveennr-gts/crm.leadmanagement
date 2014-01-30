define(["uimanager", "api", "backbone"], function(UIManager, api)
{
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function(options)
        {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "Dashboard", data: options }));

            UIManager.formatView(this);
            //initialize message template
            api.getLeadMessage(function (result) {
                var context = {
                    message: result,
                    large: function () {
                        return function (text, render) {
                            var date = render(text).split(" ")[0].split("/");
                            var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                            var day = (date[1].length == 1) ? "0" + date[1] : date[1];
                            month = month[date[0]];

                            return "<span>" + day + "</span>" + month;
                        }
                    }
                };

                $("#latestMessages").html(UIManager.getTemplate({ path: "/includes/templates/misc/", template: "message", data: context }));
                $("#mesNum").html(result.length);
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
            "click .btn-lead-detail": "navigateToDetail"
        },

        navigateToDetail: function (e) {
            var id = $(e.target).data("id");
            UIManager.navigateToDetail("LeadDetail", id);        
        }
    });
});