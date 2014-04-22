define(["mustache", "uimanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.initTools();
        },
        initTools: function () {
            var startDate = getTodayDate("yyyy-mm-dd");
            console.log(startDate);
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
            api.getCalendarEvents({}, function (data) {
                console.log(data);
            });
        },
        addEvent: function (e) {

            var modal = UIManager.getModal(
                    'modal-add-event',
                    { "idlead": "", "eventdate": "" },
                    function (formData, modalComplete) {
                        console.log(formData);
                        api.addEvent($.extend({}, formData), function (result) {
                            modalComplete(result);
                            //reload whatever brings the display of all events
                        });
                    }
            );
            modal.modal("show");
        }
    });
});