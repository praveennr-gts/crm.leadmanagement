define(["uimanager", "addonmanager", "api", "mobile", "config", "mustache", "modals/upload-manager", "backbone"], function (UIManager, AddonManager, api, mobile, config, Mustache, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                me.file = new publicUpload({ IdFileType: FileTypeEnum.DOCUMENT });
                api.setViewCache("file", me.file); //just in case..
                me.render(options);
            });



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


            var isAgentAccount = (api.getUserRecordType() == "Agent");
            var isCorporateAccount = (api.getUserRecordType() == "Virtual");
            var isOfficeAccount = (api.getUserRecordType() == "Broker");

            var customMenu = $.proxy(this.customMenu, this);

            $('#fileBrowser').jstree({
                "core": {
                    "animation": 0,
                    "check_callback": function (operation, node, parent, position, more) {
                        console.log(more.dnd);
                        console.log(parent.parents);
                        console.log(node.original.parents);
                        if (operation === "move_node") {
                            if (parent.type !== "folder") {
                                return false; // prevent moving a file into non-folder element
                            } else if (!more.dnd) {
                                var params = { IdParentFile: parent.id, IdFile: node.id, FileName: node.text };
                                api.updateFile(params, function (result) {
                                    if (result.Status) {
                                        node.original.parent = parent.id;
                                    }
                                    return result.Status;
                                });
                            }
                        }
                        console.log("allow");
                        return true; // allow everything else
                    },
                    "data": function (obj, cb) {
                        api.getPublicFiles({ IdFileType: FileTypeEnum.DOCUMENT }, function (response) {
                            if (response.Status) {
                                //api.setViewCache("documents", result);
                                var result = response.Data.files;

                                result.splice(0, 0, { "id": "0",
                                    "parent": "#",
                                    "text": "Root",
                                    "type": "folder",
                                    "IdFile": "0",
                                    "FileName": "Root",
                                    "Url": "",
                                    "DateCreated": "",
                                    "FileType": "folder",
                                    "state": { "opened": true }
                                },
                                { "id": "1",
                                    "parent": "0",
                                    "text": "Broker & Corporate",
                                    "type": "folder",
                                    "IdFile": "1",
                                    "FileName": "Broker & Corporate",
                                    "Url": "",
                                    "DateCreated": "",
                                    "FileType": "folder",
                                    "Permissions": api.getUserRecordType(),
                                    "state": { "opened": isCorporateAccount }
                                },
                                { "id": "2",
                                    "parent": "0",
                                    "text": "Office",
                                    "type": "folder",
                                    "IdFile": "2",
                                    "FileName": "Office",
                                    "Url": "",
                                    "DateCreated": "",
                                    "FileType": "folder",
                                    "Permissions": api.getUserRecordType(),
                                    "state": { "opened": isOfficeAccount || isCorporateAccount }
                                },
                                { "id": "3",
                                    "parent": "0",
                                    "text": "Agents",
                                    "type": "folder",
                                    "IdFile": "3",
                                    "FileName": "Agents",
                                    "Url": "",
                                    "DateCreated": "",
                                    "FileType": "folder",
                                    "Permissions": api.getUserRecordType(),
                                    "state": { "opened": true }
                                });

                                cb.call(this, result);
                            }


                        });
                    },
                    "multiple": false //disable multi select
                },
                "contextmenu": { "items": customMenu },
                "types": {
                    "image": { "icon": "icon-picture" },
                    "folder": { "icon": "icon-folder-close" },
                    "document": { "icon": "icon-file-alt" }
                },
                //                "sort": function (a, b) {
                //                    return (this.get_node(a).IdFile > this.get_node(b).IdFile) ? 1 : -1;
                //                },
                //                "plugins": ["contextmenu", "dnd", "types", "wholerow", "sort"]
                "plugins": ["contextmenu", "dnd", "types", "wholerow"]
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
                console.log("rename_node");
                if (data.text == "") {
                    return;
                }
                if (api.getUserRecordType() < data.Permissions) {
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
                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        inst.cut(obj);
                    }
                },
                "copy": {
                    "label": "Copy",
                    "action": function (data) {

                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        //api.pasteFile() goes here
                        inst.copy(obj);
                    }
                },
                "paste": {
                    "label": "Paste",
                    "action": function (data) {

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

                            if (result.Status) inst.delete_node(obj);
                        });
                    }
                }
            };


            if (node.children.length != 0) {
                delete items.remove;
            }
            if (node.type !== "folder") {
                delete items.create;
                delete items.paste;
            }
            console.log(node);

            /*
            root cannot be modified
           
            */

            switch (api.getUserRecordType()) {

                case "Agent":
                    {
                        if ($.inArray("2", node.parents) > -1 ||
                            $.inArray("1", node.parents) > -1) {
                            delete items.create;
                            delete items.paste;
                            delete items.cut;
                            delete items.remove;
                        }

                        break;
                    }
                case "Broker":
                    {
                        if ($.inArray("1", node.parents) > -1) {
                            delete items.create;
                            delete items.paste;
                            delete items.cut;
                            delete items.remove;
                        }
                        if (node.id == 2) {
                            items = { "create": items.create };
                        }
                        break;
                    }
                case "Virtual":
                    {
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
            //important remove all the context menu on default folders...
            if (node.id == 0 ||
                node.id == 1 ||
                node.id == 2 ||
                node.id == 3) {

                items = {};

            }

            return items;
        }

    });
});