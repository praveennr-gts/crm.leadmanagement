define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var showingManager = {};
    showingManager.DisplayEntryInstructions = [
                                                    { Value: 1, Key: "Land" },
                                                    { Value: 2, Key: "Lockbox location" },
                                                    { Value: 3, Key: "Owner/Tenant/Agent Opens" },
                                                    { Value: 4, Key: "Pick up key at office" },
                                                    { Value: 5, Key: "Supra" },
                                                    { Value: 6, Key: "Other (see details)" }
                                                ];

    showingManager.DisplayShowingInstructions = [
                                                    { Value: 1, Key: "All appointments through agent, must accompany" },
                                                    { Value: 2, Key: "All appointments through agent" },
                                                    { Value: 3, Key: "Leave message and go" },
                                                    { Value: 4, Key: "Log and go" },
                                                    { Value: 5, Key: "Verbal confirmation" },
                                                    { Value: 6, Key: "Call homeowner for appointment" },
                                                    { Value: 7, Key: "Nonstandard (see details)" }
                                                ];

    showingManager.DisplayShowingStatus = [
                                                    { Value: 1, Key: "Scheduled - Agent Approved" },
                                                    { Value: 2, Key: "Scheduled - Owner/Tenant Approved" },
                                                    { Value: 3, Key: "Scheduled - No Approval Necessary" },
                                                    { Value: 4, Key: "Scheduled - See Note" },
                                                    { Value: 5, Key: "Scheduled - Transferred to Agent" },
                                                    { Value: 6, Key: "Follow-up - Left Owner Message" },
                                                    { Value: 7, Key: "Follow-up - Transferred To Agent" },
                                                    { Value: 8, Key: "Follow-up - See Note" },
                                                    { Value: 9, Key: "Cancelled" }
                                                ];

    showingManager.render = function (parentNode, listingData) {
        
        showingManager.Permissions = listingData.Permissions;
        showingManager.IdListing = listingData.IdListing;
        showingManager.Thumbnail = listingData.Thumbnail;
        showingManager.ListingTitle = listingData.Title;
        showingManager.IdAgents = listingData.IdAgents;
        showingManager.ListingAgentEmail = listingData.ListingAgentEmail;
        showingManager.ListingChannel = listingData.Channel;
        UIManager.loadModal('modal-showing-instruct',
            { DisplayEntryInstructions: showingManager.DisplayEntryInstructions,
                DisplayShowingInstructions: showingManager.DisplayShowingInstructions
            });
        //TODO: get the contact agents from contacts - agents in my area?
        //

        if (!api.getViewCache("disableShowings")) {
            showingManager.renderShowings(parentNode.find("#Showings"));
        }
        
        showingManager.renderInstruct(parentNode.find("#Instructs"));
    };

    showingManager.showAddEditShowing = function (defaults, callback) {
        if (api.getViewCache("disableShowingManager")) return;
        var modal;
        //var startDate = getTodayDate("yyyy-mm-dd");
        api.getShowingAgents({ "forcerefresh": true }, function (result) {

            $.each(result.Data.contacts, function (ind, agent) {

                var extraInfo = [];
                try {
                    if (agent.ExtraInfo)
                        extraInfo = JSON.parse(agent.ExtraInfo);

                    var company = $.grep(extraInfo, function (o) {
                        return o.control == "other" && o.othername.toLowerCase() == "company" && o.othervalue != "";
                    });
                    if (company.length) {
                        agent["Company"] = company[0].othervalue;
                    }
                } catch (err) {
                    console.log(err);
                }
            });

            modal = UIManager.loadModal('modal-showing',
                { "title": defaults.title, "contacts": result.Data.contacts, status: showingManager.DisplayShowingStatus },
                defaults,
                callback);

            modal.find(".new-agent").hide();

            if (defaults.title == "Edit Showing")
                modal.find(".btn-delete").show();
            else
                modal.find(".btn-delete").hide();


            if (!modal.loaded) {
                UIManager.formatView(this);

                $('.form_datetime').datetimepicker('setStartDate', null);

                //                $(".form_datetime").datetimepicker({
                //                    format: "m/d/yyyy",
                //                    autoclose: true,
                //                    startView: "month",
                //                    minView: "month",
                //                    maxView: "month",
                //                    todayBtn: true,
                //                    minuteStep: 15,
                //                    startDate: startDate,
                //                    pickerPosition: "bottom-left"
                //                });

                if (modal.find("#Start").val() == "12:00 AM") modal.find("#End").find("option").eq(0).attr('disabled', 'disabled').end().eq(1).attr('selected', 'selected');

                modal.find(".btn-addnew").on("click", function () {
                    modal.find("select[name=agentName]").val("-1").uniform();
                    modal.find(".new-agent").show();
                });

                modal.find("select[name=agentName]").on("change", function () {
                    if ($(this).val() == "-1") {
                        modal.find(".new-agent").show();
                    } else {
                        modal.find(".new-agent").hide();
                    }
                });

            }


            modal.modal("show");

        });
    };

    showingManager.showAddShowing = function () {
        if (api.getViewCache("disableShowingManager")) return;
        var defaults = { "title": "Add Showing", "agentName": "", "Name": "", "Phone": "", "Email": "", "Company": "", "date": "", "startTime": "12:00 AM", "endTime": "12:00 AM", "status": "", "note": "" };

        var callback = function (formData, modalComplete) {
            var extraInfo = [];
            if (formData.Company != "") {
                extraInfo = [{ "othername": "company", "othervalue": formData.Company, "control": "other"}];
            }
            formData = $.extend(formData, { idListing: showingManager.IdListing, channel: showingManager.ListingChannel, thumbnail: showingManager.Thumbnail, title: showingManager.ListingTitle, IdListingAgent: showingManager.IdAgents, startDate: formData.date + " " + formData.startTime, endDate: formData.date + " " + formData.endTime, "extraInfo": JSON.stringify(extraInfo) });


            api.addShowing(formData, function (result) {
                modalComplete(result);
                showingManager.renderShowings($("#Showings"));
            });

        };

        showingManager.showAddEditShowing(defaults, callback);
    };

    showingManager.editShowing = function (id) {
        if (api.getViewCache("disableShowingManager")) return;
        var data = $.grep(api.getViewCache("showingContext"), function (ele) {
            return ele.IdShowing == id;
        });
        var defaults = { "title": "Edit Showing", "agentName": data[0].IdContactShowingAgent, Name: "", Phone: "", Email: "", Company: "", "date": getShortDateString(new Date(data[0].StartDate)), "startTime": getShortTimeString(new Date(data[0].StartDate)), "endTime": getShortTimeString(new Date(data[0].EndDate)), "status": data[0].IdShowingStatusOption, "note": data[0].Note };
        var callback = function (formData, modalComplete) {
            if (formData.submittype == "delete") {
                api.deleteShowing({ idShowing: id }, function (result) {
                    modalComplete(result);
                    showingManager.renderShowings($("#Showings"));
                });
            }
            else {
                var extraInfo = [];
                if (formData.Company != "") {
                    extraInfo = [{ "othername": "company", "othervalue": formData.Company, "control": "other"}];
                }
                formData = $.extend(formData, { idShowing: id, startDate: formData.date + " " + formData.startTime, endDate: formData.date + " " + formData.endTime, "extraInfo": JSON.stringify(extraInfo) });
                api.updateShowing(formData, function (result) {
                    modalComplete(result);
                    showingManager.renderShowings($("#Showings"));
                });
            }

        };

        showingManager.showAddEditShowing(defaults, callback);
    };

    showingManager.renderShowings = function (currentNode) {
        if (api.getViewCache("disableShowingManager")) return;
        if (showingManager.Permissions != PermissionsEnum.FULL) {
            currentNode.html("");
        } else {
            var showinghtml = UIManager.getTemplate({ path: "misc/", template: "showings" });
            currentNode.html(showinghtml);

            currentNode.find("#showingList table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No showings found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"ip>",
                "pageLength": 5,
                "ajax": function (data, callback) {
                    api.getShowings({ idlisting: showingManager.IdListing }, function (response) {
                        if (response.Status) {
                            var result = response.Data.showings;
                            api.setViewCache("showingContext", result);
                            callback({ "data": result });
                        }

                    });
                },
                "columns": [
                    { "data": "StartDate", "width": "180px" },
                    { "data": "ShowingAgentName" },
                    { "data": "IdShowingStatusOption" },
                    { "data": "IdShowing", "width": "60px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [3] },
                    { "className": "center", "targets": [3] }
                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(0)', nRow).html(getShortDateString(new Date(aData.StartDate)) + ", " + getShortTimeString(new Date(aData.StartDate)) + "-" + getShortTimeString(new Date(aData.EndDate)));
                    var displayStatus = $.grep(showingManager.DisplayShowingStatus, function (ele, ind) {
                        return ele.Value == parseInt(aData.IdShowingStatusOption);
                    });
                    $('td:eq(2)', nRow).html((displayStatus.length) ? displayStatus[0].Key : "");

                    $('td:eq(3)', nRow).html('<button class="btn btn-xs btn-blue btn-editShowing" data-id="' + aData.IdShowing + '">Edit</button>');
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

        }

    };

    showingManager.renderInstruct = function (currentNode) {
        
        if (showingManager.Permissions == PermissionsEnum.NONE) {
            currentNode.html("");
        } else {
            api.getInstructions({ "idlisting": showingManager.IdListing }, function (response) {
                if (response.Status) {
                    var result = response.Data.instructions;
                    result.displayShowingInstructions = $.grep(showingManager.DisplayShowingInstructions, function (ele, ind) {
                        return ele.Value == result.ShowingInstruct;
                    });
                    result.displayShowingInstructions = result.displayShowingInstructions.length ? result.displayShowingInstructions[0].Key : "";

                    result.displayEntryInstructions = $.grep(showingManager.DisplayEntryInstructions, function (ele, ind) {
                        return ele.Value == result.EntryInstruct;
                    });
                    result.displayEntryInstructions = result.displayEntryInstructions.length ? result.displayEntryInstructions[0].Key : "";
                    api.setViewCache("instructionsContext", result);

                    var instructhtml = UIManager.getTemplate({ path: "misc/", template: "instructions", data: $.extend({}, { showEdit: (showingManager.Permissions == PermissionsEnum.FULL) }, result) });
                    currentNode.html(instructhtml);
                }
            });
        }

    };

    showingManager.editInstruct = function () {
        
        var ifactive = api.getViewCache("instructionsContext").IfActive;
        var ifvacant = api.getViewCache("instructionsContext").IfVacant;
        var showinginstruct = api.getViewCache("instructionsContext").ShowingInstruct;
        var entryinstruct = api.getViewCache("instructionsContext").EntryInstruct;
        var instructdetails = api.getViewCache("instructionsContext").InstructDetails;
        var note = api.getViewCache("instructionsContext").Note;

        var modal = UIManager.getModal(
                'modal-showing-instruct',
                { "showingInstruct": showinginstruct, "entryInstruct": entryinstruct, "instructDetails": instructdetails, "note": note },
                function (formData, modalComplete) {
                    if (!formData.ifActive) formData.ifActive = "No";
                    if (!formData.ifVacant) formData.ifVacant = "No";

                    //pass id listing
                    formData = $.extend(formData, { "idlisting": showingManager.IdListing });

                    api.updateInstructions(formData, function (result) {
                        if (result.Status) {
                            showingManager.renderInstruct($("#Instructs"));
                        }
                        modalComplete(result);
                    });

                }
            );

        if (ifactive == "Yes") modal.find(".ifactive").iCheck("check"); else modal.find(".ifactive").iCheck("uncheck");
        if (ifvacant == "Yes") modal.find(".ifvacant").iCheck("check"); else modal.find(".ifvacant").iCheck("uncheck");

        modal.modal("show");
    };

    showingManager.printShowings = function (address, domain) {
        if (api.getViewCache("disableShowingManager")) return "";
        var showingcontext = api.getViewCache("showingContext");
        var showinghtml = UIManager.getTemplate({ path: "misc/", template: "printshowings",
            data: {
                "address": address,
                "domain": domain,
                "showings": showingcontext,
                wrappedAddress: function () {
                    return function (text, render) {
                        var addressArr = render(text).split(",");
                        var content = "<ul>";
                        addressArr.forEach(function (ele, ind) {
                            if (ind == 0) content += ("<li>" + ele + "</li><li>");
                            else if (ind < addressArr.length - 2) content += (ele + ",");
                            else content += ele;
                        });
                        content += "</li></ul>";
                        return content;
                    };
                },
                wrappedDate: function () {
                    return function (text, render) {
                        var dateArr = render(text).split(",");
                        var content = getShortDateString(new Date(dateArr[0])) + ", " + getShortTimeString(new Date(dateArr[0])) + "-" + getShortTimeString(new Date(dateArr[1]));
                        return content;
                    }
                },
                wrappedStatus: function () {
                    return function (text, render) {
                        var status = render(text);
                        var displayStatus = $.grep(showingManager.DisplayShowingStatus, function (ele, ind) {
                            return ele.Value == parseInt(status);
                        });
                        return (displayStatus.length) ? displayStatus[0].Key : "";
                    }
                }
            }
        });

        return showinghtml;
    };

    return showingManager;
});
