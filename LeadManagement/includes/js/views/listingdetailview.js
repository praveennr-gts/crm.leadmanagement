define(["mustache", "uimanager", "api", "mobile", "config", "modals/calendar-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, calendarManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);
            this.render(options);
            console.log(api.getViewCache("idListing"));
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "listingdetail", data: options }));
            UIManager.formatView(this);
            this.loadListingData();

            return this;
        },

        events: {

        },

        loadListingData: function () {
            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: listingResult });
                $("#dataListing").html(listinghtml);
            });

            api.getCalendarEvents({}, function (data) {
                var sourceArr = [];

                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.StartDate, end: l.EndDate, description: l.Description, idlead: l.IdLead, isprivate: l.IsPrivate, idevent: l.IdCalendarEvent, eventstatus: l.IdEventStatus });
                });
                console.log(sourceArr);
                $("#showingCalendar").fullCalendar({
                    header: {
                        left: "prev,next",
                        center: "title",
                        right: "month,agendaWeek,agendaDay"
                    },
                    //defaultView: "agendaWeek",
                    height: 250,
                    editable: true,
                    droppable: true,
                    events: sourceArr,
                    eventRender: function (event, element, view) {
                        if (view.name == "month") element.find(".ui-resizable-handle").remove();
                    },
                    eventClick: function (event) {
                        editEvent(event);
                    },
                    eventResize: function (event) {
                        if (event.eventstatus == 10)
                            updateEvent(event);
                    },
                    eventDrop: function (event) {
                        if (event.eventstatus == 10)
                            updateEvent(event);
                    }

                });

                $(".iButton-icons").iButton({
                    labelOn: "<i class='icon-table'></i>",
                    labelOff: "<i class='icon-bar-chart'></i>",
                    handleWidth: 30,
                    change: function ($input) {
                        var checked = $input.is(":checked") ? true : false;
                        if (checked) {
                            $("#showingList").show();
                            $("#showingCalendar").hide();
                        }
                        else {
                            $("#showingList").hide();
                            $("#showingCalendar").fullCalendar("render").show();
                        }
                    }
                });


                if (sourceArr.length <= 10) {
                    $("#showall").closest("tr").hide();
                }

                $("#showingCalendar").hide();
                $("#showingList table").find('tr.datarow:gt(10)').hide();
            });
        }

    });
});