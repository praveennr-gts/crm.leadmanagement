define(["mustache", "uimanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.oldSource = {};
            this.render(options);
            this.initTools();
        },

        initTools: function () {
            var startDate = getTodayDate("yyyy-mm-dd");
            //console.log(startDate);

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

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click #btn_addEvent": "addEvent"
        },

        renderMobile: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
            UIManager.formatView(this);
        },

        renderBrowser: function (options) {
            var loadEventData = $.proxy(this.loadEventData, this);
            var formatTime = $.proxy(this.formatTime, this);
            var changeTime = $.proxy(this.changeTime, this);
            var setAllDay = { "N": false, "Y": true };

            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
            UIManager.formatView(this);

            api.getCalendarEvents({}, function (data) {
                console.log(data);
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.StartDate, end: l.EndDate, allDay: setAllDay[l.isAllDay], description: l.Description, idlead: l.IdLead, isprivate: l.IsPrivate, calendarevent: l.IdCalendarEvent });
                });
                console.log(sourceArr);
                $("#myCalendar").fullCalendar({
                    header: {
                        left: "prev,next",
                        center: "title",
                        right: "month,agendaWeek,agendaDay"
                    },
                    height: 400,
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
                        console.log(starttime + ", " + endtime);

                        var modal = UIManager.getModal(
                                    'modal-add-event',
                                    { "title": "Edit Event", "eventTitle": title, "description": description, "date": date, "idLead": idlead, "isPrivate": isprivate, "startTime": starttime, "endTime": endtime },
                                    function (formData, modalComplete) {
                                        if (!formData.isAllDay) { formData.isAllDay = "N" }
                                        var st = formData.startTime.split(" ");
                                        var et = formData.endTime.split(" ");
                                        formData.startTime = st[0] + ":00 " + st[1];
                                        formData.endTime = et[0] + ":00 " + et[1];
                                        formData = $.extend({}, formData, { "title": formData.eventTitle, "startDate": formData.date + " " + formData.startTime, "endDate": formData.date + " " + formData.endTime, "idevent": calendarevent });
                                        console.log(formData);

                                        api.editCalendarEvent(formData, function (result) {
                                            modalComplete(result);
                                            //loadEventData();
//                                            if (result.Status) { 
//                                                event.title = formData.
//                                            }
                                        });
                                    }
                                );

                        if (isallday) {
                            modal.find(".icheck").iCheck("check");
                            $("#frm_activity").find(".ev-time").hide();
                        }

                        modal.modal("show");
                    },
                    eventResize: function (event) {
                        changeTime(event);
                    },
                    eventDrop: function (event) {
                        changeTime(event);
                    }

                });

                this.oldSource = sourceArr;
            });

            var show = true;
            $("body").on("click.setAllDay", ".all-day", function (e) {
                if (show) {
                    $(this).find(".icheck").iCheck("check");
                    $("#frm_activity").find(".ev-time").hide();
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
                    $("#frm_activity").find(".ev-time").hide();
                    show = false;
                } else {
                    $(this).iCheck("uncheck");
                    $("#frm_activity").find(".ev-time").show();
                    show = true;
                }
            });

        },

        addEvent: function (e) {
            var loadEventData = $.proxy(this.loadEventData, this);
            var modal = UIManager.getModal(
                    'modal-add-event',
                    { "title": "Add Event", "eventTitle": "", "description": "", "date": "", "idLead": "", "isPrivate": "N", "startTime": "", "endTime": "" },
                    function (formData, modalComplete) {
                        if (!formData.isAllDay) { formData.isAllDay = "N" }
                        var st = formData.startTime.split(" ");
                        var et = formData.endTime.split(" ");
                        formData.startTime = st[0] + ":00 " + st[1];
                        formData.endTime = et[0] + ":00 " + et[1];
                        formData = $.extend({}, formData, { "title": formData.eventTitle, "startDate": formData.date + " " + formData.startTime, "endDate": formData.date + " " + formData.endTime });
                        console.log(formData);

                        api.addCalendarEvent(formData, function (result) {
                            modalComplete(result);
                            //loadEventData();
                        });
                    }
            );
            modal.find(".icheck").iCheck("uncheck");
            modal.find(".ev-time").show();
            modal.modal("show");
        },

        //        loadEventData: function () {
        //            api.getCalendarEvents({}, function (data) {
        //                //console.log(data);
        //                var sourceArr = [];
        //                var setAllDay = { "N": false, "Y": true };

        //                $.each(data, function (i, l) {
        //                    sourceArr.push({ title: l.Title, start: l.StartDate, end: l.EndDate, allDay: setAllDay[l.isAllDay], description: l.Description, idlead: l.IdLead, isprivate: l.IsPrivate });
        //                });

        //                $("#myCalendar").fullCalendar("removeEventSource", this.oldSource);
        //                $("#myCalendar").fullCalendar("removeEvents");
        //                $("#myCalendar").fullCalendar("addEventSource", sourceArr);
        //                $("#myCalendar").fullCalendar("rerenderEvents");

        //                this.oldSource = sourceArr;
        //                //console.log(this.oldSource);
        //            });
        //        },

        formatTime: function (date) {
            var arr = date.split(" ");
            var time = arr[1].split(":");
            if (parseInt(time[1]) < 30) time[1] = "00";
            else time[1] = "30"
            return time[0] + ":" + time[1] + " " + arr[2];
        },

        changeTime: function (event) {
            var loadEventData = $.proxy(this.loadEventData, this);
            var fomrData, isAllDay;
            var title = event.title;
            var description = $.trim(event.description) || "";
            var startdate = $.fullCalendar.formatDate(event.start, "M/d/yyyy h:mm:ss TT");
            var enddate = $.fullCalendar.formatDate(event.end, "M/d/yyyy h:mm:ss TT");
            var idlead = event.idlead || "";
            var isprivate = event.isprivate;
            var isallday = event.allDay;

            if (isallday) isAllDay = "Y";
            else isAllDay = "N";
            formData = { "title": title, "description": description, "startDate": startdate, "endDate": enddate, "idLead": idlead, "isPrivate": isprivate, "isAllDay": isAllDay };
            //console.log(formData);

            api.editCalendarEvent(formData, function (result) {
                UIManager.promptResult(result, "Edit time");
                loadEventData();
            });
        }

    });
});