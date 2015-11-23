define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var workflowDefaults = {};

        setWorkflowDefaults(defaults);

        function setWorkflowDefaults(settings) {
            
            var defaultWorkflowSettings = {
                idlead: null,
                idlisting: null,
                PropertyThumbnail: null,
                Channel: null,
                DisplayAddress:null,
                type: 50,
                dripCampaigns: []
            };
            workflowDefaults = $.extend({}, defaultWorkflowSettings, settings);
            console.log("in set workflow");
        }

        this.addDripCampaign = function (callback) {
            //var loadLeadData = $.proxy(this.loadLeadData, this);
            console.log(workflowDefaults.dripCampaigns);
            api.getWorkflows({ type: workflowDefaults.type }, function (response) {

                console.log(response.Data.workflows);
                if (response.Status) {
                    var data = response.Data.workflows;
                    var workflows = [];

                    $.each(data, function (ind, ele) {

                        var assignedWorkflow = workflowDefaults.dripCampaigns.filter(function (campaign) {
                            return ele.IdDripMarketingWorkflow == campaign.IdDripMarketingWorkflow;
                        });

                        //console.log(assignedWorkflow);

                        if (!assignedWorkflow.length) {
                            workflows.push(ele);
                        }

                    });
                    console.log(workflows);
                    var modal = UIManager.loadModal('modal-add-drip', { workflows: workflows }, {},
                        function (formData, modalComplete) {
                            var params = $.extend({}, { idlead: workflowDefaults.idlead,
                                idlisting: workflowDefaults.idlisting,
                                PropertyThumbnail: workflowDefaults.PropertyThumbnail,
                                Channel: workflowDefaults.Channel,
                                DisplayAddress: workflowDefaults.DisplayAddress,
                                type: workflowDefaults.type
                            }, formData);

                            api.addDripMarketingCampaign(params, function (result) {
                                modalComplete(result);
                                if (result.Status) {
                                    workflowDefaults.dripCampaigns = result.Data.DripCampaigns;
                                    if (callback) callback();
                                }
                            });
                        }, true);

                    modal.find(".form_datetime").datetimepicker({
                        format: "m/d/yyyy",
                        autoclose: true,
                        startView: "month",
                        minView: "month",
                        maxView: "month",
                        todayBtn: true,
                        minuteStep: 15,
                        startDate: getTodayDate("mm/dd/yyyy"),
                        pickerPosition: "bottom-left"
                    });

                    $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                    $(".form_datetime[name='EndDate']").datetimepicker("setDate", new Date());

                    modal.find(".uniform").uniform();

                    modal.find("#dripMarketingConfig").hide();
                    var setEndDate = function (startDate, duration) {
                        var endDate = new Date(startDate);
                        var minDate = new Date();
                        endDate.setDate(endDate.getDate() + duration);
                        minDate.setDate(minDate.getDate() + duration);
                        $(".form_datetime[name='EndDate']").datetimepicker("setDate", endDate);
                        $(".form_datetime[name='EndDate']").datetimepicker("setStartDate", minDate);
                    };
                    var setStartDate = function (endDate, duration) {
                        var startDate = new Date(endDate);
                        startDate.setDate(startDate.getDate() - duration);
                        $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date(startDate));
                    };
                    if (!modal.loaded) {

                        modal.on("change", "#dripMarketingWorkflow", function (e) {
                            $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                            var id = $("#dripMarketingWorkflow").val();
                            if (id == "") {
                                api.setViewCache("duration", 0);
                                $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                                setEndDate($(".form_datetime[name='StartDate']").val(), 0);
                                modal.find("#dripMarketingConfig").hide();
                            } else {
                                modal.find("#dripMarketingConfig").show();

                                var wData = workflows.filter(function (w) { return w.IdDripMarketingWorkflow == id; });
                                if (wData.length > 0) {
                                    console.log(wData[0]);
                                    api.setViewCache("duration", wData[0].Duration);
                                    setEndDate($(".form_datetime[name='StartDate']").val(), wData[0].Duration);
                                }
                            }
                            console.log(api.getViewCache("duration"));
                        });
                        modal.on("change", ".form_datetime[name='StartDate']", function (e) {
                            console.log(api.getViewCache("duration"));
                            setEndDate($(".form_datetime[name='StartDate']").val(), api.getViewCache("duration"));
                        });
                        modal.on("change", ".form_datetime[name='EndDate']", function (e) {
                            console.log(api.getViewCache("duration"));
                            setStartDate($(".form_datetime[name='EndDate']").val(), api.getViewCache("duration"));
                        });
                        modal.modal("show");
                    }
                }
            });
        };


    };
});