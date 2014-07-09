define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var showingManager = {};

    showingManager.render = function (parentNode) {
        UIManager.loadModal('modal-showing-instruct');

        showingManager.renderShowings(parentNode.find("#Showings"));
        showingManager.renderInstruct(parentNode.find("#Instructs"));
    };

    showingManager.renderShowings = function (currentNode) {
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
            //                "ajax": function (data, callback) {
            //                    api.getLeads({}, function (result) {
            //                        callback({ "data": result });
            //                    });
            //                },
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

    showingManager.renderInstruct = function (currentNode) {
        //dummy data from api.getShowings()
        var instructions = { "ShowingStatus": "Active", "IfActive": "Yes", "IfVacant": "No", "ShowingInstruct": "Client confirmation", "EntryInstruct": "Owner/Tenant/Agent Opens", "InstructDetails": "Owner Kate is to be called for appointments 609-442-6872. Key 40", "ListingAgent": "Phyllis Scherr", "Note": "" };
        api.setViewCache("showingContext", instructions);

        var instructhtml = UIManager.getTemplate({ path: "misc/", template: "instructions", data: instructions });
        currentNode.html(instructhtml);

    };

    showingManager.editShowing = function (id) {
        //dummy data from api.getShowing()
        var data = { "Date": "7/9/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "IdShowing": 111, "Note": "" };

        var modal = UIManager.getModal(
            'modal-showing',
            { "title": "Edit Showing", "agentName": data.ShowingAgent, "date": data.Date, "startTime": data.StartTime, "endTime": data.EndTime, "status": data.Status, "note": data.Note },
            function (formData, modalComplete) {
                formData = $.extend(formData, { "idshowing": id });
                console.log(formData);
                //api.updateShowing
                //showingManager.renderShowings($("#Showings"));
            }
            );
        modal.modal("show");
    };

    showingManager.editInstruct = function () {
        var ifactive = api.getViewCache("showingContext").IfActive;
        var ifvacant = api.getViewCache("showingContext").IfVacant;
        var showinginstruct = api.getViewCache("showingContext").ShowingInstruct;
        var entryinstruct = api.getViewCache("showingContext").EntryInstruct;
        var instructdetails = api.getViewCache("showingContext").InstructDetails;
        var note = api.getViewCache("showingContext").Note;

        var modal = UIManager.getModal(
                'modal-showing-instruct',
                { "showingInstruct": showinginstruct, "entryInstruct": entryinstruct, "instructDetails": instructdetails, "note": note },
                function (formData, modalComplete) {
                    if (!formData.ifActive) formData.ifActive = "No";
                    if (!formData.ifVacant) formData.ifVacant = "No";
                    console.log(formData);
                    //api.updateShowingInstruct
                    //showingManager.renderInstruct($("#Instructs"));
                }
            );

        if (ifactive == "Yes") modal.find(".ifactive").iCheck("check"); else modal.find(".ifactive").iCheck("uncheck");
        if (ifvacant == "Yes") modal.find(".ifvacant").iCheck("check"); else modal.find(".ifvacant").iCheck("uncheck");

        modal.modal("show");
    };

    return showingManager;
});
