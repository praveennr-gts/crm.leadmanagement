define(["mustache", "uimanager", "api", "modals/drip-email-new", "modals/upload-manager", "backbone", "ckeditor-jquery"], function (Mustache, UIManager, api, dripEmail, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            api.setViewCache("upload", new publicUpload({ IdFileType: FileTypeEnum.MEDIA }));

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
            "click #toolBar #btnAdd": "addTemplate",
            "click .btn-edit-template": "editTemplate",
            "click .btn-clone-template": "cloneTemplate",
            "click .btn-template-detail": "navigateToDetail",
            "click #btn_drip": "dripEmailWizard"
        },

        renderBrowser: function (options) {
            var el = this.$el;
            api.getTemplates({}, function (result) {
                api.setViewCache("tempatesLookup", result);

                el.html(UIManager.getTemplate({
                    template: "templatemanager",
                    data: {
                        "templates": result,
                        "wrapped": function () {
                            return function (text, render) {
                                return render(text).split(" ")[0];
                            };
                        },
                        "checked": function () {
                            return function(text, render) {
                                if (render(text) == "Y") return '<span class="label label-default">S</span>';
                                else return "";
                            };
                        }
                    }
                }));
            });

            this.initTools();

            //            var oTable = this.$("#myTemplates table").DataTable({
            //                "autoWidth": false,
            //                "lengthChange": false,
            //                "language": {
            //                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
            //                    "emptyTable": "<span> No records found ...</span>"
            //                },
            //                "pagingType": "full_numbers",
            //                "dom": "<\"table-header\">t<\"table-footer\"ip>",
            //                "sAjaxSource": "",
            //                "ajax": function (data, callback) {
            //                    //TODO: ask Brian if we will use the Body of each template here? if not we can send only what we need to display the templates
            //                    api.getTemplates({}, function (result) {
            //                        api.setViewCache("tempatesLookup", result);
            //                        callback({ "data": result });
            //                    });
            //                },
            //                "columns": [
            //                    { "data": "Name" },
            //                    { "data": "DateModified", "width": "220px" },
            //                    { "data": null, "width": "120px" }
            //                ],
            //                "columnDefs": [
            //                    { "orderable": false, "targets": [2] },
            //                    { "className": "center", "targets": [2] }
            //                ],
            //                "rowCallback": function (nRow, aData) {
            //                    $(nRow).data("id", aData.IdEmailTemplate);
            //                    $('td:eq(0)', nRow).html('<a class="btn-template-detail" data-id="' + aData.IdEmailTemplate + '">' + aData.Name + ((aData.IsShared == "Y") ? '<span style="margin-left:10px;" class="label label-blue">SHARED</span>' : "") + '</a>');
            //                    var actionhtml = "<button class='tip btn-edit-template btn btn-blue' title='Edit'><i class='icon-pencil'></i></button><button class='tip btn-clone-template btn btn-gold' title='Clone'><i class='icon-copy'></i></button>";
            //                    $('td:eq(2)', nRow).html(actionhtml);
            //                    $(nRow).find(".tip").tooltip("destroy").tooltip();
            //                },
            //                "footerCallback": function (thead, data, start, end, display) {
            //                    $("#lbl_count").html(display.length);
            //                }
            //            });

            //            $("#myTemplates .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>').addClass("clearfix");
            //            $("#tableFilter").on('keyup change', 'input', function () {
            //                oTable.column(0).search(this.value).draw();
            //            });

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
            this.wizardDripEmail.showWizard(null, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        },

        initTools: function () {
            UIManager.loadModal('modal-template');
        },

        renderMobile: function (options) {
            //TODO
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest(".template").data("id");
            UIManager.navigateTo("TemplateDetail", { id: id });
        },

        addTemplate: function () {
            var modal = UIManager.getModal(
                'modal-template',
                { "title": "Add Template", "Name": "", "DefaultCC": "", "DefaultBCC": "", "Subject": "" },
                function (formData, modalComplete) {
                    var params = $.extend({ "Body": "" }, formData);
                    //console.log(params);
                    api.addTemplate(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate }); }, 500);
                        }
                    });
                });
            modal.modal("show");
        },

        editTemplate: function (e) {
            var id = $(e.currentTarget).closest(".template").data("id");
            //get the template data from the template lookup
            var editTemplate = $.grep(api.getViewCache("tempatesLookup"), function (template) {
                return template.IdEmailTemplate == id;
            });
            var modal = UIManager.getModal(
                'modal-template',
                $.extend({ title: "Edit Template" }, editTemplate[0]),
                function (formData, modalComplete) {
                    var params = $.extend({ IdEmailTemplate: id }, formData);
                    //console.log(params);
                    api.updateTemplate(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: id }); }, 500);
                        }
                    });
                });
            modal.modal("show");
        },

        cloneTemplate: function (e) {
            var id = $(e.currentTarget).closest(".template").data("id");
            //get the template data from the template lookup
            api.getTemplate({ IdEmailTemplate: id }, function (data) {
                //console.log(data);
                data.Name = data.Name + " - CLONE";
                delete data.IdEmailTemplate;
                delete data.DateModified;

                api.addTemplate(data, function (result) {
                    //console.log(result);
                    if (result.Status) {
                        UIManager.promptResult({ Status: true }, "Cloning template");
                        data.IdEmailTemplate = result.Data.IdEmailTemplate;
                        data = $.extend({}, data, {
                            "wrapped": function () {
                                return function (text, render) {
                                    return render(text).split(" ")[0];
                                };
                            },
                            "checked": function () {
                                return function (text, render) {
                                    if (render(text) == "Y") return '<span class="label label-default">S</span>';
                                    else return "";
                                }
                            }
                        });
                        $("#myTemplates").append(Mustache.render($("#tpl_template").html(), data));

                    } else {
                        UIManager.promptResult({ Status: false }, "Cloning Template");
                    }
                });
            });
        }

    });
});