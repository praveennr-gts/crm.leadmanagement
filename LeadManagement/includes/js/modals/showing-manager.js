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

    showingManager.render = function (parentNode, idlisting) {
        UIManager.loadModal('modal-showing-instruct',
            { DisplayEntryInstructions: showingManager.DisplayEntryInstructions,
                DisplayShowingInstructions: showingManager.DisplayShowingInstructions
            });
        showingManager.renderShowings(parentNode.find("#Showings"), idlisting);
        showingManager.renderInstruct(parentNode.find("#Instructs"), idlisting);
    };

    showingManager.renderShowings = function (currentNode, idlisting) {
        var showinghtml = UIManager.getTemplate({ path: "misc/", template: "showings" });
        currentNode.html(showinghtml);

        currentNode.find("#showingList table").DataTable({
            "autoWidth": false,
            "lengthChange": false,
            "language": {
                "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                "emptyTable": "<span> No records found ...</span>"
            },
            "pagingType": "full_numbers",
            "dom": "t<\"table-footer\"ip>",
            "pageLength": 5,
            //            "ajax": function (data, callback) {
            //                api.getShowings({idlisting:idlisting}, function (result) {
            //                    api.setViewCache("showingContext", result);
            //                    callback({ "data": result });
            //                });
            //            },
            //dummy data
            "data": [{ "Date": "7/9/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "IdShowing": 111, "Note": "" }, { "Date": "7/10/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Jackie Kilkenny", "Status": 1, "IdShowing": 222, "Note": "" }, { "Date": "7/11/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "IdShowing": 111, "Note": "" }, { "Date": "7/15/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Jackie Kilkenny", "Status": 1, "IdShowing": 222, "Note": "" }, { "Date": "7/13/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "IdShowing": 111, "Note": "" }, { "Date": "7/18/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Jackie Kilkenny", "Status": 1, "IdShowing": 222, "Note": ""}],
            "columns": [
                    { "data": "Date", "width": "180px" },
                    { "data": "ShowingAgent" },
                    { "data": "Status" },
                    { "data": "IdShowing", "width": "60px" }
                ],
            "columnDefs": [
                    { "orderable": false, "targets": [3] },
                    { "className": "center", "targets": [3] }
                ],
            "rowCallback": function (nRow, aData) {
                $('td:eq(0)', nRow).html(aData.Date + ", " + aData.StartTime + "-" + aData.EndTime);
                $('td:eq(3)', nRow).html('<button class="btn btn-xs btn-blue btn-editShowing" data-id="' + aData.IdShowing + '">Edit</button>');
            },
            "footerCallback": function (thead, data, start, end, display) {
                $("#lbl_count").html(display.length);
            }
        });

    };

    showingManager.editShowing = function (id) {
        //dummy data from api.getShowing()
        //var data = { "Date": "7/9/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "IdShowing": 111, "Note": "" };
        var data = api.getViewCache("showingContext");
        var modal = UIManager.getModal(
            'modal-showing',
            { "title": "Edit Showing", "agentName": data.ShowingAgent, "date": data.Date, "startTime": data.StartTime, "endTime": data.EndTime, "status": data.Status, "note": data.Note },
            function (formData, modalComplete) {
                formData = $.extend(formData, { "idshowing": id, "idlisting": data.IdListing });
                api.updateShowing(formData, function (result) {
                    if (result.Status) {
                        showingManager.renderShowings($("#Showings"), data.IdListing);
                    }
                    modalComplete(result);
                });
            }
            );
        modal.modal("show");
    };
    showingManager.renderInstruct = function (currentNode, idlisting) {
        //dummy data from api.getShowingInstructions() 
        //TODO: uncomment 

        api.getInstructions({ "idlisting": idlisting }, function (result) {
           
            result.displayShowingInstructions = $.grep(showingManager.DisplayShowingInstructions, function (ele, ind) {
                return ele.Value == result.EntryInstruct;
            });
            result.displayShowingInstructions = result.displayShowingInstructions.length ? result.displayShowingInstructions[0].Key : "";
            
            result.displayEntryInstructions = $.grep(showingManager.DisplayShowingInstructions, function (ele, ind) {
                return ele.Value == result.ShowingInstruct;
            });
            result.displayEntryInstructions = result.displayEntryInstructions.length ? result.displayEntryInstructions[0].Key : "";
            api.setViewCache("instructionsContext", result);
            console.log(result);
            var instructhtml = UIManager.getTemplate({ path: "misc/", template: "instructions", data: result });
            currentNode.html(instructhtml);
        });
    };

    showingManager.editInstruct = function (idlisting) {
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
                    formData = $.extend(formData, { "idlisting": idlisting });
                    console.log(formData);
                    api.updateInstructions(formData, function (result) {
                        if (result.Status) {
                            showingManager.renderInstruct($("#Instructs"), idlisting);
                        }
                        modalComplete(result);
                    });

                }
            );

        if (ifactive == "Yes") modal.find(".ifactive").iCheck("check"); else modal.find(".ifactive").iCheck("uncheck");
        if (ifvacant == "Yes") modal.find(".ifvacant").iCheck("check"); else modal.find(".ifvacant").iCheck("uncheck");

        modal.modal("show");
    };

    return showingManager;
});
