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

                $(".form_datetime").datetimepicker({ format: "mm/dd/yyyy - hh:ii",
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
            this.loadEventData();
        },

        addEvent: function (e) {
            var loadEventData = $.proxy(this.loadEventData, this);
            var modal = UIManager.getModal(
                    'modal-add-event',
                    { "idlead": "", "eventdate": "" },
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
                //console.log(data);
                var sourceArr = [];
                $.each(data, function (i, l) {
                    sourceArr.push({ title: l.Title, start: l.EventDate, description: l.Description });
                });
                //console.log(sourceArr);

                if ($("#myCalendar").children().length > 0) {
                    $("#myCalendar").fullCalendar("updateEvent", sourceArr);
                } else {
                    $("#myCalendar").fullCalendar({
                        header: {
                            left: "prev,next",
                            center: "title",
                            right: "month,agendaWeek,agendaDay"
                        },
                        height: 400,
                        editable: true,
                        droppable: true,
                        events: sourceArr
                    });
                }
            });
        }
    });
});