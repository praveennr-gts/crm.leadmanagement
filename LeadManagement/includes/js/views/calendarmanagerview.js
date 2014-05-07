define(["mustache", "uimanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];
            this.render(options);
            this.initTools();
        },

        initTools: function () {
            var startDate = getTodayDate("yyyy-mm-dd");

            api.getLeads({ "mode": 0 }, function (result) {
                UIManager.loadModal('modal-add-event', { "leads": result });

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

        //        render: function (options) {
        //            if (options.isMobile) {
        //                this.renderMobile(options);
        //            } else {
        //                this.renderBrowser(options);
        //            }
        //            return this;
        //        },

        render: function (options) {
            var formatTime = $.proxy(this.formatTime, this);
            var changeTime = $.proxy(this.changeTime, this);
            var validateTime = $.proxy(this.validateTime, this);
            var setAllDay = { "N": false, "Y": true };

            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
            UIManager.formatView(this);

            api.getCalendarEvents({}, function (data) {
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.StartDate, end: l.EndDate, allDay: setAllDay[l.isAllDay], description: l.Description, idlead: l.IdLead, isprivate: l.IsPrivate, calendarevent: l.IdCalendarEvent });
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
                        //element.resizable = false;
                        //element.resizable("option", "disabled", true);
                            element.find(".ui-resizable-handle").remove();
                    },
                    eventClick: function (event, jsEvent, view) {
                        var title = event.title;
                        var calendarevent = event.calendarevent;
                        var description = $.trim(event.description) || "";
                        var date = $.fullCalendar.formatDate(event.start, "M/d/yyyy");
                        var startdate = $.fullCalendar.formatDate(event.start, "M/d/yyyy h:mm:ss TT");
                        var enddate = $.fullCalendar.formatDate(event.end, "M/d/yyyy h:mm:ss TT");
                        var idlead = event.idlead || "";
                        var isprivate = event.isprivate;
                        var isallday = event.allDay;
                        var starttime = formatTime(startdate);
                        var endtime = formatTime(enddate);

                        var modal = UIManager.getModal(
                                    'modal-add-event',
                                    { "title": "Edit Event", "eventTitle": title, "description": description, "date": date, "idLead": idlead, "isPrivate": isprivate, "startTime": starttime, "endTime": endtime },
                                    function (formData, modalComplete) {
                                        if (!formData.isAllDay) { formData.isAllDay = "N" }
                                        formData = $.extend({}, formData, { "title": formData.eventTitle, "startDate": formData.date + " " + formData.startTime, "endDate": formData.date + " " + formData.endTime, "idevent": calendarevent });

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
                                );

                        if (isallday) {
                            modal.find(".icheck").iCheck("check");
                            $("#frm_activity").find(".ev-time").hide();
                        }

                        validateTime(starttime);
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
            $("body").on("click.setAllDay", ".all-day", function (e) {
                if (show) {
                    $(this).find(".icheck").iCheck("check");
                    $("#frm_activity").find(".ev-time").hide().find("select").val("");
                    $.uniform.update(".uniform");
                    show = false;
                } else {
                    $(this).find(".icheck").iCheck("uncheck");
                    $("#frm_activity").find(".ev-time").show();
                    show = true;
                }
            });
            $("body").on("ifChanged.setAllDay", ".icheck", function (e) {
                if (show) {
                    $(this).iCheck("check");
                    $("#frm_activity").find(".ev-time").hide().find("select").val("");
                    $.uniform.update(".uniform");
                    show = false;
                } else {
                    $(this).iCheck("uncheck");
                    $("#frm_activity").find(".ev-time").show();
                    show = true;
                }
            });

            $("body").on("change", "#Start", function (e) {
                var value = $(this).val();
                validateTime(value);
            });

            return this;
        },

        events: {
            "click #btn_addEvent": "addEvent"
        },

//        renderMobile: function (options) {
//            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
//            UIManager.formatView(this);
//        },

//        renderBrowser: function (options) {
//            var formatTime = $.proxy(this.formatTime, this);
//            var changeTime = $.proxy(this.changeTime, this);
//            var validateTime = $.proxy(this.validateTime, this);
//            var setAllDay = { "N": false, "Y": true };

//            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
//            UIManager.formatView(this);

//            api.getCalendarEvents({}, function (data) {
//                var sourceArr = [];
//                $.each(data, function (i, l) {
//                    sourceArr.push({ title: l.Title, start: l.StartDate, end: l.EndDate, allDay: setAllDay[l.isAllDay], description: l.Description, idlead: l.IdLead, isprivate: l.IsPrivate, calendarevent: l.IdCalendarEvent });
//                });

//                $("#myCalendar").fullCalendar({
//                    header: {
//                        left: "prev,next",
//                        center: "title",
//                        right: "month,agendaWeek,agendaDay"
//                    },
//                    height: 600,
//                    editable: true,
//                    droppable: true,
//                    events: sourceArr,
//                    eventRender: function (event, element, view) {
//                        if (view.name == "month")
//                        //element.resizable = false;
//                        //element.resizable("option", "disabled", true);
//                            element.find(".ui-resizable-handle").remove();
//                    },
//                    eventClick: function (event, jsEvent, view) {
//                        var title = event.title;
//                        var calendarevent = event.calendarevent;
//                        var description = $.trim(event.description) || "";
//                        var date = $.fullCalendar.formatDate(event.start, "M/d/yyyy");
//                        var startdate = $.fullCalendar.formatDate(event.start, "M/d/yyyy h:mm:ss TT");
//                        var enddate = $.fullCalendar.formatDate(event.end, "M/d/yyyy h:mm:ss TT");
//                        var idlead = event.idlead || "";
//                        var isprivate = event.isprivate;
//                        var isallday = event.allDay;
//                        var starttime = formatTime(startdate);
//                        var endtime = formatTime(enddate);

//                        var modal = UIManager.getModal(
//                                    'modal-add-event',
//                                    { "title": "Edit Event", "eventTitle": title, "description": description, "date": date, "idLead": idlead, "isPrivate": isprivate, "startTime": starttime, "endTime": endtime },
//                                    function (formData, modalComplete) {
//                                        if (!formData.isAllDay) { formData.isAllDay = "N" }
//                                        formData = $.extend({}, formData, { "title": formData.eventTitle, "startDate": formData.date + " " + formData.startTime, "endDate": formData.date + " " + formData.endTime, "idevent": calendarevent });

//                                        api.editCalendarEvent(formData, function (result) {
//                                            modalComplete(result);
//                                            if (result.Status) {
//                                                event.title = formData.title;
//                                                event.start = formData.startDate;
//                                                event.end = formData.endDate;
//                                                event.allDay = setAllDay[formData.isAllDay];
//                                                event.description = formData.description;
//                                                event.idlead = formData.idLead;
//                                                event.isprivate = formData.isPrivate;
//                                                event.calendarevent = formData.idevent;
//                                                $('#myCalendar').fullCalendar('updateEvent', event);
//                                            }
//                                        });
//                                    }
//                                );

//                        if (isallday) {
//                            modal.find(".icheck").iCheck("check");
//                            $("#frm_activity").find(".ev-time").hide();
//                        }

//                        validateTime(starttime);
//                        modal.modal("show");
//                    },
//                    eventResize: function (event) {
//                        changeTime(event);
//                    },
//                    eventDrop: function (event) {
//                        changeTime(event);
//                    }

//                });
//            });

//            var show = true;
//            $("body").on("click.setAllDay", ".all-day", function (e) {
//                if (show) {
//                    $(this).find(".icheck").iCheck("check");
//                    $("#frm_activity").find(".ev-time").hide().find("select").val("");
//                    $.uniform.update(".uniform");
//                    show = false;
//                } else {
//                    $(this).find(".icheck").iCheck("uncheck");
//                    $("#frm_activity").find(".ev-time").show();
//                    show = true;
//                }
//            });
//            $("body").on("ifChanged.setAllDay", ".icheck", function (e) {
//                if (show) {
//                    $(this).iCheck("check");
//                    $("#frm_activity").find(".ev-time").hide().find("select").val("");
//                    $.uniform.update(".uniform");
//                    show = false;
//                } else {
//                    $(this).iCheck("uncheck");
//                    $("#frm_activity").find(".ev-time").show();
//                    show = true;
//                }
//            });

//            $("body").on("change", "#Start", function (e) {
//                var value = $(this).val();
//                validateTime(value);
//            });

//            return this;
//        },

        addEvent: function (e) {
            var setAllDay = { "N": false, "Y": true };
            var validateTime = $.proxy(this.validateTime, this);
            var modal = UIManager.getModal(
                    'modal-add-event',
                    { "title": "Add Event", "eventTitle": "", "description": "", "date": "", "idLead": "", "isPrivate": "N", "startTime": "", "endTime": "" },
                    function (formData, modalComplete) {
                        if (!formData.isAllDay) { formData.isAllDay = "N" }
                        formData = $.extend({}, formData, { "title": formData.eventTitle, "startDate": formData.date + " " + formData.startTime, "endDate": formData.date + " " + formData.endTime });

                        api.addCalendarEvent(formData, function (result) {
                            modalComplete(result);
                            if (result.Status) {
                                var source = [];
                                var event = {};
                                event.title = formData.title;
                                event.start = formData.startDate;
                                event.end = formData.endDate;
                                event.allDay = setAllDay[formData.isAllDay];
                                event.description = formData.description;
                                event.idlead = formData.idLead;
                                event.isprivate = formData.isPrivate;
                                event.calendarevent = result.Data.IdCalendarEvent;
                                source.push(event);
                                $('#myCalendar').fullCalendar('addEventSource', source);
                            }
                        });
                    }
            );
            validateTime("12:00 AM");

            modal.find(".icheck").iCheck("uncheck");
            modal.find(".ev-time").show();
            modal.modal("show");
        },

        formatTime: function (date) {
            var arr = date.split(" ");
            var time = arr[1].split(":");
            if (parseInt(time[1]) < 30) time[1] = "00";
            else time[1] = "30"
            return time[0] + ":" + time[1] + " " + arr[2];
        },

        changeTime: function (event) {
            var fomrData, isAllDay;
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
            formData = { "title": title, "description": description, "startDate": startdate, "endDate": enddate, "idLead": idlead, "isPrivate": isprivate, "isAllDay": isAllDay, "idevent": calendarevent };

            api.editCalendarEvent(formData, function (result) {
                UIManager.promptResult(result, "Edit time");
                if (result.Status) {
                    $('#myCalendar').fullCalendar('updateEvent', event);
                }
            });
        },

        validateTime: function (value) {
            var index = this.timeArr.indexOf(value);
            $("#End option").removeAttr("disabled");
            for (var i = 0; i < index + 1; i++) {
                $("#End option").eq(i).attr("disabled", "disabled");
            }
        }

    });
});