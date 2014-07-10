define(["mustache", "uimanager", "api", "mobile", "config", "modals/showing-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, showingManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);

            this.render(options);
            this.initTools();
        },

        render: function (options) {
            var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];
            var types = [{ type: "doc", icon: "file" }, { type: "pdf", icon: "columns" }, { type: "img", icon: "picture"}];

            var loadRowData = $.proxy(this.loadRowData, this);

            this.$el.html(UIManager.getTemplate({ template: "listingdetail", data: options }));
            UIManager.formatView(this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: listingResult });
                $("#dataListing").html(listinghtml);

                //dummy data from api.getAdditionalDocs()
                var data = [{ "FileId": 1, "FileName": "Floormap.pdf", "FileSize": 1000, "DateCreated": 123456789, "Link": "http://placehold.it/240x100" }, { "FileId": 2, "FileName": "Note.doc", "FileSize": 3024, "DateCreated": 123456789, "Link": "http://placehold.it/240x100" }, { "FileId": 3, "FileName": "ShowcaseShowcaseShowcase.img", "FileSize": 10240, "DateCreated": 123456789, "Link": "http://placehold.it/240x100" }, { "FileId": 4, "FileName": "Form.doc", "FileSize": 600, "DateCreated": 123456789, "Link": "http://placehold.it/240x100"}];

                data.forEach(function (ele, ind) {
                    var name = ele.FileName.split(".")[0];
                    var type = ele.FileName.split(".")[1];
                    var size = ele.FileSize;

                    for (i = 0; i < types.length; i++) {
                        if (type == types[i].type) ele.Type = types[i].icon;
                    }

                    if (name.length > 8) ele.FileName = name.slice(0, 7) + "..." + type;
                    if (size >= 1024) ele.FileSize = (size / 1024).toFixed(2) + "MB";
                    else ele.FileSize = size + "KB";

                });
                var dochtml = UIManager.getTemplate({ path: "misc/", template: "docs", data: { "AdditionalDocs": data} });
                $("#dataListing").find("#Docs").html(dochtml);

                showingManager.render($("#dataListing"), api.getViewCache("idListing"));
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

        processShowing: function () {
            var modal = UIManager.getModal(
                    'modal-showing',
                    { "title": "Add Showing", "agentName": "", "date": "", "startTime": "", "endTime": "", "status": "", "note": "" },
                    function (formData, modalComplete) {
                        console.log(formData);
                        api.addShowing(formData, function (result) {
                            return result.Data.Id
                        });
                        //showingManager.renderShowings($("#Showings"),api.getViewCache("idListing") );
                    });

            modal.modal("show");
        },

        editShowing: function (e) {
            var id = $(e.currentTarget).data("id");
            showingManager.editShowing(id);
        },

        editInstruct: function () {
            showingManager.editInstruct(api.getViewCache("idListing"));
        }

    });
});