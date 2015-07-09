define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var calendarManager = {};
    var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];

    calendarManager.editEvent = function (event, modalOptions, callback) {
        var setAllDay = { "N": false, "Y": true };
        //adding new parameter options to pass default pre-set values for modal - for IdLead from lead detail @Irina
        modalOptions = $.extend({
            "title": "Edit/Delete Event",
            "eventTitle": "",
            "description": "",
            "date": "",
            "idLead": "",
            "isPrivate": "N",
            "allowUpdate": false,
            "startTime": "9:00 AM",
            "endTime": "9:30 AM"
        }, modalOptions);
        var modalCallback;
        if (!modalOptions.allowUpdate) {

            modalOptions.title = "View Event";
            modalCallback = function (formData, modalComplete) {
                return;
            };
        } else {
            modalCallback = function (formData, modalComplete) {
                if (!formData.isAllDay) formData.isAllDay = "N";

                formData = $.extend({}, formData, { "title": formData.eventTitle,
                    "startDate": formData.date + " " + formData.startTime,
                    "endDate": formData.date + " " + formData.endTime,
                    "idevent": modalOptions.idevent,
                    "IdEventStatus": modalOptions.status
                });
                if (formData.submittype == "delete") {
                    api.deleteCalendarEvent({ "idevent": modalOptions.idevent }, function (result) {
                        //TODO: should we change the title to Edit/Delete - this way the prompt will say success Edit/Delete...?
                        modalComplete(result);
                        if (result.Status)
                            if (callback) callback(formData, event);
                    });

                } else if (formData.submittype == "completed") {
                    api.markCalendarEventAsCompleted({ "idevent": modalOptions.idevent }, function (result) {
                        modalComplete(result);
                        if (result.Status)
                            if (callback) callback(formData, event);
                    });

                } else {
                    api.editCalendarEvent(formData, function (result) {
                        modalComplete(result);
                        if (result.Status)
                            if (callback) callback(formData, event);
                    });
                }
            };
        }



        var modalInit = function (modal) {

            if (modalOptions.status == 10) modal.find(".modal-footer .btn").show();
            if (modalOptions.status == 100) modal.find(".modal-footer .btn").hide().end().find(".btn[data-submittype='delete'], .btn[data-dismiss='modal']").show();
            if (!modalOptions.allowUpdate) modal.find(".modal-footer .btn").hide().end().find(".btn-close").html("Close").show();
            if (modalOptions.isallday == "Y") {
                modal.find(".icheck").iCheck("check");
                $("#frm_activity").find(".ev-time").hide();
            }
        };

        var modal = modalLoad(modalCallback, modalOptions, modalInit);
        return modal;

    };

    calendarManager.addEvent = function (callback, options) {
        var setAllDay = { "N": false, "Y": true };
        //adding new parameter options to pass default pre-set values for modal - for IdLead from lead detail @Irina
        var modalOptions = $.extend({
            "title": "Add Event",
            "eventTitle": "",
            "description": "",
            "date": "",
            "idLead": "",
            "isPrivate": "N",
            "startTime": "9:00 AM",
            "endTime": "9:30 AM"
        }, options);


        var modalCallback = function (formData, modalComplete) {
            if (!formData.isAllDay) formData.isAllDay = "N";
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
                    event.idevent = result.Data.IdCalendarEvent;
                    event.eventstatus = 10; //default status - Scheduled
                    source.push(event);

                    if (callback) callback(source);
                }
            });
        };

        var modalInit = function (modal) {

            modal.find(".modal-footer .btn").show().end().find(".btn[data-submittype='delete'], .btn[data-submittype='completed']").hide();
            modal.find(".icheck").iCheck("uncheck");
            modal.find(".ev-time").show();
        };

        modalLoad(modalCallback, modalOptions, modalInit);
    };

    calendarManager.validateTime = function (value, autoSetEndTime) {
        var index = timeArr.indexOf(value);
        $("#End option").removeAttr("disabled");
        for (var i = 0; i < index + 1; i++) {
            $("#End option").eq(i).attr("disabled", "disabled");
        }

        if (autoSetEndTime != false)
            $("#End").val(timeArr[index + 1]);

        $.uniform.update(".uniform");
    };

    calendarManager.formatTime = function (date) {
        var arr = date.split(" ");
        var time = arr[1].split(":");
        if (parseInt(time[1]) < 30) time[1] = "00";
        else time[1] = "30";
        return time[0] + ":" + time[1] + " " + arr[2];
    };

    function modalLoad(modalCallback, modalOptions, modalInit) {
        var setAllDay = { "N": false, "Y": true };
        //adding new parameter options to pass default pre-set values for modal - for IdLead from lead detail @Irina
        modalOptions = $.extend({
            "title": "Add Event",
            "eventTitle": "",
            "description": "",
            "date": "",
            "idLead": "",
            "isPrivate": "N",
            "allowUpdate": false,
            "startTime": "9:00 AM",
            "endTime": "9:30 AM"
        }, modalOptions);


        var loadModal = function (leads) {
            var modal = UIManager.loadModal('modal-add-event', { "leads": leads, "isMobile": config.isMobile }, modalOptions, modalCallback);

            if (!modal.loaded) {
                //$('.form_datetime').datetimepicker('setStartDate', null);

                var show = true;
                modal.on("ifChanged", ".icheck", function () {
                    if (show) {
                        $(this).iCheck("check");
                        $("#frm_activity").find(".ev-time").hide().find("#Start").val("9:00 AM").end().find("#End").val("9:30 AM");
                        $.uniform.update(".uniform");
                        show = false;
                    } else {
                        $(this).iCheck("uncheck");
                        $("#frm_activity").find(".ev-time").show();
                        show = true;
                    }
                });

                modal.on("click", ".all-day", function () {
                    $(".icheck").iCheck("toggle");
                });

                modal.on("change", "#Start", function () {
                    var value = $(this).val();
                    calendarManager.validateTime(value);
                });
            }

            modal.find(".modal-footer .btn-close").html("Cancel");
            modal.find(".modal-footer .btn").show().end().find("[data-submittype='delete']").hide();

            calendarManager.validateTime(modalOptions.startTime, false);
            modalInit(modal);

            modal.modal("show");
        };

        if (modalOptions.idLead && modalOptions.leadName) {
            loadModal([{ IdLead: modalOptions.idLead, Name: modalOptions.leadName}]);
        } else {
            api.getLeads({ "mode": 0 }, function (result) {
                loadModal(result.Data.leads);
            });
        }
    };

    return calendarManager;
});
