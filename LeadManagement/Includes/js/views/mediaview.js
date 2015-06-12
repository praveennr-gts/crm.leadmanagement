define(["uimanager", "mustache", "api", "backbone"], function (UIManager, Mustache, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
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
            "click .js-delete": "deleteImage"
        },

        renderBrowser: function (options) {
            var createEle = $.proxy(this.createEle, this);
            api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA }, function (response) {
                if (response.Status) {
                    var result = response.Data.files;
                    var imgArr = '';

                    result.forEach(function (ele, ind) {
                        imgArr += createEle(ele);
                    });

                    $(".js-image-container").prepend(imgArr);
                }
            });

            //options = $.extend({}, options, { });
            this.$el.html(UIManager.getTemplate({ template: "media", data: options }));
            UIManager.formatView(this);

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

            selectImage.on('change', function () {
                var file = this.files[0];
                me.generateImage(this, file);
            });
        },

        renderMobile: function (options) {
            //TBD
        },

        deleteImage: function (event) {
            var id = $(event.currentTarget).attr("data-id");
            api.deleteFile({ "IdFile": id }, function (result) {
                if (result.Status) {
                    $(event.currentTarget).parent().parent().remove();
                }
            });
        },
        createEle: function (ele) {
            var imgEle = '<li class="media-container__photo js-photo">' +
                                    '<div class="thumb">' +
                                        '<div class="centered">' +
                                            '<img src="' + ele.Url + '">' +
                                        '</div>' +
                                    '</div>' +
                                    '<div class="media-container__wrap">' +
                                        '<div class="photo-info">' +
                                            '<div class="name">' + ele.FileName + '</div>' +
                                            '<div class="date">' + ele.DateCreated + '</div>' +
                                        '</div>' +
                                        '<div class="buttons">' +
                                            '<a href="' + ele.url + '" class="circle" title="Download" download>' +
                                                '<i class="icon-download-alt"></i>' +
                                            '</a>' +
                                            '<a class="circle js-delete" title="Delete" data-id="' + ele.IdFile + '">' +
                                                '<i class="icon-trash"></i>' +
                                            '</a>' +
                                        '</div>' +
                                    '</div>' +
                                '</li>';
            return imgEle;
        },
        generateImage: function (e, file) {
            var uri, token, type;
            var createEle = $.proxy(this.createEle, this);
            api.getUtilityServiceContext({}, function (result) {
                uri = result.ServiceUrl + '/uploadpublic';
                token = result.Token;
                type = FileTypeEnum.MEDIA;


                var xmlHttpRequest = new XMLHttpRequest();
                xmlHttpRequest.onreadystatechange = function (e) {
                    console.log(e);
                    //we cant access status or most of the xmlHttpRequest data...

                    if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                        try {
                            var message = JSON.parse(xmlHttpRequest.responseText);
                            console.log(message);
                            if (message.status) {
                                Growl.success({ title: message.title, text: message.text });

                                var eleImg = createEle(message);
                                $(".js-image-container li").last().before($(eleImg));
                                console.log(message.url);

                            }
                            else {
                                console.log(message.error);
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
                formData.append("postMessageToParent", false);
                xmlHttpRequest.send(formData);
            });


        }
    });
});