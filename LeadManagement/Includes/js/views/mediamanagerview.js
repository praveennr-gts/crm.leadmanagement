define(["uimanager", "addonmanager", "mustache", "api", "backbone"], function (UIManager, AddonManager, Mustache, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            
            api.setViewCache("fileBrowser", null);
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("isAdminMode", api.getUserType() == "Broker");               
                me.render(options);
            });
        },
        render: function (options) {
            if (options.isMobile) {
                //
            }
            else {
                this.$el.html(UIManager.getTemplate({ template: "mediamanager", data: options }));


                //this.renderFileBrowser();
                //this.renderMediaBrowser();
                this.renderTemplateBrowser(); // disaster with styles
            }

            UIManager.formatView(this);
            return this;
        },
        events: {
            "click .js-delete": "deleteImage",
            "keyup .js-search-image": "searchImage",
            "click .js-agent": "addAgentImageAssociation",
            "click .js-dotted": "clickUploadFile",
            "click .js-select-image": "uploadFile",
            "change .js-select-image": "startUploadFile",
            "drop  .js-dotted": "dragDropUploadFile",
            "dragdrop .js-dotted": "dragDropUploadFile",
            "dragleave .js-dotted": "dragLeave",
            "dragover .js-dotted": "dragOver",
            "ondragend .js-dotted": "dragEnd",
        },
        dragLeave: function (e) {
            $(e.currentTarget).removeClass("is-hovered")
        },
        dragOver: function () {
            $(this).addClass("is-hovered");
            event.preventDefault();
        },
        dragEnd: function () {
            event.preventDefault();
        },
        dragDropUploadFile: function () {
            $(".js-dotted").removeClass("is-hovered");
            event.preventDefault();            
            var file = event.dataTransfer.files[0];            
            this.generateImage(event, file);
        },
        uploadFile: function(e){
            $(this).val("");
        },
        clickUploadFile: function (e) {
            e.preventDefault();
            $(".js-select-image").trigger("click");
        },
        startUploadFile: function (e) {
            console.log(e);
            var file = e.currentTarget.files[0];           
            this.generateImage(e, file);
        },
        renderMediaBrowser: function () {
            /*var allowUpload;
            if (api.getViewCache("tag") == "company") {
                //questions - company media master/media manager login - upload are public?
                allowUpload = api.getUserType() == "Broker" && (api.getPermissionGroup() == 1000 || api.getPermissionGroup() == 800);
            } else if (api.getViewCache("tag") == "agent_headshot") {
                allowUpload = (api.getUserType() == "Broker");
            } else {
                allowUpload = (api.getUserType() == "Agent");
            }
            api.setViewCache("allowUpload", allowUpload);*/
            //this.$el.html(UIManager.getTemplate({ template: "mediamanager", data: options}));
            var me = this;
            api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA }, function (response) {
                if (response.Status) {

                    var groups = [];
                    //groups.push("all");
                    groups.push("all");
                    //var tags = response.Data.tags;

                    var tags = response.Data.files.map(function (ele) {
                        return ele.Tag;
                    });

                    tags = tags.filter(function (tag, i, a) {
                        return i == a.indexOf(tag);
                    });

                    tags = tags.filter(function (ele) { return ele != "" && ele != "null" && typeof (ele) != "undefined" && ele != null });
                    

                    tags.forEach(function (ele) {
                       groups.push("all/" + ele);
                    });
                                       
                    var elements = response.Data.files.map(function (ele) {

                        var tag = (ele.Tag == "" || response.Data.tags.indexOf(ele.Tag) == -1) ? "all" : "all/" + ele.Tag;
                        //IMPORTANT - path must resolve to unique value!!!!
                        return $.extend({}, ele,
                            {
                                "DateCreated": ele.DateCreated.substring(0, 10),
                                "allowAddAgentImageAssociation": ele.Tag.indexOf("agent_headshot") > -1 && api.getViewCache("isAdminMode")
                                
                            },
                            { "_name": ele.FileName, "_tag": tag, "_path": tag + "/" + ele.IdFile, "_type": "file" });

                    });
                   
                    var options = {
                        searchPlaceholder: "Search for files..",
                        data: {
                            groups: groups,
                            elements: elements
                        },
                        type: "media",
                        allowUpload: true
                    };


                    
                    if (api.getViewCache("fileBrowser")) {
                        api.getViewCache("fileBrowser").renderTree(options);
                    } else {
                        require(["views/folderview"], function (View) {
                            //1. are we going to tag templates? do we need group value?
                            api.setViewCache("fileBrowser", new View(options));
                            
                        });                        
                    }                    

                }
                     
            }); 

        },
        renderTemplateBrowser: function () {
            require(["views/folderview"], function (View) {
                //1. are we going to tag templates? do we need group value?

                var templateGroups =
                    [{ "Key": "Default", "Value": 0 },
                    { "Key": "Stationery", "Value": 1 },
                    { "Key": "Greetings", "Value": 2 },
                    { "Key": "Newsletters", "Value": 3 },
                    { "Key": "Listing Campaign", "Value": 4 },
                    { "Key": "Other", "Value": 1000 }];

                var groups = templateGroups.map(function (tg) {
                    return "General/" + tg.Key;
                });
                groups.push("General");
                var elements = [];
                api.getTemplates({ Type: api.getViewCache("idEmailTemplateType") }, function (response) {

                    var result = response.Data.templates;
                    //console.log(result);
                    result.forEach(function (ele) {
                        var tag = "General/" + getKeyByValue(templateGroups, ele.IdEmailTemplateGroup);
                        ele = $.extend({}, ele, { _name: ele.Name, _tag: "General/" + getKeyByValue(templateGroups, ele.IdEmailTemplateGroup), _path: tag + "/" + ele.IdEmailTemplate, _type: "file" })
                        elements.push(ele);
                    });
                    console.log(result[0]);
                    var options = {
                        searchPlaceholder: "Search for templates..",
                        data: {
                            groups: groups,
                            elements: elements
                        },
                        type: "templates"
                    };
                    var subview = new View(options);
                });
            });
        },
        renderFileBrowser: function () {
            require(["views/folderview"], function (View) {
                //1. are we going to tag templates? do we need group value?

                var templateGroups =
                    [{ "Key": "Default", "Value": 0 },
                    { "Key": "Stationery", "Value": 1 },
                    { "Key": "Greetings", "Value": 2 },
                    { "Key": "Newsletters", "Value": 3 },
                    { "Key": "Listing Campaign", "Value": 4 },
                    { "Key": "Other", "Value": 1000 }];

                var groups = templateGroups.map(function (tg) {
                    return tg.Key;
                });

                var options = {
                    searchPlaceholder: "Search for files..",
                    data: {
                        groups: [
                                "company",
                                "company/office",
                                "company/media",
                                "company/templates",
                                "company/leads",
                                "company/office/agent"
                        ],
                        // Sample data
                        elements: [
                                { _name: "1.xml", _path: "company/1.jpg", _type: "file", _tag: "company" },
                                { _name: "2.doc", _path: "company/2.doc", _type: "file", _tag: "company" },
                                { _name: "2.txt", _path: "company/media/2.txt", _type: "file", _tag: "company/media" },
                                { _name: "media.png", _path: "company/media/media.png", _type: "file", _tag: "company/media" },
                                { _name: "2.jpg", _path: "company/office/2.jpg", _type: "file", _tag: "company/office" },
                                { _name: "3.doc", _path: "company/office/3.doc", _type: "file", _tag: "company/office" },
                                { _name: "4.doc", _path: "company/templates/3.doc", _type: "file", _tag: "company/templates" },
                                { _name: "5.doc", _path: "company/office/agent/5.doc", _type: "file", _tag: "company/office/agent" }
                        ]
                    },
                    type: "files"
                };
                var subview = new View(options);
            });
        },




        renderBrowser: function (options) {
            var allowUpload;
            if (api.getViewCache("tag") == "company") {
                //questions - company media master/media manager login - upload are public?
                allowUpload = api.getUserType() == "Broker" && (api.getPermissionGroup() == 1000 || api.getPermissionGroup() == 800);
            } else if (api.getViewCache("tag") == "agent_headshot") {
                allowUpload = (api.getUserType() == "Broker");
            } else {
                allowUpload = (api.getUserType() == "Agent");
            }
            api.setViewCache("allowUpload", allowUpload);

            this.$el.html(UIManager.getTemplate({ template: "mediamanager", data: $.extend({}, options, { allowUpload: allowUpload }) }));
            var createEle = $.proxy(this.createEle, this);
            var me = this;
            api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: "all" }, function (response) {
                if (response.Status) {
                    var result = response.Data.files;
                    var imgArr = '';
                    console.log("all");
                    console.log(response.Data.tags);

                    result.forEach(function (ele, ind) {
                        console.log(ele);
                        imgArr += createEle(ele);
                    });

                    $(".js-image-container").prepend(imgArr);

                    UIManager.formatView(me);
                }
            });
            //options = $.extend({}, options, { });

            

        },
        renderMobile: function (options) {
            //TBD
        },
        addAgentImageAssociation: function (event) {
            var id = $(event.currentTarget).attr("data-id");
            var idAgent = $(event.currentTarget).attr("data-idagent");
            var renderMediaBrowser = $.proxy(this.renderMediaBrowser);
            api.getAgents(function (result) {
                var agents = $.extend(true, [], result);
                agents.unshift({ "Key": "", "Value": "" });
                var modal = UIManager.loadModal('modal-agents',
                            { "title": "Add/Change Agent", "agents": agents },
                            { "idagent": idAgent }, function (formData, modalComplete) {
                                var params = $.extend({}, { idfile: id }, formData);
                                api.updateFile(params, function (data) {
                                    modalComplete(data);
                                    if (data.Status) {
                                        console.log(params["idagent"]);
                                        //$(event.currentTarget).attr("data-idagent", params["idagent"]);
                                        renderMediaBrowser();

                                    }
                                });
                            });
                modal.modal("show");
            });

        },
        deleteImage: function (event) {
            var id = $(event.currentTarget).attr("data-id");
            //console.log(api.getViewCache("fileBrowser").currentPath);           
            var renderMediaBrowser = $.proxy(this.renderMediaBrowser);
           
            api.deleteFile({ "IdFile": id }, function (result) {
                if (result.Status) {
                    //$(event.currentTarget).parent().parent().parent().remove();
                    Growl.success({ title: "Deleted", text: "The image was deleted" });
                    //removing the element from the tree does not remove it from the data, data has to be refreshed...
                    renderMediaBrowser();
                } else {
                    Growl.error({ title: "Deleted", text: "Error deleting image" });
                }
            });
        },
        searchImage: function (event) {
            var name = $(event.currentTarget).val().toLowerCase();
            var photo = $(".js-photo");
            if (name == '') {
                photo.show();
            } else {
                photo.each(function () {
                    $(this).find($(".js-name")).text().toLowerCase().indexOf(name) !== -1 ? $(this).show() : $(this).hide();
                });
            }
        },
        generateImage: function (e, file) {
            //var createEle = $.proxy(this.createEle, this);
            var renderMediaBrowser = $.proxy(this.renderMediaBrowser);
            console.log(api.getViewCache("fileBrowser").currentPath);
            console.log($(e.currentTarget).parent());            
            //<i class="icon-spinner icon-spin js-loader"></i>
            var path = api.getViewCache("fileBrowser").currentPath;
            var parts = path.split("/");

            var tag = path == "all" ? "" : parts[1];

            $(".js-loader").show();

            api.getUtilityServiceContext({}, function (result) {
                var uri = result.ServiceUrl + '/uploadpublic',
                token = result.Token,
                type = FileTypeEnum.MEDIA;
                
                var xmlHttpRequest = new XMLHttpRequest();
                xmlHttpRequest.onreadystatechange = function (e) {
                    //we cant access status or most of the xmlHttpRequest data...

                    if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                        try {
                            var message = JSON.parse(xmlHttpRequest.responseText);
                            if (message.status) {                                
                                Growl.success({ title: message.title, text: message.text });
                                renderMediaBrowser();
                            }
                            else {
                                Growl.error({ title: message.title, text: message.text });
                            }
                        } catch (ex) {
                            console.log("ex");
                        }
                        $(".js-loader").hide();
                    }
                };

                xmlHttpRequest.open("POST", uri, true);
                var formData = new FormData();
                formData.append("uploadedFile", file);
                formData.append("Token", token);
                formData.append("IdFileType", type);
                formData.append("Tag", tag);
                formData.append("postMessageToParent", false);
                xmlHttpRequest.send(formData);
            });
        }
    });
});