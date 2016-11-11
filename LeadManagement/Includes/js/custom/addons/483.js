define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dashboardview = {};

    //DASHBOARD
    dashboardview.init = function (callback) {
        $("body").on("click", ".btn-floor-duty", function (e) {
            var buttonContainer = $(e.currentTarget).closest(".row");
            api.requestFloorDuty({}, function (response) {
                if (response.Status) {
                    $(".label-duty").html("On duty");
                    buttonContainer.hide();
                }
                UIManager.promptResult(response, "Request Floor Duty");
            });
        });
        if (callback) callback();
    };

    dashboardview.loadTab = function (tab) {
        if (tab == "#floorduty") {
            getFloorDutySchedule();
            getFloorDutyInfo();
        }
    };
    function getFloorDutyInfo() {
        var data = {};
        if (api.getUserType() == "Agent") {
            api.getAgentsOnDuty(data, function (response) {

                if (response.Status) {
                    var result = response.Data.routingConfig;
                    var onduty = false;
                    if (result.Active && $.inArray(api.getIdUser(), result.RoutingAgentList) > -1) {
                        onduty = true;
                    }
                    var context = { "floordutyinfo": { onduty: onduty} };
                    $("#floordutyinfo").html(UIManager.getTemplate({ path: "misc/", template: "floorduty", data: context }));

                }
            });
        }

    }


    function getFloorDutySchedule() {
        var data = {};
        api.getFloorDutySchedule(data, function (response) {
            if (response.Status) {
                var result = response.Data.floorDutySchedule;
                var context = { schedule: result, isAdminMode: (api.getUserType() == "Broker") };
                $("#floordutyschedule").html(UIManager.getTemplate({ path: "misc/", template: "floorduty", data: context }));
            }
        });
    }

    //END DASHBOARD


    return {
        dashboardview: dashboardview
    };
});