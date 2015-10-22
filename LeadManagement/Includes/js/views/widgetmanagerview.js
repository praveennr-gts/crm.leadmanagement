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
                container.prepend('<i class="icon-remove-sign" style="display: inline;color: red;"></i><img class="thumb" src="' + val.target.result + '"/><input type="hidden" data-sid="imageUrl" value="" />');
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
                var data = $.extend({}, options, { widgets: widgets });
                console.log(widgets);
                $el.html(UIManager.getTemplate({ template: "widgetmanager", data: data }));

            });

            UIManager.formatView(this);
            $("body").on('click', '.icon-remove-sign', function (e) {
                var control = '<input type="file" class="uploader" />' +
                              '<input type="hidden" data-sid="imageUrl" value="" />' +
                              '<input type="text" placeholder="Banner Url" data-sid="url" value="" />';
                $(this).parent().html(control);
            });
            $("body").on('click', '.btn', function () {
                var configs = [];
                var defaults = [];
                try {
                    defaults = JSON.parse(api.getViewCache("widget").DefaultConfiguration).sections || [];
                }
                catch (ex) {
                    //console.log(ex);
                }
                var idwidget = api.getViewCache("widget").IdCustomWidget;

                var videoSection = defaults.filter(function (s) {
                    return s.type == "video";
                });


                $("#widgetConfig").find(".video").each(function () {
                    var section = $.extend({}, videoSection[0], $(this).serializeObjectById());
                    configs.push(section);
                });

                $("#widgetConfig").find(".banner").each(function (ind, ele) {
                    var position = $(ele).data("position");
                    var bannerSection = defaults.filter(function (s) {
                        return (s.type == "banner" &&
                               s.position == position);
                    });

                    var links = [];

                    $(this).find(".control").each(function () {
                        var link = $(this).serializeObjectById();
                        links.push(link);
                    });
                    var section = $.extend({}, bannerSection[0], { links: links });
                    configs.push(section);
                });
                var sections = { "sections": configs };
                api.updateCustomWidgetConfigurationById({ IdCustomWidget: idwidget, WidgetConfiguration: JSON.stringify(sections) }, function (result) {
                    if (result.Status) {
                        Growl.success({ title: "Success", text: "Success updating widget configuration" });
                    } else {
                        Growl.error({ title: "Error", text: "Error updating widget configuration" });
                    }
                });

            });
            $("body").on('change', '.uploader', function (e) {
                var file = this.files[0];
                generateImage(this, file);
            });
            $("body").on('click', '.widget-name', function () {
                if ($(this).hasClass("active")) return false;
                else {
                    var idwidget = $(this).children().data("value");
                    api.getCustomWidgetConfigurationById({ IdCustomWidget: idwidget }, function (result) {
                        if (result.Status) {
                            $(this).addClass("active");
                            api.setViewCache("widget", result.Data.widget);
                            $("#widgetList").find("li").removeClass("active");
                            $("#widgetConfig > div").remove();

                            var widgetConfig = [];
                            var defaultConfig = [];
                            try {
                                widgetConfig = JSON.parse(result.Data.widget.WidgetConfiguration).sections || [];
                            } catch (ex) {
                                console.log(ex);
                            }

                            try {
                                defaultConfig = JSON.parse(result.Data.widget.DefaultConfiguration).sections || [];
                            } catch (ex) {
                                console.log(ex);
                            }
                            console.log(defaultConfig);

                            var settings = $.extend({}, defaultConfig, widgetConfig);
                            console.log(settings);
                            var form = $("#widgetConfig");
                            $.each(settings, function (ind, section) {

                                var template = "#tpl_" + section.type;
                                form.append(Mustache.render($(template).html(), section)).find(".uniform").uniform();

                            });
                            form.after("<button class='btn btn-blue'>Save Configuration</button>");


                        } else {
                            $("#widgetConfig").html("");
                            api.setViewCache("widget", null);
                        }
                    });

                }
            });


        }

    });
});
