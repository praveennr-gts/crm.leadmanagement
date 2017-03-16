define(["mustache", "uimanager", "addonmanager", "api", "backbone"],
    function (Mustache, UIManager, AddonManager, api) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("idRsvpEvent", options["id"]);
                    me.render(options);
                });
            },

            render: function (options) {
                this.renderBrowser(options);
                return this;
            },
            events: {
                "click #toolBar #btnEdit": "EditRsvpEvent"
            },

            renderBrowser: function (options) {

                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "rsvpdetail", data: data }));
                UIManager.formatView(this);
                var loadRsvpEventDetails = $.proxy(this.loadRsvpEventDetails, this);

                api.getRsvpEventRecipientsById({ IdRsvpEvent: api.getViewCache("idRsvpEvent") }, function (data) {
                    
                    if (data.Status) {
                        var participants = data.Data.participants;
                        api.setViewCache("participants", participants);
                        $("#lbl_count_participants").html(participants.length);

                        loadRsvpEventDetails();
                        var html = "";
                        if (participants.length > 0) {
                            html = Mustache.render($("#rsvp_participants").html(), { participants: participants });
                        }
                        $("#rsvpEventParticipants").html(html);
                    }

                });

            },
            loadRsvpEventDetails: function () {
                console.log("in loadRsvpEventDetails");

                api.getRSVPEventById({ id: api.getViewCache("idRsvpEvent") }, function (response) {
                    if (response.Status) {
                        var rsvpEvent = response.Data.rsvpEvent;
                        var participants = api.getViewCache("participants");
                        api.setViewCache("rsvpEvent", rsvpEvent);
                        var data = $.extend({}, rsvpEvent, { "DisplayParticipants": participants.length + " out of " + rsvpEvent["ParticipantLimit"], EndDate: (rsvpEvent.IsAllDay == 'Y') ? "All Day" : rsvpEvent.EndDate });
                        console.log(data);

                        var rsvpDetailHtml = Mustache.render($("#rsvp_detail").html(), data);
                        $("#rsvpDetails").html(rsvpDetailHtml).find(".tip").tooltip();
                    }

                });
            },
            EditRsvpEvent: function () {

                var validateTime = function (value, autoSetEndTime) {
                    var index = timeArr.indexOf(value);
                    $("#End option").removeAttr("disabled");
                    for (var i = 0; i < index + 1; i++) {
                        $("#End option").eq(i).attr("disabled", "disabled");
                    }
                    if (autoSetEndTime != false)
                        $("#End").val(timeArr[index + 1]);

                    $.uniform.update(".uniform");
                };

                var formatTime = function (date) {
                    var arr = date.split(" ");
                    var time = arr[1].split(":");
                    if (parseInt(time[1]) < 30) time[1] = "00";
                    else time[1] = "30";
                    return time[0] + ":" + time[1] + " " + arr[2];
                };

                var event = api.getViewCache("rsvpEvent");

                var date = $.fullCalendar.formatDate(new Date(event.StartDate), "M/d/yyyy");
                var startdate = $.fullCalendar.formatDate(new Date(event.StartDate), "M/d/yyyy h:mm:ss TT");
                var enddate = $.fullCalendar.formatDate(new Date(event.EndDate), "M/d/yyyy h:mm:ss TT");
                var starttime = formatTime(startdate);
                var endtime;
                if (!enddate) endtime = date + " 11:30:00 PM";
                else endtime = formatTime(enddate);


                var modalDefaults = {
                    "date": date,
                    "startTime": starttime,
                    "endTime": endtime,
                    "name": event.Name,
                    "description": event.Description,
                    "participantlimit": event.ParticipantLimit
                };

                var callback = $.proxy(this.loadRsvpEventDetails, this);
                var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];

                var modal = UIManager.loadModal('modal-add-rsvpevent',
                { "title": "Edit/Delete RSVP Event" , isEdit:true},
                modalDefaults,
                function (formData, modalComplete) {
                    console.log(formData.date + " " + formData.endTime);
                    if (formData.submittype == "delete") {
                        api.deleteRSVPEvent({ "idRsvpEvent": api.getViewCache("idRsvpEvent") }, function (response) {
                            modalComplete(response);
                            if (response.Status) {
                                //redirect back to manager page
                                setTimeout(function () { UIManager.navigateTo("RSVPManager"); }, 500);
                            }
                        });

                    } else {
                        var params = $.extend({}, formData, {
                            "startDate": formData.date + " " + formData.startTime,
                            "endDate": formData.date + " " + formData.endTime,
                            "idRsvpEvent": api.getViewCache("idRsvpEvent"),
                            "isAllDay": showAll ? 'N' : 'Y'
                        });
                        api.updateRsvpEvent(params, function (response) {
                            modalComplete(response);
                            if (response.Status) {
                                callback();
                            }
                        });
                    }

                }, true);

                var showAll = true;
                modal.on("click", ".js-allday-checkbox", function () {
                    $(".js-check-all").iCheck("toggle");
                });
                modal.on("ifChanged", ".js-check-all", function () {
                    if (showAll) {
                        $(this).iCheck("check");

                        modal.find(".ev-time").hide().find("#Start").val("9:00 AM").end().find("#End").val("9:30 AM");
                        $.uniform.update(".uniform");
                        showAll = false;
                    } else {
                        $(this).iCheck("uncheck");

                        modal.find(".ev-time").show();
                        showAll = true;
                    }
                });
                modal.on("change", "#Start", function () {
                    validateTime(this.value);
                });

                modal.on("change", ".js-start-date", function () {
                    var minDate = $(this).val();
                    modal.find(".js-end-date").datetimepicker('setStartDate', $.fullCalendar.formatDate(new Date(minDate), "M/d/yyyy"));
                });

                if (event.IsAllDay == "Y") modal.find(".js-check-all").iCheck("check");
                modal.find(".js-event-date").removeAttr("disabled");
                modal.modal("show");
            }
        });
    });