define(["uimanager", "api", "modals/drip-email-new", "modals/upload-manager", "backbone", "ckeditor-jquery"], function (UIManager, api, dripEmail, uploadManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            api.setViewCache("upload", new uploadManager({IdFileType:FileTypeEnum.MEDIA}));
            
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
            "click #toolBar #btnUpload": "uploadMedia",
            "click .btn-template-detail": "navigateToDetail",
            "click #btn_drip": "dripEmailWizard"
        },
        uploadMedia: function () {
             api.getViewCache("upload").showFileUpload();
        },
        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "templatemanager", data: options }));
            UIManager.formatView(this);
            this.initTools();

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
                "ajax": function (data, callback) {
                    //TODO: ask Brian if we will use the Body of each template here? if not we can send only what we need to display the templates
                    api.getTemplates({}, function (result) {
                        api.setViewCache("tempatesLookup", result);
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "DateModified", "width": "220px" },
                    { "data": null, "width": "90px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2] }
                ],
                "rowCallback": function (nRow, aData) {
                    $(nRow).data("id", aData.IdEmailTemplate);
                    $('td:eq(0)', nRow).html('<a class="btn-template-detail" data-id="' + aData.IdEmailTemplate + '">' + aData.Name + '</a>');
                    var actionhtml = "<button class='tip btn-edit-template btn btn-blue' title='Edit'><i class='icon-pencil'></i></button>";
                    $('td:eq(2)', nRow).html(actionhtml);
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

            oTable.on("click.editTemplate", ".btn-edit-template", function () {
                var ele = $(this);
                var id = ele.closest("tr").data("id");
                //console.log(id);
                //get the template data from the template lookup
                var editTemplate = $.grep(api.getViewCache("tempatesLookup"), function (template) {
                    return template.IdEmailTemplate == id;
                });
                //console.log($.extend({ title: "Edit Template", IdEmailTemplate: id }, editTemplate[0]));
                var myTable = $("#myTemplates table").DataTable();
                var modal = UIManager.getModal(
                'modal-template',
                $.extend({ title: "Edit Template" }, editTemplate[0]),
                function (formData, modalComplete) {
                    var params = $.extend({ IdEmailTemplate: id, Body: "" }, formData);
                    console.log(params);
                    api.updateTemplate(params, function (result) {
                        modalComplete(result);
                        myTable.ajax.reload();
                    });
                });
                modal.modal("show");
            });

            $("body").on("refresh.publicUpload", function (e) {
                api.getViewCache("upload").getFiles();
            });

        },
        dripEmailWizard: function () {
            if (!this.wizardDripEmail) {
                var tempTemplates = [];
                $.each(api.getViewCache("tempatesLookup"), function (ind, template) {
                    tempTemplates.push({ "id": template.IdEmailTemplate, "name": template.Name });
                });
                this.wizardDripEmail = new dripEmail(
                                            { templates: tempTemplates,
                                                type: EmailTemplateTypeEnum.CUSTOMIZED,
                                                comments: ""
                                            });
            }
            this.wizardDripEmail.showWizard();
        },
        initTools: function () {
            UIManager.loadModal('modal-template');
        },

        renderMobile: function (options) {
            //TODO
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("TemplateDetail", { id: id });
        },

        processTemplate: function () {
            var myTable = $("#myTemplates table").DataTable();
            var modal = UIManager.getModal(
                'modal-template',
                { "title": "Add Template", "Name": "", "DefaultCC": "", "DefaultBCC": "", "Subject": "" },
                function (formData, modalComplete) {
                    var params = $.extend({ "Body": "" }, formData);
                    console.log(params);
                    api.addTemplate(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate }); }, 500);
                        }
                        //myTable.ajax.reload();
                    });
                });
            modal.modal("show");
        }
    });
});