define(["mustache", "uimanager", "api", "mobile", "modals/calendar-manager", "config", "backbone"], function (Mustache, UIManager, api, mobile, calendarManager, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);

        },

        render: function (options) {
            var editEvent = $.proxy(this.editEvent, this);
            var updateEvent = $.proxy(this.updateEvent, this);
            var setAllDay = { "N": false, "Y": true };

            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
            UIManager.formatView(this);
            api.getRecurringCalendarEvents({}, function (response) {
                var eventById = response.Data.recurringEvents.filter(function (ele) {
                    return ele.IdRecurringEvent == 44; //for example
                });
                console.log(eventById[0]);
            });
            api.getCalendarEvents({}, function (response) {
                if (response.Status) {
                    var data = response.Data.calendarEvents;
                    var sourceArr = [];

                    $.each(data, function (i, l) {
                        sourceArr.push({ title: l.Title,
                            start: l.StartDate,
                            end: l.EndDate,
                            allDay: setAllDay[l.IsAllDay],
                            description: l.Description,
                            idlead: l.IdLead,
                            leadname: l.LeadName,
                            isprivate: l.IsPrivate,
                            allowUpdate: l.AllowUpdate,
                            idevent: l.IdCalendarEvent,
                            eventstatus: l.IdEventStatus,
                            className: (l.AllowUpdate == "Y") ? "" : "disabled",
                            editable: (l.AllowUpdate == "Y"),
                            backgroundColor: (l.AllowUpdate == "Y") ? "" : "olive"
                        });
                    });

                    $("#myCalendar").fullCalendar({
                        header: {
                            left: "prev,next",
                            center: "title",
                            right: "month,agendaWeek,agendaDay"
                        },
                        height: 600,
                        editable: true,
                        droppable: true,
                        events: sourceArr,
                        eventRender: function (event, element, view) {
                            if (view.name == "month") element.find(".ui-resizable-handle").remove();
                            if (event.eventstatus == 100) {
                                event.editable = false;
                                element.addClass("completed");
                            }
                            if ($(".iButton-icons").is(":checked")) element.css("visibility", "visible");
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
                }

            });

            $(".iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? true : false;
                    if (checked) {
                        $("#myCalendar").find(".completed").css("visibility", "visible");
                    }
                    else {
                        $("#myCalendar").find(".completed").css("visibility", "hidden");
                    }
                }
            });

            return this;
        },

        events: {
            "click #btn_addEvent": "addEvent"
        },

        addEvent: function () {
            calendarManager.addEvent(function (source) {
                $('#myCalendar').fullCalendar('addEventSource', source);
            });
        },

        editEvent: function (event) {
            var title = event.title;
            var idevent = event.idevent;
            var status = event.eventstatus;
            var description = $.trim(event.description) || "";
            var date = $.fullCalendar.formatDate(event.start, "M/d/yyyy");
            var startdate = $.fullCalendar.formatDate(event.start, "M/d/yyyy h:mm:ss TT");
            var enddate = $.fullCalendar.formatDate(event.end, "M/d/yyyy h:mm:ss TT");
            var idlead = event.idlead || "";
            var isprivate = event.isprivate;
            var isallday = event.allDay;
            var starttime = calendarManager.formatTime(startdate);
            var endtime;
            var setAllDay = { "N": false, "Y": true };
            var allowUpdate = event.allowUpdate;

            if (!enddate) endtime = date + " 11:30:00 PM";
            else endtime = calendarManager.formatTime(enddate);

            var modalOptions = {
                "title": "Edit/Delete Event",
                "eventTitle": title,
                "description": description,
                "date": date,
                "idLead": idlead,
                "isPrivate": isprivate,
                "startTime": starttime,
                "endTime": endtime,
                "idevent": idevent,
                "status": status,
                "allowUpdate": allowUpdate == "N" ? false : true,
                "isallday": (isallday) ? "Y" : "N"
            };
            var callback;
            if (allowUpdate == "N") {
                callback = function (formdata, event) {
                    return;
                };
            } else {
                callback = function (formData, event) {
                    switch (formData.submittype) {
                        case "delete":
                            $("#myCalendar").fullCalendar('removeEvents', event._id);
                            break;
                        case "completed":
                            $("#myCalendar").fullCalendar('removeEvents', event._id);
                            break;
                        default:
                            //edit itself
                            event.title = formData.title;
                            event.start = formData.startDate;
                            event.end = formData.endDate;
                            event.allDay = setAllDay[formData.isAllDay];
                            event.description = formData.description;
                            event.idlead = formData.idLead;
                            event.isprivate = formData.isPrivate;
                            event.idevent = formData.idevent;
                            $('#myCalendar').fullCalendar('updateEvent', event);
                            break;
                    }
                };

            }

            calendarManager.editEvent(event, modalOptions, callback);

        },

        updateEvent: function (event) {
            var formData, isAllDay;
            var title = event.title;
            var idevent = event.idevent;
            var status = event.status;
            var description = $.trim(event.description) || "";
            var startdate = $.fullCalendar.formatDate(event.start, "M/d/yyyy h:mm:ss TT");
            var enddate = $.fullCalendar.formatDate(event.end, "M/d/yyyy h:mm:ss TT");
            var idlead = event.idlead || "";
            var isprivate = event.isprivate;
            var isallday = event.allDay;

            if (isallday) isAllDay = "Y";
            else isAllDay = "N";

            formData = { "title": title, "description": description, "startDate": startdate, "endDate": (isAllDay == "Y") ? enddate.split(" ")[0] + " 11:30:00 PM" : enddate, "idLead": idlead, "isPrivate": isprivate, "isAllDay": isAllDay, "idevent": idevent, "IdEventStatus": status };

            api.editCalendarEvent(formData, function (result) {
                UIManager.promptResult(result, "Edit time");
                if (result.Status) {
                    $('#myCalendar').fullCalendar('updateEvent', event);
                }
            });
        }
    });
});