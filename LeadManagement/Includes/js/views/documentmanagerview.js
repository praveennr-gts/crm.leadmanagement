define(["uimanager", "api", "mobile", "config", "mustache", "modals/upload-manager", "backbone"], function (UIManager, api, mobile, config, Mustache, publicUpload) {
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

            //            var icons = { "image": "icon-picture", "folder": "icon-folder-close" };
            //            var oTable = this.$("#myDocuments table").DataTable({
            //                "autoWidth": false,
            //                "lengthChange": false,
            //                "language": {
            //                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
            //                    "emptyTable": "<span> No records found ...</span>"
            //                },
            //                "pagingType": "full_numbers",
            //                "dom": "t<\"table-footer\"ip>",
            //                "sAjaxSource": "",
            //                //                "ajax": function (data, callback) {
            //                //                    api.getPublicFiles({ IdFileType: FileTypeEnum.DOCUMENT }, function (result) {
            //                //                        //api.setViewCache("documents", result);
            //                //                        callback({ "data": result });
            //                //                    });
            //                //                },
            //                "data": [{ "IdFile": 115, "FileName": "2014-09-22_1708.png", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "11/26/2014 11:41:25 AM", "FileType": "image" }, { "IdFile": 125, "FileName": "contract template", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "12/04/2014 11:41:25 AM", "FileType": "folder"}],
            //                "columns": [
            //                    { "data": "FileName" },
            //                    { "data": "DateCreated", "width": "220px" },
            //                    { "data": null, "width": "90px" }
            //                ],
            //                "columnDefs": [
            //                    { "orderable": false, "targets": [2] },
            //                    { "className": "center", "targets": [2] }
            //                ],
            //                "rowCallback": function (nRow, aData) {
            //                    $(nRow).data("id", aData.IdFile);
            //                    for (var prop in icons) {
            //                        if (prop == aData.FileType) {
            //                            var icon = icons[prop];
            //                        }
            //                    }
            //                    $('td:eq(0)', nRow).html('<a href="' + aData.Url + '" target="_blank"><i class="' + icon + '"></i> ' + aData.FileName + '</a>');

            //                    if (options.UserDetail.UserType !== "Agent") {
            //                        var actionhtml = "<button class='tip btn btn-red delete' title='Delete' data-id='" + aData.IdFile + "'><i class='icon-remove'></i></button>";
            //                        $('td:eq(2)', nRow).html(actionhtml);
            //                        $(nRow).find(".tip").tooltip("destroy").tooltip();
            //                    } else {
            //                        $('td:eq(2)', nRow).html("");
            //                    }
            //                },
            //                "footerCallback": function (thead, data, start, end, display) {
            //                    $("#lbl_count").html(display.length);
            //                }
            //            });

            //            $("body").on("refresh.publicUpload", function (e) {
            //                oTable.ajax.reload();
            //            });

            var dummydata = [
                        { "id": "0", "parent": "#", "text": "Root", "type": "folder", "IdFile": "", "FileName": "", "Url": "", "DateCreated": "", "FileType": "folder", "state": { "opened": true} },
                        { "id": "file115", "parent": "0", "text": "2014-11-03_0600.png", "type": "image", "IdFile": 115, "FileName": "2014-11-03_0600.png", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "11/26/2014 11:41:25 AM", "FileType": "image" },
                        { "id": "file125", "parent": "0", "text": "Contract Template", "type": "folder", "IdFile": 125, "FileName": "Contract Template", "Url": "", "DateCreated": "12/04/2014 11:41:25 AM", "FileType": "folder" },
                        { "id": "file135", "parent": "file125", "text": "2013-02-19_8888.png", "type": "image", "IdFile": 135, "FileName": "2013-02-19_8888.png", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "11/26/2013 11:41:25 AM", "FileType": "image" },
                        { "id": "file145", "parent": "0", "text": "Greeting Template", "type": "folder", "IdFile": 145, "FileName": "Greeting Template", "Url": "", "DateCreated": "12/04/2014 11:41:25 AM", "FileType": "folder" },
                        { "id": "file155", "parent": "file145", "text": "2015-09-22_1708.png", "type": "image", "IdFile": 155, "FileName": "2015-09-22_1708.png", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "11/26/2015 11:41:25 AM", "FileType": "image" },
                        { "id": "file165", "parent": "file145", "text": "2014-03-27_9999.png", "type": "document", "IdFile": 165, "FileName": "2014-03-27_9999.png", "Url": "https://s3.amazonaws.com/gtsmedia/[fee581d0-3017-4028-ae9f-0af964bbcbb7]2014-09-22_1708.png", "DateCreated": "07/26/2014 11:41:25 AM", "FileType": "image" }
                        ];

            var customMenu = $.proxy(this.customMenu, this);

            $('#fileBrowser').jstree({
                "core": {
                    "animation": 0,
                    "check_callback": function (operation, node, parent, position, more) {
                        if (operation === "move_node") {
                            if (parent.type !== "folder") {
                                return false; // prevent moving a file into non-folder element
                            } else if (!more.dnd) {
                                console.log(node);
                                console.log(parent);
                                var params = { IdParentFile: parent.id, IdFile: node.id, FileName: node.text };
                                api.updateFile(params, function (result) {
                                    if (result.Status) {
                                        node.original.parent = parent.id;
                                    }
                                    return result.Status;
                                });
                            }
                        }
                        return true; // allow everything else
                    },
                    "data": function (obj, cb) {
                        api.getPublicFiles({ IdFileType: FileTypeEnum.DOCUMENT }, function (response) {
                            if (response.Status) {
                                //api.setViewCache("documents", result);
                                var result = response.Data.files;
                                result.splice(0, 0, { "id": "0", "parent": "#", "text": "Root", "type": "folder", "IdFile": "0", "FileName": "Root", "Url": "", "DateCreated": "", "FileType": "folder", "state": { "opened": true} });
                                cb.call(this, result);
                            }


                        });
                        //cb.call(this, dummydata);
                    },
                    "multiple": false //disable multi select
                },
                "contextmenu": { "items": customMenu },
                "types": {
                    "image": { "icon": "icon-picture" },
                    "folder": { "icon": "icon-folder-close" },
                    "document": { "icon": "icon-file-alt" }
                },
                "plugins": ["contextmenu", "dnd", "types", "wholerow", "sort"]
            });

            //related UI change on #fileDetail
            $("#fileBrowser").on("changed.jstree", function (e, data) {
                if (data.selected.length == 0 || data.selected == "fileroot") {
                    $("#fileDetail").html("");
                } else {
                    var ele = {};
                    var selected = data.instance.get_node(data.selected[0]).original;
                    ele.FileName = selected.FileName;
                    if (ele.Url !== "") ele.Url = selected.Url;
                    ele.DateCreated = selected.DateCreated;
                    var html = Mustache.render($("#file_detail").text(), ele);
                    $("#fileDetail").html(html);
                }
            }).on("rename_node.jstree", function (e, data) {
                if (data.text == "") {
                    return;
                }
                var IdParentFile = data.instance.get_node(data.node.parents[0]).original.IdFile;
                api.createFolder({ IdFileType: FileTypeEnum.DOCUMENT, FileName: data.text, IdParentFile: IdParentFile }, function (response) {
                    if (response.Status) {
                        var result = response.Data.idFile;
                        Growl.success({
                            title: "New Folder",
                            text: "Success Create New Folder"
                        });
                        data.node.original.IdFile = result;
                        data.node.original.FileName = data.text;
                        data.node.original.Url = "";
                       
                    } else {
                        Growl.error({
                            title: "New Folder",
                            text: "Create new folder failed. Please retry."
                        });
                    }
                });
            });

            $("body").on("refresh.publicUpload", function (e) {
                //$.jstree.reference('#fileBrowser').redraw(true);
                $.jstree.reference('#fileBrowser').refresh();
            });

        },

        events: {
            "click #toolBar #btnUpload": "uploadFile"
        },

        uploadFile: function () {
            this.file.showFileUpload();
        },

        customMenu: function (node) {
            var Now = function () {
                var date = new Date();
                var hours = date.getHours();
                var ampm = "AM";
                if (hours >= 12) {
                    ampm = "PM";
                    hours = hours - 12;
                }
                hours = ((hours < 10) ? "0" : "") + hours;

                return ((date.getDate() < 10) ? "0" : "") + date.getDate() + "/" + (((date.getMonth() + 1) < 10) ? "0" : "") + (date.getMonth() + 1) + "/" + date.getFullYear() + " " + hours + ":" + ((date.getMinutes() < 10) ? "0" : "") + date.getMinutes() + ":" + ((date.getSeconds() < 10) ? "0" : "") + date.getSeconds() + " " + ampm;
            };
            var items = {
                "create": {
                    "label": "New Folder",
                    "action": function (data) {
                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        if (obj.type == "folder") {
                            var testdata = { "id": "", "type": "folder", "IdFile": "", "FileName": "New Folder", "Url": "", "DateCreated": Now(), "FileType": "folder" };
                            inst.create_node(obj, testdata, "last", function (new_node) {
                                setTimeout(function () { inst.edit(new_node); }, 0);
                            });
                        }
                    }
                },
                "cut": {
                    "label": "Cut",
                    "action": function (data) {
                        console.log("cut");
                        console.log(data);

                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        inst.cut(obj);
                    }
                },
                "paste": {
                    "label": "Paste",
                    "action": function (data) {
                        console.log("paste");
                        console.log(data);
                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        //api.pasteFile() goes here
                        inst.paste(obj);
                    }
                },
                "remove": {
                    "label": "Remove",
                    "action": function (data) {
                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        api.deleteFile({ IdFile: obj.original.IdFile }, function (result) {
                            UIManager.promptResult(result, "Delete File");
                            //console.log("api:" + result.Status);
                            if (result.Status) inst.delete_node(obj);
                        });
                    }
                }
            };

            console.log(node);
            if (node.children.length != 0) {
                delete items.remove;
            }
            if (node.type !== "folder") {
                delete items.create;
                delete items.paste;
            }

            return items;
        }

    });
});