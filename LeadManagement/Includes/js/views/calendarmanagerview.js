define(["mustache", "uimanager", "addonmanager", "api", "mobile", "modals/calendar-manager", "config", "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, calendarManager, config) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {

                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    me.render(options);
                });

            },

            render: function (options) {
                var editEvent = $.proxy(this.editEvent, this);
                var updateEvent = $.proxy(this.updateEvent, this);

                var setAllDay = { "N": false, "Y": true };

                this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
                UIManager.formatView(this);
                api.getCalendarEvents({}, function (response) {
                    if (response.Status) {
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

                        var setUpCalendar = function (sourceArr) {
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
                                    if (event.eventType == "calendar") {
                                        if (view.name == "month") element.find(".ui-resizable-handle").remove();
                                        if (event.eventstatus == 100) {
                                            event.editable = false;
                                            element.addClass("completed");
                                        }
                                        if ($(".iButton-icons").is(":checked")) element.css("visibility", "visible");
                                    }

                                },
                                eventClick: function (event) {
                                    if (event.eventType == "calendar") {
                                        editEvent(event);
                                    } else if (event.eventType == "showing") {
                                        UIManager.navigateTo("listingdetail", { id: event.IdListing });
                                    }

                                },
                                eventResize: function (event) {
                                    if (event.eventType == "calendar") {
                                        if (event.eventstatus == 10)
                                            updateEvent(event);
                                    }

                                },
                                eventDrop: function (event) {
                                    if (event.eventType == "calendar") {
                                        if (event.eventstatus == 10)
                                            updateEvent(event);
                                    }
                                }
                            });
                        };

                        if (api.getViewCache("addon").enableShowings()) {
                            api.getAllShowings({}, function (shREsponse) {
                                if (shREsponse.Status) {
                                    var showings = shREsponse.Data.showings;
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
                                }
                                setUpCalendar(sourceArr);
                            });
                        } else {
                            setUpCalendar(sourceArr);
                        }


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
                var leadname = event.leadname || "";
                var isprivate = event.isprivate;
                var isallday = event.allDay;
                var starttime = calendarManager.formatTime(startdate);
                var endtime;
                var setAllDay = { "N": false, "Y": true };
                var setRepeat = { "N": false, "Y": true };
                var allowUpdate = event.allowUpdate;
                var idrecurringevent = event.idrecurringevent;
                var ListingTitle = event.ListingTitle || "";
                var IdListing = event.IdListing || "";
                if (!enddate) endtime = date + " 11:30:00 PM";
                else endtime = calendarManager.formatTime(enddate);

                var modalOptions = {
                    "title": "Edit/Delete Event",
                    "eventTitle": title,
                    "description": description,
                    "date": date,
                    "idLead": idlead,
                    "leadName": leadname,
                    "isPrivate": isprivate,
                    "startTime": starttime,
                    "endTime": endtime,
                    "idevent": idevent,
                    "status": status,
                    "allowUpdate": allowUpdate == "N" ? false : true,
                    "isallday": (isallday) ? "Y" : "N",
                    "idRecurringEvent": idrecurringevent,
                    "ListingTitle": ListingTitle,
                    "IdListing": IdListing
                };
                console.log(modalOptions);
                var callback;
                var calendar = $("#myCalendar");
                if (allowUpdate == "N") {
                    callback = function (formdata, event) {
                        return;
                    };
                } else {
                    callback = function (formData, event, repeat) {
                        switch (formData.submittype) {
                            case "delete":
                                repeat ? calendarManager.reloadEvents() : calendar.fullCalendar('removeEvents', event._id);
                                break;
                            case "completed":
                                calendar.fullCalendar('removeEvents', event._id);
                                break;
                            default:
                                if (repeat) {
                                    calendarManager.reloadEvents();
                                } else {
                                    //edit itself
                                    event.title = formData.title;
                                    event.start = formData.startDate;
                                    event.end = formData.endDate;
                                    event.allDay = setAllDay[formData.isAllDay];
                                    event.description = formData.description;
                                    event.idlead = formData.idLead;
                                    event.leadname = formData.leadName;
                                    event.isprivate = formData.isPrivate;
                                    event.idevent = formData.idevent;
                                    calendar.fullCalendar('updateEvent', event);
                                }
                                break;
                        }
                    };
                }

                calendarManager.editEvent(event, modalOptions, callback);

            },


            updateEvent: function (event) {
                console.log("here");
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