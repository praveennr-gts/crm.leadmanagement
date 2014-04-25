define(["mustache", "uimanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.initTools();
        },

        initTools: function () {
            var startDate = getTodayDate("yyyy-mm-dd");
            //console.log(startDate);

            api.getLeads({ "mode": 0 }, function (result) {
                UIManager.loadModal('modal-add-event', { "leads": result });
                UIManager.loadModal('modal-edit-event', { "leads": result });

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
            this.$el.html(UIManager.getTemplate({ template: "calendarmanager", data: options }));
            UIManager.formatView(this);

            var loadEventData = $.proxy(this.loadEventData, this);
            api.getCalendarEvents({}, function (data) {
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.EventDate, description: l.Description, eventduration: l.Duration, idlead: l.IdLead, isprivate: l.IsPrivate });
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
                    eventClick: function (event, jsEvent, view) {
                        var title = event.title;
                        var description = $.trim(event.description) || "";
                        var eventdate = $.fullCalendar.formatDate(event.start, "MM/dd/yyyy HH:mm:ss TT");
                        var eventduration = event.eventduration || "";
                        var idlead = event.idlead || "";
                        var isprivate = event.isprivate || "N";

                        var modal = UIManager.getModal(
                                    'modal-edit-event',
                                    { "title": title, "Description": description, "eventdate": eventdate, "eventduration": eventduration, "idlead": idlead, "isprivate": isprivate },
                                    function (formData, modalComplete) {
                                        console.log(formData);
//                                        api.editEvent($.extend({}, formData), function (result) {
//                                            modalComplete(result);
//                                            loadEventData();
//                                        });
                                    }
                                );
                        modal.modal("show");
                    }
                });
            });
        },

        addEvent: function (e) {
            var loadEventData = $.proxy(this.loadEventData, this);
            var modal = UIManager.getModal(
                    'modal-add-event',
                    { "idlead": "", "eventdate": "", "isprivate": "N" },
                    function (formData, modalComplete) {
                        console.log(formData);
                        api.addEvent($.extend({}, formData), function (result) {
                            modalComplete(result);
                            loadEventData();
                        });
                    }
            );
            modal.modal("show");
        },

        loadEventData: function () {
            api.getCalendarEvents({}, function (data) {
                console.log(data);
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.EventDate, description: l.Description, eventduration: l.Duration, idlead: l.IdLead, isprivate: l.IsPrivate });
                });
                console.log(sourceArr);

                $("#myCalendar").fullCalendar("updateEvent", sourceArr);
            });
        }
    });
});