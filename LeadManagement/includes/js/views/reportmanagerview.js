define(["mustache", "uimanager", "api", "mobile", "config", "modals/upload-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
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
            "click .btn-report": "runReport"
        },

        runReport: function (e) {
            var data = $.extend({}, { IdReport: api.getViewCache("IdReport") }, $("#reportConfig > form").serializeObject());

            api.runReport(data, function (result) {
                var data = {};
                data.columns = result.Data.Columns.map(function (ele) {
                    return { "column": ele };
                });
                //console.log(data);
                var template = $("#tpl_report").text();
                var html = Mustache.render(template, data);
                var rows = "";

                result.Data.DataRows.forEach(function (ele, ind) {
                    rows += "<tr>";

                    for (var i = 0; i < result.Data.Columns.length; i++) {
                        if (result.Data.Columns[i] == "ListingPropertyThumbnail") rows += "<td><img src='" + ele[result.Data.Columns[i]] + "' class='thumb'/></td>";
                        else rows += "<td>" + ele[result.Data.Columns[i]] + "</td>";
                    }

                    rows += "</tr>";
                });

                $("#reportData").html(html).find("tbody").append(rows);

            });

            e.preventDefault();
            return false;
        },

        renderMobile: function (options) {
            //TODO
        },

        renderBrowser: function (options) {
            var $el = this.$el;
            var startDate = getTodayDate("yyyy-mm-dd");

            api.getReports({}, function (reports) {
                api.setViewCache("reports", reports);
                var data = $.extend({}, options, { reports: reports });
                $el.html(UIManager.getTemplate({ template: "reportmanager", data: data }));
            });

            UIManager.formatView(this);

            $("body").on('click', '.report-name', function () {
                var idreport = $(this).data("value");
                $("#reportList").find("a").removeClass("active");
                $("#reportData > table").remove();

                if (idreport !== 0) {
                    api.setViewCache("IdReport", idreport);

                    var reportConfig = api.getViewCache("reports").filter(function (report) {
                        return report.IdReport == idreport;
                    });
                    var data = {};

                    if (reportConfig.length > 0) {
                        $.each(reportConfig[0].StoredProcedureParams, function (ind, ele) {
                            data[ele] = true;
                        });
                        //console.log(data);
                        var template = $("#tpl_config").text();
                        var html = Mustache.render(template, data);
                        $("#reportConfig").html(html);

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
                    }
                    $(this).addClass("active");

                } else {
                    $("#reportConfig").html("");
                    api.setViewCache("IdReport", null);
                    $("#reportData").html("");
                }

            });

        }

    });
});