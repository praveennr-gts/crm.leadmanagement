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
                    format: "mm/dd/yyyy hh:ii:ss P",
                    autoclose: true,
                    todayBtn: true,
                    minuteStep: 15,
                    startDate: startDate,
                    showMeridian: true,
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

            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
            UIManager.formatView(this);

            api.getCalendarEvents({}, function (data) {
                //console.log(data);
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.StartDate, end:l.EndDate, description: l.Description,  idlead: l.IdLead, isprivate: l.IsPrivate, isallday:l.IsAllDay });
                });
                //console.log(sourceArr);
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
                    eventClick: function (event, jsEvent, view) {
                        var title = event.title;
                        var description = $.trim(event.description) || "";
                        var startdate = $.fullCalendar.formatDate(event.start, "MM/dd/yyyy HH:mm:ss TT");
                        var enddate = $.fullCalendar.formatDate(event.end, "MM/dd/yyyy HH:mm:ss TT");
                        var idlead = event.idlead || "";
                        var isprivate = event.isprivate || "N";
                        var isallday = event.isallday || false;
                        
                        var modal = UIManager.getModal(
                                    'modal-add-event',
                                    { "title": "Edit Event", "eventTitle": title, "description": description, "startDate": startdate, "endDate":enddate, "idLead": idlead, "isPrivate": isprivate, "isAllDay":isallday },
                                    function (formData, modalComplete) {
                                        console.log(formData);
                                        //                                        api.editEvent($.extend({}, formData, { "title": formData.eventTitle }), function (result) {
                                        //                                            modalComplete(result);
                                        //                                            loadEventData();
                                        //                                        });
                                    }
                                );
                        modal.modal("show");
                    }
                });
                this.oldSource = sourceArr;
            });
        },

        addEvent: function (e) {
            var loadEventData = $.proxy(this.loadEventData, this);
            var modal = UIManager.getModal(
                    'modal-add-event',
                    { "title": "Add Event", "eventTitle": "", "description": "", "eventDate": "", "eventDuration": "", "idLead": "", "isPrivate": "N" },
                    function (formData, modalComplete) {
                        console.log(formData);
                        api.addCalendarEvent($.extend({}, formData, { "title": formData.eventTitle }), function (result) {
                            modalComplete(result);
                            loadEventData();
                        });
                    }
            );
            modal.modal("show");
        },

        loadEventData: function () {
            api.getCalendarEvents({}, function (data) {
                //console.log(data);
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.EventDate, description: l.Description, eventduration: l.Duration, idlead: l.IdLead, isprivate: l.IsPrivate });
                });

                $("#myCalendar").fullCalendar("removeEventSource", this.oldSource);
                $("#myCalendar").fullCalendar("removeEvents");
                $("#myCalendar").fullCalendar("addEventSource", sourceArr);
                $("#myCalendar").fullCalendar("rerenderEvents");

                this.oldSource = sourceArr;
                //console.log(this.oldSource);
            });
        }
    });
});