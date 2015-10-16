define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            //http://jsfiddle.net/juddlyon/Q2TYv/10/
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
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

        events: {

        },

        renderMobile: function (options) {
            //TODO
        },
        generateImage: function (val, file) {

            //first lets try to upload the file data 
            //if uploaded successfully lets then display it...
            //corresponding hidden control is 
            var container = $(val).parent();
            var xmlHttpRequest = new XMLHttpRequest();
            xmlHttpRequest.onreadystatechange = function (e) {
                console.log(e);
                //we cant access status or most of the xmlHttpRequest data...
                if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                    try {
                        var message = JSON.parse(xmlHttpRequest.responseText);
                        if (message.status) {
                            Growl.success({ title: message.title, text: message.text });
                            container.find("input[type='hidden']").val(message.url);
                            container.find("input[type='file']").remove();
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
            //TODO: this was used in upload pocket listing photos but can be reused here - maybe lets change the name say uploadMediaFile
            //TODO: or something more generic
            var uploadListingUrl = api.getViewCache("ServiceUrl") + "/uploadmedia";
            xmlHttpRequest.open("POST", uploadListingUrl, true);
            var dashes = '--';
            var boundary = 'crmlisting';
            var crlf = '\r\n';
            if (file.getAsBinary) { // Firefox
                var uploadeddata = dashes + boundary + crlf +
                            "Content-Disposition: form-data;" +
                            "name=\"" + settings.name + "\";" +
                            "filename=\"" + unescape(encodeURIComponent(file.name)) + "\"" + crlf +
                            "Content-Type: application/octet-stream" + crlf + crlf +
                            file.getAsBinary() + crlf + dashes + boundary + dashes;

                xmlHttpRequest.setRequestHeader("Content-Type", "multipart/form-data;boundary=" + boundary);
                xmlHttpRequest.sendAsBinary(uploadeddata);

            } else if (window.FormData) { // Chrome

                var formData = new FormData();
                formData.append("file", file);
                xmlHttpRequest.send(formData);
            }

            var reader = new FileReader();
            reader.onload = function (val) {
                console.log("reader on load...")
                container.prepend('<img class="thumb" src="' + val.target.result + '"/><input type="hidden" data-sid="imageUrl" value="" />');
            };

            reader.readAsDataURL(file);
            return false;
        },
        renderBrowser: function (options) {
            var generateImage = $.proxy(this.generateImage, this);
            var $el = this.$el;

            api.getCustomWidgets({}, function (result) {
                var widgets = result.Data.widgets;
                api.setViewCache("ServiceUrl", result.Data.ServiceUrl);
                api.setViewCache("widgets", widgets);

                var data = $.extend({}, options, { widgets: widgets });
                console.log(widgets);
                $el.html(UIManager.getTemplate({ template: "widgetmanager", data: data }));

            });

            UIManager.formatView(this);
            $("body").on('click', '.btn', function () {
                var configs = [];

                var widgetConfig = api.getViewCache("widgets").filter(function (w) {
                    return w.IdWidget == api.getViewCache("idWidget");
                });

                //var defaults = widgetConfig.DefaultSettings;

                var defaults = [
                    { type: "video", "url": "", section: "Video player for company message", position: "left" },
                    {
                        type: "banner",
                        section: "Rotating banner",
                        position: "center",
                        links: [
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" }
                        ]
                    },
                    {
                        type: "banner",
                        section: "Training registration link",
                        position: "right",
                        links: [
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" }
                        ]
                    }];

                var videoSection = defaults.filter(function (s) {
                    return s.type == "video";
                });


                $("#widgetConfig").find(".video").each(function () {
                    var section = $.extend({}, videoSection[0], $(this).serializeObjectById());
                    configs.push(section);
                });

                $("#widgetConfig").find(".banner").each(function () {
                    var bannerSection = defaults.filter(function (s) {
                        return s.type == "banner";
                    });
                    var links = [];

                    $(this).find(".control").each(function () {
                        var link = $(this).serializeObjectById();
                        links.push(link);
                    });
                    var section = $.extend({}, bannerSection[0], { links: links });
                    configs.push(section);
                });

                console.log(JSON.stringify(configs));
            });

            $("body").on('change', '.uploader', function (e) {
                var file = this.files[0];
                generateImage(this, file);
            });
            $("body").on('click', '.widget-name', function () {
                if ($(this).hasClass("active")) return false;
                else {
                    var idwidget = $(this).children().data("value");
                    $("#widgetList").find("li").removeClass("active");
                    $("#widgetConfig > div").remove();

                    if (idwidget !== 0) {
                        api.setViewCache("idWidget", idwidget);

                        var widgetConfig = api.getViewCache("widgets").filter(function (w) {
                            return w.IdWidget == idwidget;
                        });
                        $(this).addClass("active");

                        var form = $("#widgetConfig");
                        var widget = $.extend({}, options, { widget: widgetConfig });

                        //this will move to db...
                        //var defaults = widget.DefaultSettings;
                        //var configurationsSettings = widget.ConfigurationSEttings;

                        var configurationsSettings = [
                            { "type": "video", "url": "https://www.youtube.com/embed/1rtE4jLGG8Q", "section": "Video player for company message", "position": "left" },
                            { "type": "banner", "section": "Rotating banner", "position": "center", "links": [
                                    { "imageUrl": "http://image.naldzgraphics.net/2012/03/2-Bizybee.jpg", "url": "gabriels.net" },
                                    { "imageUrl": "http://www.webdesignburn.com/wp-content/uploads/2012/08/tiny-t.png", "url": "gabriels.net" }, { "imageUrl": "", "url": "" }, { "imageUrl": "", "url": "" }, { "imageUrl": "", "url": ""}]
                            },
                            { "type": "banner", "section": "Rotating banner", "position": "center", "links": [
                                { "imageUrl": "", "url": "" }, { "imageUrl": "", "url": ""}]
                            }];
                        var defaults = [
                        { type: "video", "url": "", section: "Video player for company message", position: "left" },
                        {
                            type: "banner",
                            section: "Rotating banner",
                            position: "center",
                            links: [
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" }
                            ]
                        },
                        {
                            type: "banner",
                            section: "Training registration link",
                            position: "right",
                            links: [
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" }
                            ]
                        }];
                        var settings = $.extend({}, defaults, configurationsSettings);
                        $.each(settings, function (ind, section) {

                            var template = "#tpl_" + section.type;
                            form.append(Mustache.render($(template).html(), section)).find(".uniform").uniform();

                        });
                        form.after("<button class='btn btn-blue'>Save Configuration</button>");


                    } else {
                        $("#widgetConfig").html("");
                        api.setViewCache("idWidget", null);
                    }

                }
            });


        }

    });
});
