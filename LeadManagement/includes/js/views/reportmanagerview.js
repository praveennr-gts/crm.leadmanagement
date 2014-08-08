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
            var data = $.extend({}, { IdReport: api.getViewCache("IdReport") }, $("#frmConfig").serializeObject());
            api.runReport(data, function (result) {
                var showImg = false;
                var columns = result.Data.Columns.map(function (ele) {
                    if (ele.indexOf("ListingPropertyThumbnail") > -1) {
                        return { "data": ele, "title": "" };
                    } else {
                        return { "data": ele, "title": ele };
                    }
                });

                var rows = result.Data.DataRows.map(function (ele) {
                    
                    //how to make it more robust - not to use the full property name? 
                    return $.extend({ }, ele, { "ListingPropertyThumbnail": "<img src='" + ele["ListingPropertyThumbnail"] + "' class='thumb'>" });
                });
                
                $("#reportData").empty();
                $("#reportData").append('<table/>');   //add a class name here maybe the one that corresponds to the report procedure name?

                $("#reportData table").dataTable({
                    "data": rows,
                    "columns": columns
                });
            });

            e.preventDefault();
            return false;
        },
        loadReportSelect: function () {
            api.getReports({}, function (reports) {
                api.setViewCache("reports", reports);
                var data = [];
                data.push({ "id": "", "text": "" });

                console.log(reports);
                for (var i = 0; i < reports.length; i++) {
                    data.push({ id: reports[i].IdReport, text: reports[i].ReportName });
                }
                $("#reportList").find("#Reports > input").select2({ data: data });

            });
        },
        renderMobile: function (options) {
            //TODO
        },

        renderBrowser: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "reportmanager", data: options }));
            $("#reportList").append('<div id="Reports" class="clearfix"><label>Reports:</label><input type="hidden"/></div>');

            this.loadReportSelect();

            UIManager.formatView(this);

            $("#Reports").on('change', 'input', function (e) {
                //$(this).select2("data").id same as e.val
                if (e.val != 0) {
                    var idreport = e.val;
                    api.setViewCache("IdReport", idreport);
                    //get the report config from api.getViewCache("reports")
                    var reportConfig = api.getViewCache("reports").filter(function (report) {
                        return report.IdReport == idreport;
                    });
                    console.log(reportConfig);
                    var data = {};
                    if (reportConfig.length > 0) {

                        $.each(reportConfig[0].StoredProcedureParams, function (ind, ele) {
                            //console.log(ele);

                            data[ele] = true;


                        });
                        console.log(data);
                        var template = $("#tpl_config").text();
                        var html = Mustache.render(template, data);
                        console.log(html);
                        $("#reportConfig").html(html);
                    }

                } else {
                    //lets clear the content of div...
                    $("#reportConfig").html("");
                    api.setViewCache("IdReport", null);
                }

            });





        }

    });
});