define(["mustache", "uimanager", "api", "mobile", "backbone"], function (Mustache, UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
           
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click #toolBar #btnAdd": "processTemplate",
            "click .btn-template-detail": "navigateToDetail"
        },

        renderBrowser: function (options) {
            console.log("here");
            this.$el.html(UIManager.getTemplate({ template: "templatemanager", data: options }));
            UIManager.formatView(this);
            this.initTools();
            //TODO: if the templatesLookup will be used in other functins create a view variable
            var tempatesLookup = [];

            var oTable = this.$("#myTemplates table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "ajax": function (data, callback, settings) {
                    api.getTemplates({}, function (result) {
                        tempatesLookup = result;
                        callback({ "data": result });
                    });
                },
                "columns": [
                //TODO: check the width - looks uggly
                    {"data": "Name", "width": "160px" },
                    { "data": "IdTriggerEvent", "width": "160px" },
                    { "data": "Active", "width": "130px" },
                    { "data": "DateModified" },
                    { "data": null, "width": "170px" }
                ],
                "columnDefs": [
                //TODO - set up the columns for sorting...

                ],
                "rowCallback": function (nRow, aData) {
                    $(nRow).data("id", aData.IdEmailTemplate);
                    $(nRow).data("active", aData.Active);
                    console.log(typeof aData.IdTriggerEvent);
                    console.log(aData.IdTriggeredEvent);
                    var displayEvent = { "1000": "New Lead", 2000: "Reassign Lead", 0: "None"}[aData.IdTriggerEvent];
                    $('td:eq(1)', nRow).html(displayEvent);
                    $('td:eq(2)', nRow).html(aData.Active == "N" ? "Inactive" : "Active");
                    var color = aData.Active == "Y" ? "green" : "default";
                    var actionhtml = "<button class='" + "tip btn-template-toggle btn btn-" + color + "' title='Change Status'><i class='icon-off'></i></button>";
                    actionhtml += "<button class='tip btn-edit-template btn btn-blue' title='Edit'><i class='icon-pencil'></i></button>";
                    $('td:eq(4)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();

                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myTemplates .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>').addClass("clearfix");
            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(0).search(this.value).draw();
            });

            oTable.on("click.toggleActive", ".btn-template-toggle", function () {
                var ele = $(this);
                var id = ele.closest("tr").data("id");
                var active = ele.closest("tr").data("active");
                var params = $.extend({}, { IdEmailTemplate: id, active: (active == "N" ? "Y" : "N") });
                api.updateTemplate(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success updating template");
                        if (ele.hasClass("btn-green")) {
                            ele.removeClass("btn-green").addClass("btn-default");
                        } else {
                            ele.removeClass("btn-default").addClass("btn-green");
                        }
                        ele.closest("tr").data("active", (active == "N" ? "Y" : "N"));
                        var statusText = (active == "Y") ? "Inactive" : "Active";
                        ele.closest("tr").find("td:nth-last-child(3)").text(statusText);
                        ele.tooltip("destroy").tooltip();
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Template active");
                    }
                });
            });

            oTable.on("click.editTemplate", ".btn-edit-template", function () {
                var ele = $(this);
                var id = ele.closest("tr").data("id");
                console.log(id);
                //get the template data from the template lookup
                var editTemplate = $.grep(tempatesLookup, function (template) {
                    return template.IdEmailTemplate == id;
                });
                console.log($.extend({ title: "Edit Template", IdEmailTemplate: id }, editTemplate[0]));
                var myTable = $("#myTemplates table").DataTable();
                var modal = UIManager.getModal(
                'modal-template',
                $.extend({ title: "Edit Template" }, editTemplate[0]),
                function (formData, modalComplete) {
                    formData = $.extend({ IdEmailTemplate: id }, formData);
                    api.updateTemplate(formData, function (result) {
                        modalComplete(result);
                        myTable.ajax.reload();
                    });
                });
                modal.modal("show");
            });

        },
        initTools: function () {
            UIManager.loadModal('modal-template');
        },
        renderMobile: function (options) {
            //TODO
        },

        navigateToDetail: function (e) {
            var id = $(e.target).closest("tr").data("id");
            UIManager.navigateTo("TemplateDetail", { id: id });
        },

        processTemplate: function () {
            var myTable = $("#myTemplates table").DataTable();
            var modal = UIManager.getModal(
                'modal-template',
                { "title": "Add Template", "Name": "", "DefaultCC": "", "DefaultBCC": "", "Subject": "", "Body": "", "IdTriggerEvent": 0, "Active": "N" },
                function (formData, modalComplete) {
                    formData = $.extend({}, formData);
                    api.addTemplate(formData, function (result) {
                        modalComplete(result);
                        myTable.ajax.reload();
                    });
                });
            modal.modal("show");
        }
    });
});