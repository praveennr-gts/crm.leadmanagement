define(["mustache", "uimanager", "api", "mobile", "config", "modals/calendar-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, calendarManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);
            api.setViewCache("listingContext", null);

            this.render(options);
            this.initTools();
        },

        render: function (options) {
            var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];
            var loadRowData = $.proxy(this.loadRowData, this);

            this.$el.html(UIManager.getTemplate({ template: "listingdetail", data: options }));
            UIManager.formatView(this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {
                //dummy data
                listingResult = $.extend(listingResult, { "ShowingStatus": "Active", "IfActive": "Yes", "IfVacant": "No", "ShowingInstruct": "Client confirmation", "EntryInstruct": "Owner/Tenant/Agent Opens", "InstructDetails": "Owner Kate is to be called for appointments 609-442-6872. Key 40", "ListingAgent": "Phyllis Scherr", "Note": "" });
                api.setViewCache("listingContext", listingResult);
                //console.log(listingResult);

                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: listingResult });
                $("#dataListing").html(listinghtml);

                var myListings = $("#showingList table").DataTable({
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
                    "data": [{ "Date": "7/9/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "ShowingId": 111, "Note": "" }, { "Date": "7/10/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Jackie Kilkenny", "Status": 1, "ShowingId": 222, "Note": "" }, { "Date": "7/11/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "ShowingId": 111, "Note": "" }, { "Date": "7/15/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Jackie Kilkenny", "Status": 1, "ShowingId": 222, "Note": "" }, { "Date": "7/13/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "ShowingId": 111, "Note": "" }, { "Date": "7/18/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Jackie Kilkenny", "Status": 1, "ShowingId": 222, "Note": ""}],
                    "columns": [
                    { "data": "Date", "width": "180px" },
                    { "data": "ShowingAgent" },
                    { "data": "Status" },
                    { "data": "ShowingId", "width": "60px" }
                ],
                    "columnDefs": [
                    { "orderable": false, "targets": [3] },
                    { "className": "center", "targets": [3] }
                ],
                    "rowCallback": function (nRow, aData) {
                        loadRowData(nRow, aData, options.isMobile);
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });
            });

            $("body").on("change", "#Start", function () {
                var value = $(this).val();
                var index = timeArr.indexOf(value);

                $("#End option").removeAttr("disabled").removeAttr("selected");
                for (var i = 0; i < index + 1; i++) {
                    $("#End option").eq(i).attr("disabled", "disabled");
                }
                if (index == ($("#End option").length - 1)) $("#End option").eq(0).removeAttr('disabled').attr('selected', 'selected');
                else $("#End option").eq(index + 1).attr('selected', 'selected');

                $.uniform.update(".uniform");
            });

            return this;
        },

        initTools: function () {
            var startDate = getTodayDate("yyyy-mm-dd");
            var modal = UIManager.loadModal('modal-showing', { "title": "Add Showing" });
            UIManager.loadModal('modal-showing-instruct');

            UIManager.formatView(this);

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

            if (modal.find("#Start").val() == "12:00 AM") modal.find("#End").find("option").eq(0).attr('disabled', 'disabled').end().eq(1).attr('selected', 'selected');
        },

        events: {
            "click #btn_addShowing": "processShowing",
            "click .btn-editShowing": "editShowing",
            "click #btn_editInstruct": "editInstruct"
        },

        loadRowData: function (nRow, aData, isMobile) {
            $('td:eq(0)', nRow).html(aData.Date + ", " + aData.StartTime + "-" + aData.EndTime);
            $('td:eq(3)', nRow).html('<button class="btn btn-xs btn-blue btn-editShowing" data-id="' + aData.ShowingId + '">Edit</button>');
        },

        processShowing: function () {
            var modal = UIManager.getModal(
                    'modal-showing',
                    { "title": "Add Showing", "name": "", "date": "", "startTime": "", "endTime": "", "status": "", "note": "" },
                    function (formData, modalComplete) {
                        console.log(formData);
                        //api.addShowing
                    });

            modal.modal("show");
        },

        editShowing: function (e) {
            var id = $(e.currentTarget).data("id");
            //dummy data
            var data = { "Date": "7/9/2014", "StartTime": "3:00 PM", "EndTime": "3:30 PM", "ShowingAgent": "Susan Smith", "Status": 1, "ShowingId": 111, "Note": "" };

            var modal = UIManager.getModal(
            'modal-showing',
            { "title": "Edit Showing", "name": data.ShowingAgent, "date": data.Date, "startTime": data.StartTime, "endTime": data.EndTime, "status": data.Status, "note": data.Note },
            function (formData, modalComplete) {
                formData = $.extend(formData, { "idshowing": id });
                console.log(formData);
                //api.updateShowing
            }
            );
            modal.modal("show");
        },

        editInstruct: function () {
            var ifactive = api.getViewCache("listingContext").IfActive;
            var ifvacant = api.getViewCache("listingContext").IfVacant;
            var showinginstruct = api.getViewCache("listingContext").ShowingInstruct;
            var entryinstruct = api.getViewCache("listingContext").EntryInstruct;
            var instructdetails = api.getViewCache("listingContext").InstructDetails;
            var note = api.getViewCache("listingContext").Note;

            var modal = UIManager.getModal(
                'modal-showing-instruct',
                { "showingInstruct": showinginstruct, "entryInstruct": entryinstruct, "instructDetails": instructdetails, "note": note },
                function (formData, modalComplete) {
                    if (!formData.ifActive) formData.ifActive = "No";
                    if (!formData.ifVacant) formData.ifVacant = "No";
                    console.log(formData);
                    //api.updateShowingInstruct
                }
            );

            if (ifactive == "Yes") modal.find(".ifactive").iCheck("check"); else modal.find(".ifactive").iCheck("uncheck");
            if (ifvacant == "Yes") modal.find(".ifvacant").iCheck("check"); else modal.find(".ifvacant").iCheck("uncheck");

            modal.modal("show");
        }

    });
});