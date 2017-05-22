define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {

        var widgetConfig = $.extend({},
            { "IdChartWidget": "",
                "Title": "Chart",
                "ToolbarConfiguration": "",
                "toolbars": null,
                "parentContainer": null,
                "chartOptions": { chartArea: { "width": "250", "height": "200" }, colors: ["#5cb3db", "#6BAED6", "#5198CB", "#A1D99B", "#4da944", "#d8efd6"], "legend": { position: "bottom", textStyle: { color: '#666666' } } }
            }, defaults);

        var widgetContext = {};
        var selectedToolbarOptions = {};
        
        this.init = function () {
            //widgetConfig.widgetContainer = $("<div/>").attr("id", "widget_" + widgetConfig.IdChartWidget).addClass('col-md-4');
            widgetConfig.widgetContainer = $("<div/>").attr("id", "widget_" + widgetConfig.IdChartWidget)
            widgetConfig.parentContainer.append(widgetConfig.widgetContainer);
            widgetConfig.idChart = "chart_" + widgetConfig.IdChartWidget;
            if (widgetConfig.ToolbarConfiguration.length) {
                try {
                    widgetConfig.toolbars = JSON.parse(widgetConfig.ToolbarConfiguration);
                } catch (ex) {
                    console.log("widget toolbar configuration error");
                    console.log(ex);
                }
            }
            $.each(widgetConfig.toolbars, function (ind, toolbar) {
                //select default toolbar options
                selectedToolbarOptions[toolbar.name] = toolbar.options[0].value;
            });
            buildWidget();
        };
        function buildWidget() {
            var widgetToolbars = [];
            $.each(widgetConfig.toolbars, function (ind, toolbar) {
                //select default toolbar options
                var widgetToolbar = {};
                widgetToolbar.icon = toolbar.icon;
                widgetToolbar.name = toolbar.name;
                widgetToolbar.options = [];

                $.each(toolbar.options, function (i, option) {
                    var selectedOptionValue = selectedToolbarOptions[widgetToolbar.name];
                    var opt = $.extend({}, { "icon": (option.value == selectedOptionValue) ? "icon-check" : "icon-check-empty", "class": widgetToolbar.name }, option);
                    
                    widgetToolbar.options.push(opt);
                });
                widgetToolbars.push(widgetToolbar);
            });
            var params = $.extend({}, { "IdChartWidget": widgetConfig.IdChartWidget }, selectedToolbarOptions);
            api.getWidgetData(params, function (response) {
                var nodataoptions = {  };
                if (response.Status) {
                    var stats = response.Data.widgetData;
                    var data = [];
                    var count = 0;
                    
                    $.each(stats, function (ind, ele) {
                        var s = [];
                        s.push(ele.Key);
                        s.push(ele.Value);
                        count += ele.Value;
                        data.push(s);
                    });
                    
                    if (stats.length == 0) {                       
                        data = [["No Data", 1]];
                        nodataoptions = { tooltip: { trigger: 'none' }, pieSliceText: 'none', colors: ['#c5cacc'] };
                    }
                    
                    widgetContext = {
                        "title": widgetConfig.Title,
                        "toolbar": widgetToolbars,
                        "statsTotalCount": count,
                        "idChart": widgetConfig.idChart
                    };

                    var html = UIManager.getTemplate({ template: "misc/chartwidget", data: widgetContext });
                    (widgetConfig.widgetContainer).html(html);
                    
                    
                    $.each(widgetToolbars, function (i, toolbar) {
                        var toolbarOptionSelector = "." + toolbar.name;
                        (widgetConfig.widgetContainer).one("click", toolbarOptionSelector, function (e) {
                            selectedToolbarOptions[toolbar.name] = $(this).data("value");
                            buildWidget();
                        });
                    });
                    
                    require(["goog!visualization,1,packages:[corechart]"], function () {
                        google.setOnLoadCallback(getChart);
                    });

                    var getChart = function () {
                        console.log(data);
                        var chartData = google.visualization.arrayToDataTable(data, true);
                        var chart = new google.visualization.PieChart(document.getElementById(widgetConfig.idChart));
                        chart.draw(chartData, $.extend({}, widgetConfig.chartOptions, nodataoptions));
                    };
                    getChart();
                }

            });


        };

    };
});

