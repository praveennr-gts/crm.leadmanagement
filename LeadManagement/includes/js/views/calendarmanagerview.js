define(["mustache", "uimanager", "api", "mobile", "modals/calendar-manager", "config", "backbone"], function (Mustache, UIManager, api, mobile, calendarManager, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.initTools();
        },

        initTools: function () {
            var startDate = getTodayDate("yyyy-mm-dd");

            api.getLeads({ "mode": 0 }, function (result) {
                var modal = UIManager.loadModal('modal-add-event', { "leads": result });
                modal.find("[data-submittype='delete']").hide();

                $(".form_datetime").datetimepicker({
                    format: "m/d/yyyy",
                    autoclose: true,
                    startView: "month",
                    minView: "month",
                    maxView: "month",
                    todayBtn: true,
                    minuteStep: 15,
                    startDate: startDate,
                    pickerPosition: "bottom-left"
                });

            });
        },

        render: function (options) {
            var changeTime = $.proxy(this.changeTime, this);
            var setAllDay = { "N": false, "Y": true };

            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
            UIManager.formatView(this);

            api.getCalendarEvents({}, function (data) {
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ id: l.IdCalendarEvent, title: l.Title, start: l.StartDate, end: l.EndDate, allDay: setAllDay[l.isAllDay], description: l.Description, idlead: l.IdLead, isprivate: l.IsPrivate, calendarevent: l.IdCalendarEvent });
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
                        if (view.name == "month")
                            element.find(".ui-resizable-handle").remove();
                    },
                    eventClick: function (event) {
                        console.log(event);
                        var title = event.title;
                        var calendarevent = event.calendarevent;
                        var description = $.trim(event.description) || "";
                        var date = $.fullCalendar.formatDate(event.start, "M/d/yyyy");
                        var startdate = $.fullCalendar.formatDate(event.start, "M/d/yyyy h:mm:ss TT");
                        var enddate = $.fullCalendar.formatDate(event.end, "M/d/yyyy h:mm:ss TT");
                        var idlead = event.idlead || "";
                        var isprivate = event.isprivate;
                        var isallday = event.allDay;
                        var starttime = calendarManager.formatTime(startdate);
                        var endtime;

                        if (!enddate) endtime = date + " 11:30:00 PM";
                        else endtime = calendarManager.formatTime(enddate);

                        var modal = UIManager.getModal(
                                    'modal-add-event',
                                    { "title": "Edit/Delete Event", "calendarevent": calendarevent, "eventTitle": title, "description": description, "date": date, "idLead": idlead, "isPrivate": isprivate, "startTime": starttime, "endTime": endtime },
                                    function (formData, modalComplete) {
                                        if (!formData.isAllDay) {
                                            formData.isAllDay = "N";
                                        }
                                        formData = $.extend({}, formData, { "title": formData.eventTitle, "startDate": formData.date + " " + formData.startTime, "endDate": formData.date + " " + formData.endTime, "idevent": calendarevent });
                                        console.log(formData);
                                        if (formData.submittype == "delete") {

                                            api.deleteCalendarEvent({ "idevent": calendarevent }, function (result) {
                                                //TODO: should we change the title to Edit/Delete - this way the prompt will say success Edit/Delete...?
                                                modalComplete(result);
                                                $("#myCalendar").fullCalendar('removeEvents', calendarevent);
                                            });

                                        } else {

                                            api.editCalendarEvent(formData, function (result) {
                                                modalComplete(result);
                                                if (result.Status) {
                                                    event.title = formData.title;
                                                    event.start = formData.startDate;
                                                    event.end = formData.endDate;
                                                    event.allDay = setAllDay[formData.isAllDay];
                                                    event.description = formData.description;
                                                    event.idlead = formData.idLead;
                                                    event.isprivate = formData.isPrivate;
                                                    event.calendarevent = formData.idevent;
                                                    $('#myCalendar').fullCalendar('updateEvent', event);
                                                }
                                            });
                                        }
                                    });

                        modal.find("[data-submittype='delete']").show();

                        if (isallday) {
                            modal.find(".icheck").iCheck("check");
                            $("#frm_activity").find(".ev-time").hide();
                        }

                        calendarManager.validateTime(starttime);
                        modal.modal("show");
                    },
                    eventResize: function (event) {
                        changeTime(event);
                    },
                    eventDrop: function (event) {
                        changeTime(event);
                    }

                });

            });

            var show = true;
            $("body").on("click.setAllDay", ".all-day", function () {
                if (show) {
                    $(this).find(".icheck").iCheck("check");
                    $("#frm_activity").find(".ev-time").hide().find("#Start").val("12:00 AM").end().find("#End").val("11:30 PM");
                    $.uniform.update(".uniform");
                    show = false;
                } else {
                    $(this).find(".icheck").iCheck("uncheck");
                    $("#frm_activity").find(".ev-time").show();
                    show = true;
                }
            });
            $("body").on("ifChanged.setAllDay", ".icheck", function () {
                if (show) {
                    $(this).iCheck("check");
                    $("#frm_activity").find(".ev-time").hide().find("#Start").val("12:00 AM").end().find("#End").val("11:30 PM");
                    $.uniform.update(".uniform");
                    show = false;
                } else {
                    $(this).iCheck("uncheck");
                    $("#frm_activity").find(".ev-time").show();
                    show = true;
                }
            });

            $("body").on("change", "#Start", function () {
                var value = $(this).val();
                calendarManager.validateTime(value);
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

        changeTime: function (event) {
            var formData, isAllDay;
            var title = event.title;
            var calendarevent = event.calendarevent;
            var description = $.trim(event.description) || "";
            var startdate = $.fullCalendar.formatDate(event.start, "M/d/yyyy h:mm:ss TT");
            var enddate = $.fullCalendar.formatDate(event.end, "M/d/yyyy h:mm:ss TT");
            var idlead = event.idlead || "";
            var isprivate = event.isprivate;
            var isallday = event.allDay;

            if (isallday) isAllDay = "Y";
            else isAllDay = "N";
            formData = { "title": title, "description": description, "startDate": startdate, "endDate": (isAllDay == "Y") ? enddate.split(" ")[0] + " 11:30:00 PM" : enddate, "idLead": idlead, "isPrivate": isprivate, "isAllDay": isAllDay, "idevent": calendarevent };

            api.editCalendarEvent(formData, function (result) {
                UIManager.promptResult(result, "Edit time");
                if (result.Status) {
                    $('#myCalendar').fullCalendar('updateEvent', event);
                }
            });
        }
    });
});