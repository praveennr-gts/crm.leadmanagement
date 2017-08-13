define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var aodTaskHelper = {};
    
    var projectManager = {};
    var aodTaskStatus;
    var aodTaskTypeLookup;
    var recordLookup = [];
    var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];

    api.getAODTaskStatus(function (status) {
        aodTaskStatus = status;
    });
    api.getAODTaskType({}, function (type) {
        aodTaskTypeLookup = type;
    });
    
    aodTaskHelper.loadAODTaskModal = function (settings, callback) {
        //add here the aod task defaults for editing? 
        var modalDefaults = {

        };
        modalDefaults = $.extend({ title: "Assistance on Demand" }, modalDefaults, settings);
        loadModal(modalDefaults, function (formData, modalComplete) {
            
            var taskSelected = aodTaskTypeLookup.filter(function (ele) {
                return ele.IdTaskType == formData["Type"];
            })[0];

            if (taskSelected.Type.toLowerCase() == 'specific') {
                start = $("#Date").val() + " " + $("[name=startTime]").val();
                end = $("#Date").val() + " " + $("[name=endTime]").val();
            } else {
                start = getShortDateString((new Date())) + " " + getCurrentTime();
                end = $("#DueDate").val() + " " + $("[name=dueTime]").val();
            }
            var params = $.extend({}, { StartDate: start, DueDate: end }, formData);
            console.log("formData");
            console.log(params);
            callback(params, modalComplete);
        });
    }
    
    function getAssistants(modal, tasktype, init) {

        var start = '';
        var end = '';
        if (tasktype == "open") {
            start = getShortDateString((new Date())) + " " + getCurrentTime();
            end = modal.find("#DueDate").val() + " " + modal.find("[name=dueTime]").val();
        } else {
            start = modal.find("#Date").val() + " " + modal.find("[name=startTime]").val();
            end = modal.find("#Date").val() + " " + modal.find("[name=endTime]").val();
        }

        api.getAvailableAssistants({ starttime: start, endtime: end }, function (response) {
            if (response.Status) {
                var assistants = response.Data.availableAssistants;
                assistants = $.map(assistants, function (item) {
                    return {
                        label: item.AssistantName,
                        value: item.AssistantName,
                        id: item.IdAppUser
                    };
                });

                //initialize the suggest

                if (init) {
                    modal.find(".autocomplete-assistants").autocomplete({
                        minLength: 0,
                        delay: 0,
                        source: assistants,
                        appendTo: "#suggestBoxAssistant",
                        close: function (event, ui) {

                            if (!$("#suggestBoxAssistant>ul.ui-autocomplete").is(":visible")) {
                                $("#suggestBoxAssistant>ul.ui-autocomplete").show();
                            }
                        },
                        select: function (e, ui) {
                            $(this).val(ui.item.value);
                            modal.find("input[name=Assignee]").val(ui.item.id);
                            return false;
                        }
                    });

                }

                modal.find(".autocomplete-assistants").autocomplete('option', 'source', assistants);
                setTimeout(function () { modal.find(".autocomplete-assistants").autocomplete("search", ""); }, 200);
            }

        });
    };
    function validateTime(value, autoSetEndTime) {
        var index = timeArr.indexOf(value);
        $(".js-end option").removeAttr("disabled");
        for (var i = 0; i < index + 1; i++) {
            $(".js-end option").eq(i).attr("disabled", "disabled");
        }
        if (autoSetEndTime != false)
            $(".js-end").val(timeArr[index + 1]);

        $.uniform.update(".uniform");
    };
    function initTimeControls(modal, selector) {

        modal.find(".timeselection").hide();
        modal.find(selector).show();
        modal.find(".form_datetime").val("");
        modal.find(".time").each(function () {
            $(this).val(timeArr[0]);
        });

        //initialize time 
        var hh = (new Date()).getHours();
        var period = "AM";
        if (hh > 12) {
            period = "PM";
            hh = hh - 12;
        }

        var start = ((hh + 1) + ":00" + " " + period);
        var end = ((hh + 2) + ":00" + " " + period);
        //
        modal.find("[name=startTime]").val(start).end().find("[name=endTime]").val(end).end().find("[name=dueTime]").val(end);
        modal.find("#Date").datetimepicker("setDate", new Date());
        modal.find("#DueDate").datetimepicker("setDate", new Date());
        $.uniform.update(".uniform");
        var tasktype = (selector == ".js-open-ended") ? "open" : "specific";
        setTimeout(function () { getAssistants(modal, tasktype, true); }, 200);

    }
    function loadModal(modalDefaults, modalCallback) {
        
        var modal = UIManager.loadModal('modal-aodtask', {}, modalDefaults, modalCallback, true);
        $.uniform.update(".uniform");

        //init listings suggest - company listings max 10 to return 
        var ajaxSource = function (request, response) {

            api.getCompanyListings({ keyword: request.term, maxRecords: 10 }, function (returndata) {
                if (returndata.Status) {
                    listingLookup = $.map(returndata.Data.listings, function (item) {
                        return {
                            Channel: item.Channel,
                            ListingPrice: item.PriceUnformatted,
                            IdMLS: item.IdMLS,
                            Thumbnail: item.PropertyThumbnail,
                            IdListing: item.IdListing,
                            title: item.AddressDisplay
                        };
                    });
                    response($.map(returndata.Data.listings, function (item) {
                        return {
                            label: item.AddressDisplay,
                            value: item.AddressDisplay,
                            id: item.IdListing
                        };
                    }));
                }

            }, $("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        };
        modal.find(".autocomplete-listing").one("keydown", function () {
            modal.find(".autocomplete-listing").autocomplete({
                source: ajaxSource,
                minLength: 3,
                select: function (e, ui) {
                    $(this).val(ui.item.value);
                    modal.find("input[name=idlisting]").val(ui.item.id);

                    var listing = listingLookup.filter(function (l) {
                        return l.IdListing == ui.item.id;
                    })[0];

                    api.appendRecordLookup($.extend({}, listing));
                    return false;
                },
                appendTo: "#suggestBoxAODTaskAddress",
                response: function (event, ui) {
                    if (ui.content.length === 0) {
                        modal.find("#empty-message").text("No listings found");
                    } else {
                        modal.find("#empty-message").empty();
                    }
                }
            });
            modal.find(".autocomplete-listing").one("autocompletesearch", function () {
                modal.find(".autocomplete-listing").autocomplete("option", "source", ajaxSource);
            });
        });
        modal.find("#empty-message").empty();
        //end init listings suggest - company listings max 10 to return (all listing suggest)

        var aodtasktypes = $.map(aodTaskTypeLookup, function (item) {
            return {
                label: item.Name,
                value: item.Name,
                category: item.Category,
                id: item.IdTaskType
            };
        });

        aodtasktypes.sort(function (a, b) { return (a.category > b.category) ? 1 : ((b.category > a.category) ? -1 : 0); });
        modal.find(".autocomplete-aodtasktype").catcomplete({
            minLength: 0,
            delay: 0,
            source: aodtasktypes,
            appendTo: "#suggestBoxAODTaskType",
            close: function (event, ui) {

                if (!$("#suggestBoxAODTaskType>ul.ui-autocomplete").is(":visible")) {
                    $("#suggestBoxAODTaskType>ul.ui-autocomplete").show();
                }
            },
            select: function (e, ui) {
                $(this).val(ui.item.value);
                var taskSelected = aodTaskTypeLookup.filter(function (ele) { return ele.IdTaskType == ui.item.id })[0];
                modal.find("input[name=Type]").val(ui.item.id);
                var selector = ".js-" + taskSelected.Type.toLowerCase().replace(" ", "-");
                initTimeControls(modal, selector);
                return false;
            }

        });
        modal.find(".autocomplete-aodtasktype").one("autocompletesearch", function () {
            modal.find(".autocomplete-aodtasktype").autocomplete("option", "source", aodtasktypes);
        });


        modal.on("change", ".time", function (e) {
            var start = '';
            var end = '';
            validateTime(this.value);
            var tasktype = $(this).hasClass("js-due") ? "open" : "specific";
            getAssistants(modal, tasktype, false);

        });
        modal.on("change", ".form_datetime", function () {
            var tasktype = $(this).hasClass("js-open-ended") ? "open" : "specific";
            console.log($(this).val());
            console.log(modal.find("#DueDate").val());
            getAssistants(modal, tasktype, false);
        });

        modal.modal("show");

        setTimeout(function () { modal.find(".autocomplete-aodtasktype").catcomplete("search", ""); }, 500);

        initTimeControls(modal, ".js-open-ended");
        validateTime(modalDefaults.startTime, false);


    };
    
    return aodTaskHelper;
});