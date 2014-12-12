define(["uimanager", "api", "mobile", "config", "modals/upload-manager", "backbone"], function (UIManager, api, mobile, config, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.file = new publicUpload({ IdFileType: FileTypeEnum.DOCUMENT });
            api.setViewCache("file", this.file); //just in case..
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        renderMobile: function (options) {
            //TODO
        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "documentmanager", data: options }));
            UIManager.formatView(this);
            var icons = { "image": "icon-picture", "folder": "icon-folder-close" };

            var oTable = this.$("#myDocuments table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"ip>",
                "sAjaxSource": "",
                //                "ajax": function (data, callback) {
                //                    api.getPublicFiles({ IdFileType: FileTypeEnum.DOCUMENT }, function (result) {
                //                        //api.setViewCache("documents", result);
                //                        callback({ "data": result });
                //                    });
                //                },
                "data": [{ "IdFile": 115, "FileName": "2014-09-22_1708.png", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "11/26/2014 11:41:25 AM", "FileType": "image" }, { "IdFile": 125, "FileName": "contract template", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "12/04/2014 11:41:25 AM", "FileType": "folder"}],
                "columns": [
                    { "data": "FileName" },
                    { "data": "DateCreated", "width": "220px" },
                    { "data": null, "width": "90px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2] }
                ],
                "rowCallback": function (nRow, aData) {
                    $(nRow).data("id", aData.IdFile);
                    for (var prop in icons) {
                        console.log(prop);
                        if (prop == aData.FileType) {
                            var icon = icons[prop];
                            console.log(icon);
                        }
                    }
                    $('td:eq(0)', nRow).html('<a href="' + aData.Url + '" target="_blank"><i class="' + icon + '"></i> ' + aData.FileName + '</a>');

                    if (options.UserDetail.UserType !== "Agent") {
                        var actionhtml = "<button class='tip btn btn-red delete' title='Delete' data-id='" + aData.IdFile + "'><i class='icon-remove'></i></button>";
                        $('td:eq(2)', nRow).html(actionhtml);
                        $(nRow).find(".tip").tooltip("destroy").tooltip();
                    } else {
                        $('td:eq(2)', nRow).html("");
                    }
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("body").on("refresh.publicUpload", function (e) {
                oTable.ajax.reload();
            });

        },

        events: {
            "click #toolBar #btnUpload": "uploadFile",
            "click .delete": 'deleteFile'
        },

        uploadFile: function () {
            this.file.showFileUpload();
        },

        deleteFile: function (e) {
            var id = $(e.currentTarget).data("id");
            var oTable = $("#myDocuments table").DataTable();
            api.deleteFile({ IdFile: id }, function (result) {

                UIManager.promptResult(result, "Delete File");
                if (result.Status)
                    oTable.ajax.reload();
            });
        }

    });
});