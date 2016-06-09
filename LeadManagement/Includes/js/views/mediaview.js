define(["uimanager", "addonmanager", "mustache", "api", "backbone"], function (UIManager, AddonManager, Mustache, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;
            console.log(options["id"]);
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("tag", options["id"]);
                api.setViewCache("isAdminMode", api.getUserType() == "Broker");
                me.render(options);
            });

        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click .js-delete": "deleteImage",
            "keyup .js-search-image": "searchImage",
            "click .js-agent": "addAgentImageAssociation"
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
            this.$el.html(UIManager.getTemplate({ template: "media", data: $.extend({}, options, { allowUpload: allowUpload }) }));
            var createEle = $.proxy(this.createEle, this);
            var me = this;
            api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: api.getViewCache("tag") }, function (response) {
                if (response.Status) {
                    var result = response.Data.files;
                    var imgArr = '';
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

            var imageDropZone = $(".js-dotted"),
                selectImage = $(".js-select-image");
            var me = this;

            imageDropZone.on('drop dragdrop', function () {
                imageDropZone.removeClass("is-hovered");
                event.preventDefault();
                var file = event.dataTransfer.files[0];
                console.log(file);
                me.generateImage(event, file);
            });

            imageDropZone.on('dragleave', function () {
                imageDropZone.removeClass("is-hovered");
            });

            imageDropZone.on('dragover', function (event) {
                imageDropZone.addClass("is-hovered");
                event.preventDefault();
            });

            imageDropZone.on('ondragend', function (event) {
                event.preventDefault();
            });

            imageDropZone.on('click', function (event) {
                event.preventDefault();
                selectImage.trigger('click');
            });

            selectImage.on('click', function () {
                $(this).val("");
            });

            selectImage.on('change', function () {
                var file = this.files[0];
                me.generateImage(this, file);
            });

        },

        renderMobile: function (options) {
            //TBD
        },

        addAgentImageAssociation: function (event) {
            var id = $(event.currentTarget).attr("data-id");
            var idAgent = $(event.currentTarget).attr("data-idagent");
            var loadFiles = $.proxy(this.loadFiles, this);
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
                                        $(event.currentTarget).attr("data-idagent", params["idagent"]);
                                    }
                                });
                            });
                modal.modal("show");
            });

        },
        deleteImage: function (event) {
            var id = $(event.currentTarget).attr("data-id");
            api.deleteFile({ "IdFile": id }, function (result) {
                if (result.Status) {
                    $(event.currentTarget).parent().parent().parent().remove();
                    Growl.success({ title: "Deleted", text: "The image was deleted" });
                }
            });
        },

        createEle: function (ele, preload) {
            var allowUpload = api.getViewCache("allowUpload");

            var date = ele.DateCreated.substring(0, 10);
            var preloader = (preload === true) ? '<i class="icon-spinner icon-spin js-loader"></i>' : '';
            var allowAddAgentImageAssociation = api.getViewCache("tag") == "agent_headshot" && api.getViewCache("isAdminMode");
            var addAgentIcon = allowAddAgentImageAssociation ? '<a class="circle js-agent" title="Agent" data-idagent="' + (ele.IdAgent ? ele.IdAgent : '') + '" data-id="' + ele.IdFile + '">' +
                                                                            '<i class="icon-user"></i>' +
                                                                '</a>' : '';

            var addDeleteIcon = allowUpload ? '<a class="circle js-delete" title="Delete" data-id="' + ele.IdFile + '">' +
                                        '<i class="icon-trash"></i>' +
                                    '</a>' : '';
            var imgEle = '<li class="media-container__photo js-photo">' + preloader +
                            '<div class="thumb">' +
                                '<div class="centered">' +
                                    '<img src="' + ele.Url + '">' +
                                '</div>' +
                            '</div>' +
                            '<div class="media-container__wrap">' +
                                '<div class="photo-info">' +
                                    '<div class="name js-name">' + ele.FileName + '</div>' +
                                    '<div class="date">' + date.replace(/-/g, "/") + '</div>' +
                                '</div>' +
                                '<div class="buttons">' +
                                    addAgentIcon +
                                    '<a href="' + ele.Url + '" class="circle" title="Download" download>' +
                                        '<i class="icon-download-alt"></i>' +
                                    '</a>' +
                                        addDeleteIcon
                                     +
                                '</div>' +
                            '</div>' +
                        '</li>';
            return imgEle;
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
            var createEle = $.proxy(this.createEle, this);
            api.getUtilityServiceContext({}, function (result) {
                var uri = result.ServiceUrl + '/uploadpublic',
                token = result.Token,
                type = FileTypeEnum.MEDIA,
                imageContainer = $(".js-image-container");

                var xmlHttpRequest = new XMLHttpRequest();
                xmlHttpRequest.onreadystatechange = function (e) {
                    //we cant access status or most of the xmlHttpRequest data...

                    if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                        try {
                            var message = JSON.parse(xmlHttpRequest.responseText);
                            if (message.status) {
                                var eleImg = createEle(message, true);
                                imageContainer.find("li").last().before($(eleImg));
                                imageContainer.find("li img").last().on("load", function () {
                                    imageContainer.find($(".js-loader")).remove();
                                    Growl.success({ title: message.title, text: message.text });
                                });
                            }
                            else {
                                Growl.error({ title: message.title, text: message.text });
                            }
                        } catch (ex) {
                            console.log("ex");
                        }
                    }
                };

                xmlHttpRequest.open("POST", uri, true);
                var formData = new FormData();
                formData.append("uploadedFile", file);
                formData.append("Token", token);
                formData.append("IdFileType", type);
                formData.append("Tag", api.getViewCache("tag"));
                formData.append("postMessageToParent", false);
                xmlHttpRequest.send(formData);
            });
        }
    });
});