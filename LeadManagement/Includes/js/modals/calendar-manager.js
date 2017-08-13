define(["uimanager", "api", "config", "moment"], function (UIManager, api, config, moment) {
    var calendarManager = {};
    var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];
    
    api.setViewCache("add", null);


    calendarManager.addEvent = function (callback, options) {
        var setAllDay = { "N": false, "Y": true };
        var setRepeat = { "N": false, "Y": true };

        //adding new parameter options to pass default pre-set values for modal - for IdLead from lead detail @Irina
        var modalOptions = $.extend({
            "title": "Add Event",
            "eventTitle": "",
            "description": "",
            "date": "",
            "idLead": "",
            "leadName": "",
            "isPrivate": "Y",
            "startTime": "9:00 AM",
            "endTime": "9:30 AM",
            "ListingTitle": "",
            "IdListing": ""
        }, options);

        api.setViewCache("add", true);

        var modalCallback = function (formData, modalComplete) {
            if (!formData.isAllDay) formData.isAllDay = "N";
            if (formData.isRepeating == "Y") {
                var days = repeatDays(formData.days);
                formData = $.extend({}, formData, {
                    "title": formData.eventTitle,
                    "startDate": formData.startDate + " " + formData.startTime,
                    "endDate": formData.endDate + " " + formData.endTime,
                    "repeatDays": (days != '') ? days : days
                });

                api.addRecurringCalendarEvent(formData, function (result) {
                    modalComplete(result);
                    if (result.Status) {
                        calendarManager.reloadEvents();
                    }
                });
            } else {
                formData = $.extend({}, formData, {
                    "title": formData.eventTitle,
                    "startDate": formData.date + " " + formData.startTime,
                    "endDate": formData.date + " " + formData.endTime,
                    "IdListing": modalOptions.IdListing
                });
                console.log(formData);
                api.addCalendarEvent(formData, function (result) {
                    modalComplete(result);
                    if (result.Status) {
                        var source = [];
                        var event = {};
                        event.eventType = "calendar";
                        event.title = formData.title;
                        event.start = formData.startDate;
                        event.end = formData.endDate;
                        event.allDay = setAllDay[formData.isAllDay];
                        event.description = formData.description;
                        event.idlead = formData.idLead;
                        event.leadname = formData.leadName;
                        event.isprivate = formData.isPrivate;
                        event.idevent = result.Data.IdCalendarEvent;
                        event.eventstatus = 10; //default status - Scheduled
                        source.push(event);

                        if (callback) callback(source);
                    }
                });
            }
        };

        var modalInit = function (modal) {
            //STATE 1: add event
            modal.attr({ 'state': 1, 'allday': false, 'repeat': false });
            //uncheck both "all day" and "repeat" inputs when modal is initialized
            modal.find(".js-uncheck").iCheck("uncheck");
        };

        modalLoad(modalCallback, modalOptions, modalInit);
    };

    calendarManager.addAODEvent = function (callback, options) {
        var setRepeat = { "N": false, "Y": true };

        //adding new parameter options to pass default pre-set values for modal - for IdLead from lead detail @Irina
        var modalOptions = $.extend({
            "title": "Add Availability",
            "date": "",
            "startTime": "9:00 AM",
            "endTime": "9:30 AM",
            "availability":true
        }, options);

        api.setViewCache("add", true);

        var modalCallback = function (formData, modalComplete) {
            
            if (formData.isRepeating == "Y") {
                
                formData = $.extend({}, formData, {
                    "startDate": formData.startDate + " " + formData.startTime,
                    "endDate": formData.endDate + " " + formData.endTime
                });
               
            } else {
                formData = $.extend({}, formData, {
                    "startDate": formData.date + " " + formData.startTime,
                    "endDate": formData.date + " " + formData.endTime
                });

            }
            console.log(formData);
            //return;
            api.addAssistantAvailability(formData, function (result) {
                modalComplete(result);
                if (result.Status) {
                    calendarManager.reloadEvents();
                }
            });
        };

        var modalInit = function (modal) {
            //STATE 1: add event
            modal.attr({ 'state': 1, 'allday': false, 'repeat': false });
            //uncheck both "all day" and "repeat" inputs when modal is initialized
            modal.find(".js-uncheck").iCheck("uncheck");
        };
        modalLoad(modalCallback, modalOptions, modalInit);
    };

    calendarManager.editEvent = function (event, modalOptions, callback) {
        var setAllDay = { "N": false, "Y": true };
        var setRepeat = { "N": false, "Y": true };
        //adding new parameter options to pass default pre-set values for modal - for IdLead from lead detail @Irina
        modalOptions = $.extend({
            "title": "Edit/Delete Event",
            "eventTitle": "",
            "description": "",
            "date": "",
            "idLead": "",
            "leadName": "",
            "isPrivate": "Y",
            "allowUpdate": false,
            "startTime": "9:00 AM",
            "endTime": "9:30 AM",
            "ListingTitle": "",
            "IdListing": ""
        }, modalOptions);

        api.setViewCache("add", false);

        var modalCallback;
        if (!modalOptions.allowUpdate) {
            modalOptions.title = "View Event";
            modalCallback = function (formData, modalComplete) {
                return;
            };
        } else {
            modalCallback = function (formData, modalComplete) {
                var checked = $("input[name='isRepeating']").is(':checked');
                if (!formData.isAllDay) formData.isAllDay = "N";
                if (formData.isRepeating == "Y" && checked) {
                    var days = repeatDays(formData.days);
                    formData = $.extend({}, formData, {
                        "idrecurringevent": modalOptions.idRecurringEvent,
                        "title": formData.eventTitle,
                        "startDate": formData.startDate + " " + formData.startTime,
                        "endDate": formData.endDate + " " + formData.endTime,
                        "repeatDays": (days != '') ? days : days,
                        "idevent": modalOptions.idevent,
                        "IdEventStatus": modalOptions.status
                    });
                } else {
                    formData = $.extend({}, formData, {
                        "title": formData.eventTitle,
                        "startDate": formData.date + " " + formData.startTime,
                        "endDate": formData.date + " " + formData.endTime,
                        "idevent": modalOptions.idevent,
                        "IdEventStatus": modalOptions.status
                    });
                };

                var complete = function (result, repeat) {
                    modalComplete(result);
                    if (result.Status)
                        if (callback) callback(formData, event, repeat);
                };

                switch (formData.submittype) {
                    case "delete":
                        if (formData.isRepeating == "Y") {
                            api.deleteRecurringCalendarEvent({ "idrecurringevent": modalOptions.idRecurringEvent }, function (result) {
                                complete(result, true);
                            });
                        } else {
                            api.deleteCalendarEvent({ "idevent": modalOptions.idevent }, function (result) {
                                //TODO: should we change the title to Edit/Delete - this way the prompt will say success Edit/Delete...?
                                complete(result, false);
                            });
                        }
                        break;
                    case "completed":
                        api.markCalendarEventAsCompleted({ "idevent": modalOptions.idevent }, function (result) {
                            complete(result);
                        });
                        break;
                    default: //edit
                        if (formData.isRepeating == "Y") {
                            api.editRecurringCalendarEvent(formData, function (result) {
                                complete(result, true);
                            });
                        } else {
                            api.editCalendarEvent(formData, function (result) {
                                complete(result, false);
                            });
                        }
                }
            };
        }

        var modalInit = function (modal, idRecurringEvent) {
            var allDay = (modalOptions.isallday == "Y") ? true : false;
            var repeat = (modalOptions.idRecurringEvent !== 0 && modalOptions.idRecurringEvent !== undefined) ? true : false;

            //STATE 2: edit occurrence
            modal.attr({ 'state': 2, 'allday': allDay, 'repeat': repeat });

            (modalOptions.status == 100) ? modal.attr('completed', true) : modal.removeAttr('completed');
            (!modalOptions.allowUpdate) ? modal.attr('update', false) : modal.removeAttr('update');

            if (allDay) modal.find(".js-check-all").iCheck("check");
            modal.find(".js-event-date").removeAttr("disabled");

            modal.find(".js-edit-series").on('click', function () {
                calendarManager.updateRecurringEvent(modal, idRecurringEvent);
            });

            modal.find(".js-edit-occurrence").on('click', function () {
                calendarManager.updateEvent(modal, allDay, repeat);
            });
        };

        var modal = modalLoad(modalCallback, modalOptions, modalInit);
        return modal;
    };

    calendarManager.updateRecurringEvent = function (modal, id) {
        //STATE 3: edit series
        modal.attr('state', 3);

        api.getRecurringCalendarEventById({ IdRecurringEvent: id }, function (result) {
            if (result.Status) {
                var event = result.Data.recurringEvent;

                modal.find(".js-event-date").attr("disabled", "disabled");
                modal.find(".js-check-repeat").iCheck("check");

                modal.find(".js-repeat-type").val(event.RepeatType).trigger('change');
                if (event.RepeatType == "Weekly") {
                    var d = event.RepeatDays.split(', ');
                    for (i = 0; i < d.length; i++) {
                        modal.find("input[name='days'][value='" + d[i] + "']").iCheck("check");
                    }
                };

                //set start & end day
                modal.find(".js-start-date").val(event.StartDate.substr(0, event.StartDate.indexOf(' ')));
                modal.find(".js-end-date").val(event.EndDate.substr(0, event.EndDate.indexOf(' ')));
            }
        });
    };

    calendarManager.updateEvent = function (modal, allDay, repeat) {
        //STATE 2: edit occurrence
        modal.attr({ 'state': 2, 'allday': allDay, 'repeat': repeat });
        //we enable the date input
        modal.find(".js-event-date").removeAttr("disabled");
        modal.find(".js-check-repeat").iCheck("uncheck");
    };

    calendarManager.reloadEvents = function () {
        var setAllDay = { "N": false, "Y": true };
        var c = $('#myCalendar');

        /*api.getCalendarEvents({}, function (response) {
            if (response.Status) {
                var data = response.Data.calendarEvents;
                var events = [];

                $.each(data, function (i, l) {
                    events.push({ title: l.Title,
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
                        backgroundColor: (l.AllowUpdate == "Y") ? "" : "olive",
                        idrecurringevent: l.IdRecurringEvent,
                        ListingTitle: l.ListingTitle,
                        ListingId: l.IdListing
                    });
                });
               
            }
        });*/
        
        //we have to reload all events including showings and availability..

        api.getAllEvents({
            IncludeListingShowing: api.getViewCache("addon").enableShowings(),
            IncludeAODAvailability: config.enableAssistanceOnDemandManager
        }, function (response) {
            if (response.Status) {
                //calendar events
                var data = response.Data.calendarEvents;
                var sourceArr = [];

                $.each(data, function (i, l) {
                    sourceArr.push({
                        eventType: "calendar",
                        title: l.Title,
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
                        backgroundColor: (l.AllowUpdate == "Y") ? "" : "#d5a44c",
                        idrecurringevent: l.IdRecurringEvent,
                        ListingTitle: l.ListingTitle,
                        IdListing: l.IdListing
                    });
                });

                //showings
                var showings = response.Data.showings;
                showings = api.getViewCache("addon").filterShowings(showings);
                if (showings.length > 0) {
                    $.each(showings, function (i, l) {
                        sourceArr.push({
                            eventType: "showing",
                            title: l.ListingTitle + " [SHOWING]",
                            start: new Date(l.StartDate),
                            end: new Date(l.EndDate),
                            IdListing: l.IdListing,
                            backgroundColor: "#8fae53",
                            editable: false,
                            className: "showing",
                            allDay: false
                        });
                    });

                }
                //aodevents - assistants availability
                var availability = response.Data.aodevents;
                if (availability.length > 0) {
                    $.each(availability, function (i, l) {
                        sourceArr.push({
                            eventType: "availability",
                            title: l.Title,
                            start: new Date(l.StartDate),
                            end: new Date(l.EndDate),
                            backgroundColor: "#d8efd6",
                            editable: false,
                            className: "availability",
                            allDay: false
                        });
                    });

                }

                c.fullCalendar('removeEvents');
                c.fullCalendar('addEventSource', sourceArr);
                c.fullCalendar('rerenderEvents');
            }


        });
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

    function repeatDays(d) {
        var days = '';
        if (d) {
            for (i = 0; i < d.length; i++) {
                days += (i > 0) ? ', ' + d[i] : d[i]; //For Weekly RepeatType it Requires selected weekday separated by comma
            }
        };
        return days;
    };

    function modalLoad(modalCallback, modalOptions, modalInit) {
        var setAllDay = { "N": false, "Y": true };
        var setRepeat = { "N": false, "Y": true };
        //adding new parameter options to pass default pre-set values for modal - for IdLead from lead detail @Irina
        modalOptions = $.extend({
            "title": "Add Event",
            "eventTitle": "",
            "description": "",
            "date": "",
            "idLead": "",
            "isPrivate": "Y",
            "allowUpdate": false,
            "startTime": "9:00 AM",
            "endTime": "9:30 AM"
        }, modalOptions);

        console.log(modalOptions);
        console.log(api.getUserType() == "Broker");


        var loadModal = function () {
            var modal = UIManager.loadModal('modal-add-event',
                {
                    "isMobile": config.isMobile,
                    "ListingTitle": modalOptions.ListingTitle,
                    IdListing: modalOptions.IdListing,
                    isAdmin: (api.getUserType() == "Broker"),
                    availability: modalOptions.availability 

                },
                modalOptions,
                modalCallback, true);

            if (!modal.loaded) {
                var showAll = true,
                    showRepeat = true;

                var showDays = function (x) {
                    var el = modal.find(".js-days");
                    (x && modal.find(".js-repeat-type").val() === 'Weekly') ? el.show() : el.hide();
                };

                var repeat = function (x, y) {//y is true when we have a repeating event 
                    var d = "disabled";

                    modal.find("input[repeat='" + x + "']").removeAttr(d);
                    modal.find("input[repeat='" + y + "']").attr(d, d);
                    $.uniform.update(".uniform");
                    showDays(x);
                    showRepeat = y;
                };

                var interval = function () {
                    //we set default start/end dates based on repeat type
                    var type = modal.find(".js-repeat-type").val(),
                        endDate = modal.find(".js-end-date"),
                        startDate = $.fullCalendar.formatDate(new Date(), "M/d/yyyy");
                    modal.find(".js-start-date").val(startDate);
                    switch (type) {
                        case "Daily":
                            endDate.val($.fullCalendar.formatDate(new Date(moment(startDate).add(7, 'd')), "M/d/yyyy"));
                            break;
                        case "Weekly":
                            endDate.val($.fullCalendar.formatDate(new Date(moment(startDate).add(8, 'w')), "M/d/yyyy"));
                            break;
                        case "Monthly":
                            endDate.val($.fullCalendar.formatDate(new Date(moment(startDate).add(6, 'M')), "M/d/yyyy"));
                            break;
                        case "Yearly":
                            endDate.val($.fullCalendar.formatDate(new Date(moment(startDate).add(5, 'y')), "M/d/yyyy"));
                            break;
                    }
                };

                modal.on("ifChanged", ".js-check-all", function () {
                    if (showAll) {
                        $(this).iCheck("check");
                        modal.find(".ev-time").hide().find("#Start").val("9:00 AM").end().find("#End").val("9:30 AM");
                        $.uniform.update(".uniform");
                        showAll = false;
                    } else {
                        $(this).iCheck("uncheck");
                        $("#frm_activity").find(".ev-time").show();
                        showAll = true;
                    }
                });

                modal.on("ifChanged", ".js-check-repeat", function () {
                    if (showRepeat) {
                        $(this).iCheck("check");
                        repeat(true, false);
                        modal.find(".ev-repeat").show();
                        if (api.getViewCache("add")) interval();
                    } else {
                        $(this).iCheck("uncheck");
                        repeat(false, true);
                        modal.find(".ev-repeat").hide();
                    }
                });

                modal.on("click", ".js-allday-checkbox", function () {
                    $(".js-check-all").iCheck("toggle");
                });

                modal.on("click", ".js-repeat-checkbox", function () {
                    $(".js-check-repeat").iCheck("toggle");
                });

                modal.on("change", "#Start", function () {
                    calendarManager.validateTime(this.value);
                });

                modal.on("change", ".js-repeat-type", function () {
                    showDays(true);
                    if (api.getViewCache("add")) interval();
                });

                modal.on("change", ".js-start-date", function () {
                    var minDate = $(this).val();
                    modal.find(".js-end-date").datetimepicker('setStartDate', $.fullCalendar.formatDate(new Date(minDate), "M/d/yyyy"));
                });


                var ajaxSource = function (request, response) {

                    api.lookupLeadService({ match: request.term, mode: 0 }, function (returndata) {
                        if (returndata.Status) {
                            response($.map(returndata.Data.leads, function (item) {
                                return {
                                    label: item.Name,
                                    value: item.Name,
                                    id: item.IdLead
                                };
                            }));
                        }

                    }, $("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
                };

                //$('.autocomplete-lead').val();

                $(".autocomplete-lead").one("keydown", function () {
                    $(".autocomplete-lead").autocomplete({
                        source: ajaxSource,
                        minLength: 3,
                        select: function (e, ui) {
                            $(this).val(ui.item.value);
                            api.setViewCache("IdLead", ui.item.id);
                            $("input[name=idLead]").val(ui.item.id);
                            return false;
                        },
                        appendTo: "#suggestBox",
                        response: function (event, ui) {
                            // ui.content is the array that's about to be sent to the response callback.
                            if (ui.content.length === 0) {
                                $("#empty-message").text("No leads found");
                            } else {
                                $("#empty-message").empty();
                            }
                        }
                    });

                    $(".autocomplete-lead").one("autocompletesearch", function () {
                        $(".autocomplete-lead").autocomplete("option", "source", ajaxSource);
                    });


                });
                
                $("input[name=leadName]").attr("disabled", !api.getViewCache("add"));
                
            }
            $("#empty-message").empty();
            calendarManager.validateTime(modalOptions.startTime, false);
            modalInit(modal, modalOptions.idRecurringEvent);
            modal.modal("show");
        };

        loadModal();

    };

    return calendarManager;
});
