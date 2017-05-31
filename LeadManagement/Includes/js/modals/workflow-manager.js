define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var workflowDefaults = {};

        setWorkflowDefaults(defaults);

        function setWorkflowDefaults(settings) {

            var defaultWorkflowSettings = {
                idlead: null,
                idlisting: null,
                type: 50,
                dripCampaigns: []
            };
            workflowDefaults = $.extend({}, defaultWorkflowSettings, settings);
            console.log("in set workflow");
        }


        //this function is to be used to adjust the end_date/start_date changes for non fixedDate Workflows
        //and depends on the value returned by Duration - expects NumberSpaceUnit(s). If returned value is changed in db - will break.
        //right now the end_date datetime control is not displayed. will prob. remove the logic ..
               
        function calculateDuration(duration) {
            calculatedDuration = 0;
            try {
                var value = parseInt(duration.split(" ")[0]);
                var unit = duration.split(" ")[1];


                switch (unit) {
                    case "Day(s)":
                        calculatedDuration = value;
                        break;
                    case "Week(s)":
                        calculatedDuration = value * 7;
                        break;
                    case "Month(s)":
                        var d = new Date();
                        var year = d.getFullYear();
                        var month = d.getMonth();
                        var day = d.getDate();
                        var newdate = new Date(year, month + value, day);
                        var currentdate = new Date(year, month, day);
                        calculatedDuration = Math.round((newdate - currentdate) / (1000 * 60 * 60 * 24));
                        break;
                    case "Year(s)":
                        var d = new Date();
                        var year = d.getFullYear();
                        var month = d.getMonth();
                        var day = d.getDate();
                        var newdate = new Date(year + value, month, day);
                        var currentdate = new Date(year, month, day);
                        calculatedDuration = Math.round((newdate - currentdate) / (1000 * 60 * 60 * 24));
                        break;
                    default:
                        break;
                }
            } catch (ex) {
                //do nothing - return 0;
            }
            return calculatedDuration;

        }

        this.addDripCampaign = function (callback, options) {
            //var loadLeadData = $.proxy(this.loadLeadData, this);
            console.log(options);
            var birthday = new Date();
            if (options && options.Birthday) {
                birthday = options.Birthday;
            }
          
            api.getWorkflows({ type: workflowDefaults.type }, function (response) {

                console.log(response.Data.workflows);
                if (response.Status) {
                    var data = response.Data.workflows;
                    //first lets remove the ones that were not set yet and have no emails or events
                    data = data.filter(function (ele) {
                        return (ele.CountCalendarEvent > 0 || ele.CountEmail > 0 );
                    });
                    var workflows = [];

                    $.each(data, function (ind, ele) {
                        if (!ele.FixedDate) {
                            ele["CalculatedDuration"] = calculateDuration(ele["Duration"]);
                        } else {
                            ele["CalculatedDuration"] = null;
                        }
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
                                type: workflowDefaults.type
                            }, formData);

                            api.addDripMarketingCampaign(params, function (result) {
                                console.log(result);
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
                                   
                                    if (!wData[0].FixedDate) {
                                        api.setViewCache("duration", wData[0].CalculatedDuration);
                                        setEndDate($(".form_datetime[name='StartDate']").val(), wData[0].CalculatedDuration);
                                        console.log(wData[0].Name.toUpperCase());
                                        if (wData[0].Name.toUpperCase().indexOf("BIRTHDAY") > -1) {
                                            console.log("here");
                                            $(".form_datetime[name='StartDate']").datetimepicker("setDate", birthday);
                                        }
                                    } else {
                                        api.setViewCache("duration", null);
                                        
                                        
                                    }
                                    
                                }
                            }
                            console.log(api.getViewCache("duration"));
                        });

                        modal.on("change", ".form_datetime[name='StartDate']", function (e) {
                            console.log(api.getViewCache("duration"));
                            if(api.getViewCache("duration"))
                                setEndDate($(".form_datetime[name='StartDate']").val(), api.getViewCache("duration"));
                        });
                        modal.on("change", ".form_datetime[name='EndDate']", function (e) {
                            console.log(api.getViewCache("duration"));
                            if (api.getViewCache("duration"))
                                setStartDate($(".form_datetime[name='EndDate']").val(), api.getViewCache("duration"));
                        });
                        modal.modal("show");
                    }
                }
            });
        };


    };
});