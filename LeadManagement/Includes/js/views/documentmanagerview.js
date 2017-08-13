define(["uimanager", "addonmanager", "api", "mobile", "config", "mustache", "modals/upload-manager", "backbone"], function (UIManager, AddonManager, api, mobile, config, Mustache, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;

            AddonManager.getAddon(options.view, options, function (addon) {

             api.setViewCache("selectedFile",{"IdParentFile":0});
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

            //permission level is the same as  'start folder' folders id - depending on who logged in, that user will have access to 
            // his own folder tree that starts from 'start folder'(agents or office or broker folder), and any node in it will have 
            // level in parents array or will be a 'start folder' (as agents, office or broker) id.

            var isAgentAccount = (api.getUserRecordType() == "Agent");
            var isCorporateAccount = (api.getUserRecordType() == "Virtual");
            var isOfficeAccount = (api.getUserRecordType() == "Broker");

            var level = "0";


            if (isOfficeAccount) {
                level = "20";
            } else if (isCorporateAccount) {
                level = "10";
            } else if (isAgentAccount) {
                level = "30";
            }
            api.setViewCache("level", level); //setting it for custom menu logic
            //api.setViewCache("selectedPathId", 0); // used to upload in particular path //GaneshKumar
            var customMenu = $.proxy(this.customMenu, this);

            $('#fileBrowser').jstree({
                "core": {
                    "animation": 0,
                    "check_callback": function (operation, node, parent, position, more) {
                       
                        if (operation === "move_node" || operation === "copy_node") {

                            if (parent.type !== "folder") {
                                return false;
                                // prevent moving a file into non-folder element
                            }
                            if (node.id == "10" ||
                            node.id == "20" ||
                            node.id == "30") return false;
                        }
                        if (operation === "move_node") {
                            if (!(parent.id == level || $.inArray(level, parent.parents) != -1)) return false;
                            if ($.inArray(level, node.parents) == -1) return false;
                        }

                        if (operation === "copy_node") {
                            if (!(parent.id == level || $.inArray(level, parent.parents) != -1)) return false;
                        }
                        if (operation === "move_node" || operation === "copy_node") {
                            
                            if (!more.dnd) {
                                var params = { IdParentFile: parent.original.IdFile, IdFile: node.id, FileName: node.text };
                                console.log(params);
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
                                var rootName = response.Data.root;
                                //console.log(rootName);

                                result = api.getViewCache("addon").addDefaultFolders(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName);

                                var managerFolder = api.getViewCache("addon").getManagerFolder();
                                if (managerFolder != null) {
                                    result.splice(2, 0, managerFolder);
                                }

                                cb.call(this, result);

                            }


                        });
                    },
                    "multiple": true //enable multi select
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
                "plugins": ["contextmenu", "dnd", "types", "wholerow", "search",]
            });

            //related UI change on #fileDetail
            $("#fileBrowser").on("changed.jstree", function (e, data) {
                console.log("here");
                if (data.selected.length == 0 || data.selected == "fileroot") {
                    $("#fileDetail").html("");
                } else {
                    var ele = {};
                    var selected = data.instance.get_node(data.selected[0]).original;
            api.setViewCache("selectedFile",{"IdParentFile":(selected.type !== "folder") ? selected.parent : selected.IdFile}); 
                    ele.FileName = selected.FileName;
                    if (ele.Url !== "") ele.Url = selected.Url;
                    ele.DateCreated = selected.DateCreated;
                    var html = Mustache.render($("#file_detail").text(), ele);
                    $("#fileDetail").html(html);
                }
            }).on("rename_node.jstree", function (e, data) {
                console.log(e);
                console.log(data);
               
                if (data.text == "") {
                    return;
                }

                var IdParentFile = data.instance.get_node(data.node.parents[0]).original.IdFile;
                console.log(data.node.original.IdFile);
                if (data.node.original.IdFile=="") {
                    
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
                }
                else {

                    var params = { IdParentFile: IdParentFile, IdFile: data.node.id, FileName: data.text };
                    console.log(params);
                    api.updateFile(params, function (result) {
                        if (result.Status) {
                            data.node.original.FileName = data.text;
                            var ele = {};
                            ele.FileName = data.node.original.FileName;
                            if (ele.Url !== "") ele.Url = data.node.original.Url;
                            ele.DateCreated = data.node.original.DateCreated;
                            var html = Mustache.render($("#file_detail").text(), ele);
                            $("#fileDetail").html(html);
                            Growl.success({
                                title: "Rename " + (data.node.type == "folder" ? "Folder":"File"),
                                text: "Success Rename " + (data.node.type == "folder" ? "Folder" : "File")
                            });
                        } else{
                            Growl.error({
                                title: "Rename " + data.node.type == "folder" ? "Folder" : "File",
                                text: ("Rename " + data.node.type == "folder" ? "Folder" : "File") + " failed.Please retry."
                            });
                        }
                        
                    });
                }
                
            });

            $("body").on("refresh.publicUpload", function (e) {
                //$.jstree.reference('#fileBrowser').redraw(true);
                $.jstree.reference('#fileBrowser').refresh();
            });

        },

        events: {
            "click #toolBar #btnUpload": "uploadFile",
            "keyup .search-doc": "searchDocuments"
        },

        searchDocuments: function () {
            var name = $(".search-doc").val();
            $('#fileBrowser').jstree(true).search(name);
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
                },
                "rename": {
                    "separator_before": false,
                    "separator_after": false,
                    "label": "Rename",
                    "action": function (data) {
                        var inst = $.jstree.reference(data.reference)
                        inst.edit(node);                      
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
            var level = api.getViewCache("level");

            /*
            root cannot be modified
           
            */
            console.log(node.parents);

            if ($.inArray(level, node.parents) == -1 && node.id != level) {

                delete items.create;
                delete items.paste;
                delete items.cut;
                delete items.remove;
                delete items.rename;
            }


            if (node.id == level || (node.id == "15" && level == "10")) {
                items = { "create": items.create,
                    "paste": items.paste,
                    "rename":items.rename
                };
            }

            var rootfolders = ["0", "10", "20", "30"];

            var index = $.inArray(level, rootfolders);
            rootfolders.splice(index, 1);
            console.log(rootfolders);
            if ($.inArray(node.id, rootfolders) > -1) {
                items = {};
            }

            return items;
        }

    });
});